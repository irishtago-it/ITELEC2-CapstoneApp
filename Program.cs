using System;
using System.Windows.Forms;

namespace CapstoneApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Logger.Version = Application.ProductVersion;
            Logger.Log("INFO", "App started");

            try
            {
                Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Logger.Log("ERROR", "Database setup failed: " + ex.Message);
                MessageBox.Show(
                    "The app could not reach its database.\n\n" +
                    "Make sure SQL Server LocalDB is installed, wait a few seconds, and try again.\n" +
                    "Details were written to: " + Logger.LogPath,
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Multi-form: the login form is shown first. Closing it with X returns
            // DialogResult.Cancel, so the program ends and MainForm never opens.
            string user;
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
                user = login.SignedInUser;
            }

            Application.Run(new MainForm(user));
            Logger.Log("INFO", "App closed");
        }
    }
}
