"""Build the Windows x64 setup ZIP after compiling the launcher and frontend."""
import argparse
import gzip
from hashlib import sha256
from importlib.util import find_spec
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
from tempfile import TemporaryDirectory
from urllib.request import Request, urlopen
from zipfile import ZIP_DEFLATED, ZipFile


ROOT = Path(__file__).resolve().parent.parent
PYTHON_VERSION = "3.12.10"
PYTHON_ZIP = f"python-{PYTHON_VERSION}-embed-amd64.zip"
PRISMA_REVISION = "393aa359c9ad4a4bb28630fb5613f9c281cde053"
ENGINE_ZIP = "query-engine.exe.gz"
APP_FILES = (
    "main.py", "README.md", "assets/cafe-one.ico",
    "backend/api.py", "backend/credentials.py", "backend/printer.py",
    "backend/Vazirmatn-Regular.ttf", "backend/prisma/schema.prisma",
)
GENERATED_CLIENT_FILES = (
    "actions.py", "bases.py", "client.py", "enums.py", "http.py", "metadata.py",
    "models.py", "partials.py", "schema.prisma", "types.py",
)


def download(cache, name, url, digest=None):
    path = cache / name
    if not path.is_file():
        request = Request(url, headers={"User-Agent": "CafeOne-Windows-Packager/1.0"})
        with urlopen(request, timeout=60) as response:
            content = response.read()
        if digest and sha256(content).hexdigest() != digest:
            raise ValueError(f"Checksum mismatch for {name}")
        path.write_bytes(content)
    if digest and sha256(path.read_bytes()).hexdigest() != digest:
        raise ValueError(f"Checksum mismatch for {path}")
    return path


def build_runtime(payload, runtime, cache):
    python_zip = download(
        cache, PYTHON_ZIP, f"https://www.python.org/ftp/python/{PYTHON_VERSION}/{PYTHON_ZIP}",
        "4acbed6dd1c744b0376e3b1cf57ce906f9dc9e95e68824584c8099a63025a3c3",
    )
    engine = download(
        cache, ENGINE_ZIP, f"https://binaries.prisma.sh/all_commits/{PRISMA_REVISION}/windows/{ENGINE_ZIP}",
        "16d2cb8abfd4972ba876fd5300f62814f0930d2015b4611c9988a38fb713e3f1",
    )
    with ZipFile(python_zip) as archive:
        archive.extractall(payload / "python")
    (payload / "python/python312._pth").write_text(
        "python312.zip\n.\n..\nLib/site-packages\nimport site\n", encoding="utf-8"
    )
    (payload / "prisma-query-engine-windows.exe").write_bytes(gzip.decompress(engine.read_bytes()))

    site = payload / "python/Lib/site-packages"
    subprocess.run([
        "uv", "pip", "install", "--target", str(site), "--link-mode", "copy",
        "--python-platform", "x86_64-pc-windows-msvc", "--python-version", "3.12",
        "-r", str(ROOT / "backend/requirements.txt"),
    ], check=True)

    environment = os.environ.copy()
    environment["PATH"] = str(Path(sys.executable).parent) + os.pathsep + environment.get("PATH", "")
    environment["PRISMA_USE_GLOBAL_NODE"] = "1"
    # The generator reads Prisma's UTF-8 JSON and writes a schema with Persian defaults.
    environment["PYTHONUTF8"] = "1"
    environment["PYTHONIOENCODING"] = "utf-8"
    schema = ROOT / "backend/prisma/schema.prisma"
    prisma = [sys.executable, "-m", "prisma"]
    subprocess.run([*prisma, "generate", f"--schema={schema}"], env=environment, cwd=ROOT, check=True)
    sql = subprocess.check_output(
        [*prisma, "migrate", "diff", "--from-empty", "--to-schema-datamodel", str(schema), "--script"],
        env=environment, cwd=ROOT,
    )
    (runtime / "schema.sql").write_bytes(sql)
    installed_prisma = Path(find_spec("prisma").origin).parent
    for name in GENERATED_CLIENT_FILES:
        shutil.copy2(installed_prisma / name, site / "prisma" / name)

    client = site / "prisma/client.py"
    source = client.read_text(encoding="utf-8")
    source = re.sub(r"^SCHEMA_PATH = .*?$", "SCHEMA_PATH = Path(__file__).with_name('schema.prisma')", source, flags=re.M)
    source = re.sub(r"^BINARY_PATHS = .*?$", "BINARY_PATHS = model_parse(BinaryPaths, {})", source, flags=re.M)
    source = re.sub(r"'source_file_path': (?:'(?:[^'\\]|\\.)*'|\"(?:[^\"\\]|\\.)*\")", "'source_file_path': str(PACKAGED_SCHEMA_PATH)", source)
    client.write_text(source, encoding="utf-8")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", default=ROOT / "dist/CafeOne-Windows-Setup.zip", type=Path)
    parser.add_argument("--cache", default=ROOT / "dist/downloads", type=Path)
    parser.add_argument("--binaries", default=ROOT, type=Path, help="Directory holding both compiled EXEs.")
    arguments = parser.parse_args()
    arguments.output.parent.mkdir(parents=True, exist_ok=True)
    arguments.cache.mkdir(parents=True, exist_ok=True)
    if not (ROOT / "frontend/out/index.html").is_file():
        raise FileNotFoundError("Build the desktop frontend before packaging.")

    with TemporaryDirectory() as temporary:
        stage = Path(temporary) / "CafeOne-Windows"
        payload = stage / "payload"
        runtime = payload / "runtime"
        runtime.mkdir(parents=True)
        for relative in APP_FILES:
            source = ROOT / relative
            target = payload / relative
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(source, target)
        shutil.copy2(ROOT / "README.md", stage / "README.md")
        shutil.copy2(arguments.binaries / "CafeOne-Installer.exe", stage / "CafeOne-Installer.exe")
        shutil.copy2(arguments.binaries / "CafeOne.exe", payload / "CafeOne.exe")
        webview = download(arguments.cache, "WebView2Setup.exe", "https://go.microsoft.com/fwlink/p/?LinkId=2124703")
        if not webview.read_bytes().startswith(b"MZ"):
            raise ValueError("Microsoft WebView2 bootstrapper is not a Windows executable.")
        shutil.copy2(webview, stage / "WebView2Setup.exe")
        shutil.copytree(ROOT / "frontend/out", payload / "frontend/out")
        shutil.copy2(ROOT / "installer/initialize_database.py", runtime / "initialize_database.py")
        build_runtime(payload, runtime, arguments.cache)

        with ZipFile(arguments.output, "w", compression=ZIP_DEFLATED, compresslevel=6) as archive:
            for path in sorted(stage.rglob("*")):
                if path.is_file() and "__pycache__" not in path.parts:
                    archive.write(path, path.relative_to(stage.parent))
    print(arguments.output)


if __name__ == "__main__":
    main()
