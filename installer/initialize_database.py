import asyncio
from contextlib import closing
from pathlib import Path
import sqlite3
from tempfile import TemporaryDirectory

from backend.credentials import database_path
from prisma import Prisma


async def verify_database(path):
    db = Prisma(datasource={"url": f"file:{path}"}, http={"trust_env": False})
    async with db:
        await db.query_raw('SELECT 1 FROM "Employee" LIMIT 1')


def main():
    path = database_path()
    if path.is_file():
        asyncio.run(verify_database(path))
        print("Existing database verified and preserved.")
        return

    path.parent.mkdir(parents=True, exist_ok=True)
    schema = Path(__file__).with_name("schema.sql").read_text(encoding="utf-8")
    with TemporaryDirectory(dir=path.parent) as work_dir:
        staging_path = Path(work_dir) / path.name
        with closing(sqlite3.connect(staging_path)) as db, db:
            db.executescript(schema)
        asyncio.run(verify_database(staging_path))
        try:
            staging_path.rename(path)
        except FileExistsError:
            asyncio.run(verify_database(path))
            print("Existing database verified and preserved.")
            return
    print("Database created and verified.")


if __name__ == "__main__":
    main()
