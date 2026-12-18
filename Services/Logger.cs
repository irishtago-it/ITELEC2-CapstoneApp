using System;
using System.Globalization;
using System.IO;

namespace CapstoneApp
{
    // Appends one line per event:  time | LEVEL | version | message
    // RULE: never pass a password (or anything secret) to Log().
    public static class Logger
    {
        public static string Version = "0.0.0";
        static readonly object padlock = new object();

        public static string LogPath
        {
            get { return Path.Combine(AppPaths.DataFolder, "app.log"); }
        }

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(AppPaths.DataFolder);
                // remove line breaks so one event is always exactly one line
                string clean = (message ?? "").Replace("\r", " ").Replace("\n", " ");
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                              + " | " + level + " | v" + Version + " | " + clean + Environment.NewLine;
                lock (padlock)
                {
                    File.AppendAllText(LogPath, line);
                }
            }
            catch (Exception)
            {
                // Logging must never crash the app. If the log cannot be written, carry on.
            }
        }
    }
}
