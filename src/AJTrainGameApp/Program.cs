using System;
using System.Threading;
using System.Windows.Forms;

namespace AJTrainGame
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
            {
                ReportCrash(e.Exception);
            };
            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                ReportCrash(e.ExceptionObject as Exception);
            };

            Application.Run(new MainForm());
        }

        private static void ReportCrash(Exception error)
        {
            string detail = error == null ? "No details were available." : error.Message;
            MessageBox.Show(
                "The game window hit a problem and has to close." + Environment.NewLine + Environment.NewLine +
                detail,
                "AJ Train Game",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
