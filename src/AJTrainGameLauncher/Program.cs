using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Windows.Forms;

namespace AJTrainGameLauncher
{
    internal static class Program
    {
        private const string AppTitle = "AJ Train Game";
        private const string AppVersion = "1.0.0";
        private const string InnerExe = "AJTrainGameApp.exe";
        private const string PayloadName = "payload.zip";
        private const string ReadyMarker = ".ready";

        [STAThread]
        private static void Main()
        {
            try
            {
                string appRoot = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AJTrainGame", "app", AppVersion);
                string exePath = Path.Combine(appRoot, InnerExe);
                string marker = Path.Combine(appRoot, ReadyMarker);

                if (!File.Exists(marker) || !File.Exists(exePath))
                {
                    Unpack(appRoot);
                }

                ProcessStartInfo start = new ProcessStartInfo(exePath);
                start.WorkingDirectory = appRoot;
                start.UseShellExecute = false;
                Process.Start(start);
            }
            catch (Exception error)
            {
                MessageBox.Show(
                    "The train game could not start." + Environment.NewLine + Environment.NewLine +
                    error.Message + Environment.NewLine + Environment.NewLine +
                    "Close this message and open the game again.",
                    AppTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void Unpack(string appRoot)
        {
            string parent = Path.GetDirectoryName(appRoot);
            Directory.CreateDirectory(parent);

            string staging = appRoot + ".unpacking";
            if (Directory.Exists(staging))
            {
                Directory.Delete(staging, true);
            }
            Directory.CreateDirectory(staging);

            try
            {
                string zipPath = Path.Combine(staging, PayloadName);
                using (Stream payload = Assembly.GetExecutingAssembly().GetManifestResourceStream(PayloadName))
                {
                    if (payload == null)
                    {
                        throw new InvalidOperationException("The game files are missing from this download.");
                    }
                    using (FileStream file = File.Create(zipPath))
                    {
                        payload.CopyTo(file);
                    }
                }

                ZipFile.ExtractToDirectory(zipPath, staging);
                File.Delete(zipPath);
                File.WriteAllText(Path.Combine(staging, ReadyMarker), DateTime.UtcNow.ToString("o"));

                if (Directory.Exists(appRoot))
                {
                    Directory.Delete(appRoot, true);
                }
                Directory.Move(staging, appRoot);
            }
            catch (Exception)
            {
                try
                {
                    if (Directory.Exists(staging))
                    {
                        Directory.Delete(staging, true);
                    }
                }
                catch (Exception)
                {
                }
                throw;
            }
        }
    }
}
