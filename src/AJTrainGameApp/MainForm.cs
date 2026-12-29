using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace AJTrainGame
{
    internal sealed class MainForm : Form
    {
        private const string AppTitle = "AJ Train Game";
        private const string LiveUrl = "https://www.ajkl.bar/train-game";
        private const string RuntimeHelpUrl = "https://go.microsoft.com/fwlink/p/?LinkId=2124703";
        private const string OfflineHost = "train-game.local";

        private readonly Label _status;
        private WebView2 _web;
        private bool _started;
        private bool _shuttingDown;

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        public MainForm()
        {
            Text = AppTitle;
            MinimumSize = new Size(520, 400);
            Size = new Size(1000, 760);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = false;
            ShowIcon = true;
            ApplySavedBounds();

            _status = new Label();
            _status.Dock = DockStyle.Fill;
            _status.TextAlign = ContentAlignment.MiddleCenter;
            _status.Text = "Starting the train game. Please wait.";
            _status.AccessibleName = "Status";
            _status.AccessibleDescription = "Status of the train game window";
            _status.TabStop = true;
            Controls.Add(_status);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _status.Focus();
            TryForeground();
            if (!_started)
            {
                _started = true;
                BeginInitialise();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _shuttingDown = true;
            SaveWindowState();
            base.OnFormClosing(e);
        }

        private void TryForeground()
        {
            try
            {
                SetForegroundWindow(Handle);
            }
            catch (Exception)
            {
            }
        }

        private async void BeginInitialise()
        {
            if (TryGetRuntimeVersion() == null)
            {
                ShowRuntimeMissing();
                return;
            }

            _web = new WebView2();
            _web.Dock = DockStyle.Fill;
            _web.TabIndex = 0;
            _web.AccessibleName = "Train game";
            Controls.Add(_web);
            _web.BringToFront();

            try
            {
                string dataFolder = Path.Combine(AppPaths.LocalFolder, "WebView2");
                Directory.CreateDirectory(dataFolder);
                CoreWebView2Environment environment =
                    await CoreWebView2Environment.CreateAsync(null, dataFolder);
                await _web.EnsureCoreWebView2Async(environment);
            }
            catch (Exception error)
            {
                ShowStartupFailure(error);
                return;
            }

            if (_shuttingDown)
            {
                return;
            }

            try
            {
                CoreWebView2 core = _web.CoreWebView2;
                ApplySettings(core);
                core.NavigationCompleted += OnNavigationCompleted;
                core.NewWindowRequested += OnNewWindowRequested;
                core.ProcessFailed += OnProcessFailed;
                Navigate();
            }
            catch (Exception error)
            {
                ShowStartupFailure(error);
            }
        }

        // Every setting is optional: an older WebView2 runtime may not support one
        // of them, and a missing setting must never stop the window from opening.
        private static void ApplySettings(CoreWebView2 core)
        {
            TrySet(delegate { core.Settings.AreDevToolsEnabled = false; });
            TrySet(delegate { core.Settings.IsStatusBarEnabled = false; });
            TrySet(delegate { core.Settings.AreDefaultContextMenusEnabled = true; });
            TrySet(delegate { core.Settings.AreBrowserAcceleratorKeysEnabled = true; });
            TrySet(delegate { core.Settings.IsZoomControlEnabled = true; });
            TrySet(delegate { core.Settings.IsPasswordAutosaveEnabled = false; });
            TrySet(delegate { core.Settings.IsGeneralAutofillEnabled = false; });
            TrySet(delegate { core.Settings.IsSwipeNavigationEnabled = false; });
        }

        private static void TrySet(Action action)
        {
            try
            {
                action();
            }
            catch (Exception)
            {
            }
        }

        private static string TryGetRuntimeVersion()
        {
            try
            {
                return CoreWebView2Environment.GetAvailableBrowserVersionString();
            }
            catch (WebView2RuntimeNotFoundException)
            {
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void Navigate()
        {
            if (_web == null || _web.CoreWebView2 == null)
            {
                return;
            }

            CoreWebView2 core = _web.CoreWebView2;
            string offlinePage = AppPaths.OfflinePage;
            try
            {
                if (File.Exists(offlinePage))
                {
                    core.SetVirtualHostNameToFolderMapping(
                        OfflineHost,
                        Path.GetDirectoryName(offlinePage),
                        CoreWebView2HostResourceAccessKind.Allow);
                    core.Navigate("https://" + OfflineHost + "/index.html");
                    return;
                }
            }
            catch (Exception)
            {
            }

            core.Navigate(LiveUrl);
        }

        private void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (_shuttingDown)
            {
                return;
            }

            if (e.IsSuccess)
            {
                RemoveStatusLabel();
                _web.Focus();
                return;
            }

            string detail = DescribeError(e.WebErrorStatus);
            DialogResult answer = MessageBox.Show(
                this,
                "The game page did not load." + Environment.NewLine + Environment.NewLine +
                detail + Environment.NewLine + Environment.NewLine +
                "Check the internet connection, then choose Retry.",
                AppTitle,
                MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Warning);
            if (answer == DialogResult.Retry)
            {
                Navigate();
            }
            else if (_status != null && !_status.IsDisposed)
            {
                _status.Text = "The game page did not load. Press Control R to try again.";
            }
        }

        private static string DescribeError(CoreWebView2WebErrorStatus status)
        {
            switch (status)
            {
                case CoreWebView2WebErrorStatus.HostNameNotResolved:
                case CoreWebView2WebErrorStatus.ServerUnreachable:
                case CoreWebView2WebErrorStatus.ConnectionAborted:
                case CoreWebView2WebErrorStatus.ConnectionReset:
                case CoreWebView2WebErrorStatus.Disconnected:
                case CoreWebView2WebErrorStatus.Timeout:
                case CoreWebView2WebErrorStatus.CannotConnect:
                    return "The computer could not reach the game website.";
                case CoreWebView2WebErrorStatus.ErrorHttpInvalidServerResponse:
                    return "The game website sent back a response the game could not read.";
                default:
                    return "The website reported: " + status.ToString() + ".";
            }
        }

        private void RemoveStatusLabel()
        {
            if (_status == null || _status.IsDisposed)
            {
                return;
            }
            Controls.Remove(_status);
            _status.Dispose();
        }

        private void OnNewWindowRequested(object sender, CoreWebView2NewWindowRequestedEventArgs e)
        {
            e.Handled = true;
            try
            {
                Process.Start(e.Uri);
            }
            catch (Exception)
            {
            }
        }

        private void OnProcessFailed(object sender, CoreWebView2ProcessFailedEventArgs e)
        {
            if (_shuttingDown)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(
                this,
                "The part of the game that shows the page stopped working. Choose Retry to load the game again.",
                AppTitle,
                MessageBoxButtons.RetryCancel,
                MessageBoxIcon.Warning);
            if (answer == DialogResult.Retry)
            {
                try
                {
                    Navigate();
                }
                catch (Exception)
                {
                }
            }
        }

        private void ShowRuntimeMissing()
        {
            DialogResult answer = MessageBox.Show(
                this,
                "This game needs a free Microsoft component called the Edge WebView2 Runtime, and it is not installed on this computer." + Environment.NewLine + Environment.NewLine +
                "Press Enter to open the Microsoft download page. Install the Evergreen Runtime, then open the game again.",
                AppTitle,
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Information);
            if (answer == DialogResult.OK)
            {
                try
                {
                    Process.Start(RuntimeHelpUrl);
                }
                catch (Exception)
                {
                }
            }
            Close();
        }

        private void ShowStartupFailure(Exception error)
        {
            MessageBox.Show(
                this,
                "The game window could not start." + Environment.NewLine + Environment.NewLine +
                error.Message + Environment.NewLine + Environment.NewLine +
                "Close the game and try again. If it keeps happening, the Edge WebView2 Runtime may need reinstalling from Microsoft's website.",
                AppTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Close();
        }

        private void ApplySavedBounds()
        {
            try
            {
                string file = AppPaths.WindowStateFile;
                if (!File.Exists(file))
                {
                    return;
                }

                string[] parts = File.ReadAllText(file).Split(',');
                if (parts.Length < 5)
                {
                    return;
                }

                int x, y, width, height, maximised;
                if (!int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y) ||
                    !int.TryParse(parts[2], out width) || !int.TryParse(parts[3], out height))
                {
                    return;
                }
                if (!int.TryParse(parts[4], out maximised))
                {
                    maximised = 0;
                }

                if (width < MinimumSize.Width || height < MinimumSize.Height)
                {
                    return;
                }

                Rectangle saved = new Rectangle(x, y, width, height);
                if (!IsVisibleOnAnyScreen(saved))
                {
                    return;
                }

                StartPosition = FormStartPosition.Manual;
                Bounds = saved;
                if (maximised == 1)
                {
                    WindowState = FormWindowState.Maximized;
                }
            }
            catch (Exception)
            {
            }
        }

        private static bool IsVisibleOnAnyScreen(Rectangle rect)
        {
            foreach (Screen screen in Screen.AllScreens)
            {
                Rectangle overlap = Rectangle.Intersect(screen.WorkingArea, rect);
                if (overlap.Width >= 120 && overlap.Height >= 80)
                {
                    return true;
                }
            }
            return false;
        }

        private void SaveWindowState()
        {
            try
            {
                Rectangle rect = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                int maximised = WindowState == FormWindowState.Maximized ? 1 : 0;
                Directory.CreateDirectory(AppPaths.LocalFolder);
                File.WriteAllText(
                    AppPaths.WindowStateFile,
                    string.Format("{0},{1},{2},{3},{4}", rect.X, rect.Y, rect.Width, rect.Height, maximised));
            }
            catch (Exception)
            {
            }
        }
    }
}
