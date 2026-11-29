using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafeOne
{
    internal sealed class InstallerForm : Form
    {
        private readonly string destination = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "CafeOne");
        private readonly Label status = new Label();
        private readonly ProgressBar progress = new ProgressBar();
        private readonly Button install = new Button();
        private readonly CheckBox desktopShortcut = new CheckBox();
        private readonly CheckBox startMenuShortcut = new CheckBox();
        private bool installing;
        private bool ready;

        public InstallerForm()
        {
            Text = "نصب کافه وان";
            ClientSize = new Size(550, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(248, 244, 237);
            ForeColor = Color.FromArgb(37, 27, 22);
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            var layout = new TableLayoutPanel {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8, Padding = new Padding(30, 22, 30, 22)
            };
            foreach (var height in new[] { 47, 45, 34, 33, 33, 47, 25 })
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(new Label {
                Text = "کافه وان", Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 22, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);
            layout.Controls.Add(new Label {
                Text = "نرم‌افزار مدیریت فروش و عملیات کافه", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);
            layout.Controls.Add(new Label {
                Text = "محل نصب: " + destination, Dock = DockStyle.Fill, AutoEllipsis = true,
                Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(102, 89, 80)
            }, 0, 2);

            desktopShortcut.Text = "ساخت میان‌بر روی دسکتاپ";
            desktopShortcut.Checked = true;
            desktopShortcut.Dock = DockStyle.Fill;
            layout.Controls.Add(desktopShortcut, 0, 3);

            startMenuShortcut.Text = "افزودن به منوی شروع";
            startMenuShortcut.Checked = true;
            startMenuShortcut.Dock = DockStyle.Fill;
            layout.Controls.Add(startMenuShortcut, 0, 4);

            status.Text = "برای نصب، روی دکمهٔ زیر کلیک کنید.";
            status.AccessibleName = "وضعیت نصب";
            status.Dock = DockStyle.Fill;
            status.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(status, 0, 5);
            progress.Dock = DockStyle.Fill;
            progress.Visible = false;
            layout.Controls.Add(progress, 0, 6);

            install.Text = "نصب کافه وان";
            install.Dock = DockStyle.Fill;
            install.Margin = new Padding(3, 10, 3, 0);
            install.FlatStyle = FlatStyle.Flat;
            install.FlatAppearance.BorderSize = 0;
            install.BackColor = Color.FromArgb(61, 43, 32);
            install.ForeColor = Color.White;
            install.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            install.Click += InstallClicked;
            layout.Controls.Add(install, 0, 7);
            AcceptButton = install;
            Controls.Add(layout);
        }

        private async void InstallClicked(object sender, EventArgs args)
        {
            if (ready)
            {
                try { Process.Start(Path.Combine(destination, "CafeOne.exe")); Close(); }
                catch (Exception error) { ShowError(error); }
                return;
            }

            installing = true;
            install.Enabled = desktopShortcut.Enabled = startMenuShortcut.Enabled = false;
            progress.Visible = true;
            progress.Style = ProgressBarStyle.Marquee;
            status.Text = "در حال آماده‌سازی فایل‌ها و پایگاه‌داده…";
            bool makeDesktop = desktopShortcut.Checked;
            bool makeStartMenu = startMenuShortcut.Checked;
            try
            {
                bool shortcutsCreated = await Task.Run(() => WindowsInstallation.Install(
                    AppDomain.CurrentDomain.BaseDirectory,
                    destination,
                    makeDesktop ? WindowsInstallation.ShortcutFolder(Environment.SpecialFolder.DesktopDirectory) : null,
                    makeStartMenu ? WindowsInstallation.ShortcutFolder(Environment.SpecialFolder.Programs) : null));
                ready = true;
                progress.Style = ProgressBarStyle.Blocks;
                progress.Value = 100;
                status.Text = shortcutsCreated
                    ? "نصب کامل شد."
                    : "نصب کامل شد. بعضی میان‌برها ساخته نشدند. برنامه را با دکمهٔ زیر باز کنید.";
                install.Text = "باز کردن کافه وان";
            }
            catch (Exception error)
            {
                progress.Visible = false;
                status.Text = "نصب انجام نشد.";
                desktopShortcut.Enabled = startMenuShortcut.Enabled = true;
                ShowError(error);
            }
            finally
            {
                installing = false;
                install.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (installing) e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void ShowError(Exception error)
        {
            MessageBox.Show(this, error.Message, "نصب کافه وان", MessageBoxButtons.OK,
                MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallerForm());
        }
    }

    internal static class WindowsInstallation
    {
        internal static bool Install(string packageDirectory, string destination, string desktop, string startMenu)
        {
            if (!Environment.Is64BitOperatingSystem)
                throw new InvalidOperationException("این نسخه برای ویندوز ۶۴ بیتی ساخته شده است.");

            string payload = Path.Combine(packageDirectory, "payload");
            if (!File.Exists(Path.Combine(payload, "python", "python.exe")))
                throw new InvalidOperationException("ابتدا کل فایل ZIP را از حالت فشرده خارج کنید و نصب‌کننده را از پوشهٔ استخراج‌شده باز کنید.");
            if (!HasWebView2())
            {
                string bootstrapper = Path.Combine(packageDirectory, "WebView2Setup.exe");
                if (!File.Exists(bootstrapper))
                    throw new InvalidOperationException("فایل WebView2Setup.exe یافت نشد. کل بسته را دوباره استخراج کنید.");
                using (var setup = Process.Start(new ProcessStartInfo(bootstrapper, "/silent /install") { UseShellExecute = false }))
                {
                    if (!setup.WaitForExit(240000) || !HasWebView2())
                        throw new InvalidOperationException("نصب WebView2 کامل نشد. اتصال اینترنت را بررسی کنید و دوباره تلاش کنید.");
                }
            }
            foreach (var process in Process.GetProcessesByName("pythonw"))
                using (process)
                {
                    string executable;
                    try { executable = process.MainModule.FileName; }
                    catch (System.ComponentModel.Win32Exception) { continue; }
                    catch (InvalidOperationException) { continue; }
                    if (executable.StartsWith(destination + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("ابتدا کافه وان را ببندید و دوباره نصب را انجام دهید.");
                }

            foreach (var source in Directory.EnumerateFiles(payload, "*", SearchOption.AllDirectories))
            {
                string target = Path.Combine(destination, source.Substring(payload.Length + 1));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(source, target, true);
            }

            string python = Path.Combine(destination, "python", "python.exe");
            var startInfo = new ProcessStartInfo(python, "-m runtime.initialize_database") {
                WorkingDirectory = destination, UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
            };
            startInfo.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
            using (var process = Process.Start(startInfo))
            {
                var stdout = process.StandardOutput.ReadToEndAsync();
                var stderr = process.StandardError.ReadToEndAsync();
                process.WaitForExit();
                var details = stdout.Result + stderr.Result;
                File.WriteAllText(Path.Combine(destination, "setup.log"), details);
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("آماده‌سازی پایگاه‌داده انجام نشد. گزارش نصب در setup.log ذخیره شد.");
            }

            bool desktopCreated = desktop == null || TryCreateShortcut(destination, desktop);
            bool startMenuCreated = startMenu == null || TryCreateShortcut(destination, startMenu);
            return desktopCreated && startMenuCreated;
        }

        private static bool HasWebView2()
        {
            const string keyName = @"SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";
            foreach (var hive in new[] { Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryHive.CurrentUser })
                using (var root = Microsoft.Win32.RegistryKey.OpenBaseKey(hive, Microsoft.Win32.RegistryView.Registry32))
                using (var key = root.OpenSubKey(keyName))
                {
                    if (key == null) continue;
                    Version version;
                    if (Version.TryParse(Convert.ToString(key.GetValue("pv")), out version) && version > new Version(0, 0, 0, 0))
                        return true;
                }
            return false;
        }

        internal static string ShortcutFolder(Environment.SpecialFolder folder)
        {
            try { return Environment.GetFolderPath(folder); }
            catch (System.Security.SecurityException) { return String.Empty; }
            catch (UnauthorizedAccessException) { return String.Empty; }
        }

        private static bool TryCreateShortcut(string destination, string directory)
        {
            try
            {
                if (!Directory.Exists(directory))
                    throw new DirectoryNotFoundException("Windows shortcut folder is unavailable.");

                string path = Path.Combine(directory, "CafeOne.lnk");
                var shellType = Type.GetTypeFromProgID("WScript.Shell", true);
                dynamic shell = Activator.CreateInstance(shellType);
                dynamic shortcut = shell.CreateShortcut(path);
                shortcut.TargetPath = Path.Combine(destination, "CafeOne.exe");
                shortcut.WorkingDirectory = destination;
                shortcut.Description = "کافه وان";
                shortcut.Save();
                return true;
            }
            catch (Exception error)
            {
                // The application is already installed. Shell or log failures cannot change that result.
                try
                {
                    File.AppendAllText(Path.Combine(destination, "setup.log"),
                        Environment.NewLine + "Shortcut skipped (" + directory + "): " + error.Message + Environment.NewLine);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
                catch (System.Security.SecurityException) { }
                return false;
            }
        }
    }
}
