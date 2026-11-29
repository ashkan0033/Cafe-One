using System;
using System.Diagnostics;
using System.IO;

namespace CafeOne
{
    internal static class InstallerSmoke
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args.Length != 1) throw new ArgumentException("Pass the extracted Cafe One package directory.");
            string root = Path.Combine(Path.GetTempPath(), "CafeOne Windows smoke " + Guid.NewGuid().ToString("N"));
            string destination = Path.Combine(root, "CafeOne");
            string desktop = Directory.CreateDirectory(Path.Combine(root, "blocked desktop")).FullName;
            string startMenu = Directory.CreateDirectory(Path.Combine(root, "start menu")).FullName;
            string blockedLink = Path.Combine(desktop, "CafeOne.lnk");
            Directory.CreateDirectory(blockedLink);

            try
            {
                bool shortcutsCreated = WindowsInstallation.Install(args[0], destination, desktop, startMenu);
                Require(!shortcutsCreated, "An unwritable desktop shortcut should be reported as skipped.");
                Require(File.Exists(Path.Combine(destination, "CafeOne.exe")), "CafeOne.exe was not installed.");
                Require(File.Exists(Path.Combine(destination, "frontend", "out", "index.html")), "Frontend was not installed.");
                Require(File.ReadAllText(Path.Combine(destination, "setup.log")).Contains("Shortcut skipped"), "Missing shortcut diagnostics.");
                VerifyLink(startMenu, destination);
                RunPython(destination, "import webview; from backend.api import app; assert app.title == 'Cafe One API'");

                RunPython(destination,
                    "import sqlite3; db=sqlite3.connect('backend/prisma/database.sqlite'); " +
                    "db.execute('CREATE TABLE SmokeSentinel (value TEXT)'); " +
                    "db.execute(\"INSERT INTO SmokeSentinel VALUES ('keep me')\"); db.commit()");
                Directory.Delete(blockedLink);

                Require(WindowsInstallation.Install(args[0], destination, desktop, startMenu), "Reinstall should create both shortcuts.");
                VerifyLink(desktop, destination);
                VerifyLink(startMenu, destination);
                RunPython(destination,
                    "import sqlite3; db=sqlite3.connect('backend/prisma/database.sqlite'); " +
                    "assert db.execute('SELECT value FROM SmokeSentinel').fetchone() == ('keep me',)");
                Console.WriteLine("PASS: installation, failed desktop shortcut with working Start menu shortcut, and reinstall preserving the database.");
                return 0;
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        private static void VerifyLink(string directory, string destination)
        {
            string path = Path.Combine(directory, "CafeOne.lnk");
            Require(File.Exists(path), "A requested Windows shortcut is missing.");
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true));
            dynamic shortcut = shell.CreateShortcut(path);
            Require(String.Equals((string)shortcut.TargetPath, Path.Combine(destination, "CafeOne.exe"),
                StringComparison.OrdinalIgnoreCase), "Shortcut target is incorrect.");
        }

        private static void RunPython(string destination, string command)
        {
            var start = new ProcessStartInfo(Path.Combine(destination, "python", "python.exe"), "-c \"" + command.Replace("\"", "\\\"") + "\"") {
                WorkingDirectory = destination,
                UseShellExecute = false
            };
            using (var process = Process.Start(start))
            {
                process.WaitForExit();
                Require(process.ExitCode == 0, "Bundled Python failed the database verification.");
            }
        }

        private static void Require(bool condition, string detail)
        {
            if (!condition) throw new InvalidOperationException(detail);
        }
    }
}
