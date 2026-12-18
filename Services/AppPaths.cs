using System;
using System.IO;

namespace CapstoneApp
{
    // One place that knows where user data lives: %AppData%\ITELEC2Capstone
    // (never the install folder, never a hard-coded C:\Users\YourName path).
    public static class AppPaths
    {
        public const string AppName = "ITELEC2Capstone";

        public static string DataFolder
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    AppName);
            }
        }
    }
}
