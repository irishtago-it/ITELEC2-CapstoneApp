using System;
using System.IO;

namespace CapstoneApp
{
    // Saves ONE setting (the last course selected) to a text file in the user's AppData folder.
    public static class SettingsStore
    {
        static string SettingsFile
        {
            get { return Path.Combine(AppPaths.DataFolder, "settings.txt"); }
        }

        public static string LoadLastCourse()
        {
            try
            {
                if (File.Exists(SettingsFile)) return File.ReadAllText(SettingsFile).Trim();
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.Log("WARN", "Could not read settings (access denied): " + ex.Message);
            }
            catch (IOException ex)
            {
                Logger.Log("WARN", "Could not read settings: " + ex.Message);
            }
            return "";
        }

        // Returns true if saved. If not, "error" holds a friendly message for the user.
        public static bool SaveLastCourse(string course, out string error)
        {
            error = null;
            try
            {
                Directory.CreateDirectory(AppPaths.DataFolder);
                File.WriteAllText(SettingsFile, course ?? "");
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                error = "The app is not allowed to save your settings in your user folder.";
                Logger.Log("ERROR", "Failed to save settings (access denied): " + ex.Message);
                return false;
            }
            catch (IOException ex)
            {
                error = "Your settings could not be saved. Check that the disk is not full or locked, then try again.";
                Logger.Log("ERROR", "Failed to save settings: " + ex.Message);
                return false;
            }
        }
    }
}
