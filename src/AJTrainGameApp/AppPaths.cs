using System;
using System.IO;

namespace AJTrainGame
{
    internal static class AppPaths
    {
        public static string BaseFolder
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        public static string LocalFolder
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AJTrainGame");
            }
        }

        public static string WindowStateFile
        {
            get { return Path.Combine(LocalFolder, "window.txt"); }
        }

        public static string OfflinePage
        {
            get { return Path.Combine(BaseFolder, "game", "index.html"); }
        }
    }
}
