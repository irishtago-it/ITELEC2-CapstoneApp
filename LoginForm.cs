using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CapstoneApp
{
    public class LoginForm : Form
    {
        TextBox txtUser;
        TextBox txtPass;
        Button btnLogin;
        Button btnCreate;
        Label lblMessage;

        // MainForm reads this to know who signed in
        public string SignedInUser { get; private set; }

        public LoginForm()
        {
            Text = "Login";
            ClientSize = new Size(330, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(new Label { Text = "Username", Left = 20, Top = 20, AutoSize = true });
            txtUser = new TextBox { Left = 20, Top = 40, Width = 290, MaxLength = 50 };
            Controls.Add(txtUser);

            Controls.Add(new Label { Text = "Password", Left = 20, Top = 75, AutoSize = true });
            txtPass = new TextBox { Left = 20, Top = 95, Width = 290, UseSystemPasswordChar = true, MaxLength = 128 };
            Controls.Add(txtPass);

            btnLogin = new Button { Text = "Log in", Left = 20, Top = 135, Width = 140 };
            btnLogin.Click += BtnLogin_Click;
            Controls.Add(btnLogin);

            btnCreate = new Button { Text = "Create account", Left = 170, Top = 135, Width = 140 };
            btnCreate.Click += BtnCreate_Click;
            Controls.Add(btnCreate);

            lblMessage = new Label { Left = 20, Top = 180, Width = 290, Height = 40, ForeColor = Color.Firebrick };
            Controls.Add(lblMessage);

            AcceptButton = btnLogin;   // Enter key = Log in
        }

        void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            try
            {
                if (UserRepository.ValidateLogin(username, txtPass.Text))
                {
                    SignedInUser = username;
                    Logger.Log("INFO", "Login success for user '" + username + "'");
                    DialogResult = DialogResult.OK;      // closes the form; Program opens MainForm
                    return;
                }

                // Same message for wrong user AND wrong password. Log the user name, never the password.
                Logger.Log("WARN", "Failed login for user '" + Truncate(username, 50) + "'");
                lblMessage.ForeColor = Color.Firebrick;
                lblMessage.Text = "Invalid username or password";
                txtPass.Clear();
                txtPass.Focus();
            }
            catch (SqlException ex)
            {
                Logger.Log("ERROR", "Login failed - database error: " + ex.Message);
                MessageBox.Show("The database is not available right now. Please try again in a moment.",
                    "Cannot log in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void BtnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                string error = UserRepository.CreateUser(txtUser.Text, txtPass.Text);
                if (error == null)
                {
                    lblMessage.ForeColor = Color.SeaGreen;
                    lblMessage.Text = "Account created. You can log in now.";
                    txtPass.Clear();
                }
                else
                {
                    lblMessage.ForeColor = Color.Firebrick;
                    lblMessage.Text = error;
                }
            }
            catch (SqlException ex)
            {
                Logger.Log("ERROR", "Create account - database error: " + ex.Message);
                MessageBox.Show("The database is not available right now. Please try again in a moment.",
                    "Cannot create account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        static string Truncate(string s, int max)
        {
            return s.Length <= max ? s : s.Substring(0, max);
        }
    }
}
