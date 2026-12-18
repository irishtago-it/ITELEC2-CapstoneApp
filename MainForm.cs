using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CapstoneApp
{
    public class MainForm : Form
    {
        readonly string userName;
        bool loading = true;

        Label lblWelcome;
        Label lblVersion;
        ComboBox cboCourse;
        TextBox txtName;
        Button btnAdd;
        Button btnExport;
        Button btnAbout;
        DataGridView grid;

        // The signed-in user name arrives through the constructor.
        public MainForm(string userName)
        {
            this.userName = userName;

            Text = "Capstone App v1.0.1";
            ClientSize = new Size(640, 420);
            StartPosition = FormStartPosition.CenterScreen;

            lblWelcome = new Label { Text = "Welcome, " + userName, Left = 15, Top = 12, AutoSize = true,
                                     Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            Controls.Add(lblWelcome);

            Controls.Add(new Label { Text = "Course:", Left = 15, Top = 48, AutoSize = true });
            cboCourse = new ComboBox { Left = 70, Top = 44, Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            cboCourse.Items.AddRange(new object[] { "BSIT", "BSCS", "BSIS" });
            cboCourse.SelectedIndexChanged += CboCourse_SelectedIndexChanged;
            Controls.Add(cboCourse);

            Controls.Add(new Label { Text = "Student name:", Left = 180, Top = 48, AutoSize = true });
            txtName = new TextBox { Left = 265, Top = 44, Width = 200, MaxLength = 100 };
            Controls.Add(txtName);

            btnAdd = new Button { Text = "Add student", Left = 475, Top = 42, Width = 150 };
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            grid = new DataGridView
            {
                Left = 15, Top = 80, Width = 610, Height = 280,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(grid);

            btnExport = new Button { Text = "Export report (CSV)", Left = 15, Top = 372, Width = 160,
                                     Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnExport.Click += BtnExport_Click;
            Controls.Add(btnExport);

            btnAbout = new Button { Text = "About", Left = 185, Top = 372, Width = 80,
                                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnAbout.Click += BtnAbout_Click;
            Controls.Add(btnAbout);

            // Version shown on the main form
            lblVersion = new Label { Text = "Version " + Application.ProductVersion, AutoSize = true,
                                     Left = 520, Top = 378, Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            Controls.Add(lblVersion);

            Load += MainForm_Load;
        }

        void MainForm_Load(object sender, EventArgs e)
        {
            // restore the saved setting (last course used)
            string saved = SettingsStore.LoadLastCourse();
            int index = cboCourse.Items.IndexOf(saved);
            cboCourse.SelectedIndex = index >= 0 ? index : 0;
            loading = false;

            LoadStudents();
        }

        void LoadStudents()
        {
            try
            {
                grid.DataSource = StudentRepository.GetAll();
            }
            catch (SqlException ex)
            {
                Logger.Log("ERROR", "Load students failed: " + ex.Message);
                MessageBox.Show("The student list could not be loaded. Please try again.",
                    "Database problem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void CboCourse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;   // ignore the change we make ourselves while loading
            string error;
            if (!SettingsStore.SaveLastCourse(cboCourse.SelectedItem.ToString(), out error))
                MessageBox.Show(error, "Settings not saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Please type the student's name.", "Missing name",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                StudentRepository.Add(name, cboCourse.SelectedItem.ToString());
                txtName.Clear();
                LoadStudents();
            }
            catch (SqlException ex)
            {
                Logger.Log("ERROR", "Add student failed: " + ex.Message);
                MessageBox.Show("The student could not be saved. Please try again.",
                    "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void BtnExport_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV file (*.csv)|*.csv";
                dlg.FileName = "students_" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                dlg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    CsvExporter.Export(StudentRepository.GetAll(), dlg.FileName);
                    Logger.Log("INFO", "Report exported by '" + userName + "'");
                    MessageBox.Show("Report saved:\n" + dlg.FileName, "Export complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (UnauthorizedAccessException ex)
                {
                    Logger.Log("ERROR", "Export failed (access denied): " + ex.Message);
                    MessageBox.Show("You are not allowed to save in that folder. Choose another folder.",
                        "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (IOException ex)
                {
                    // e.g. the file is already open in Excel
                    Logger.Log("ERROR", "Export failed: " + ex.Message);
                    MessageBox.Show("The file could not be written. If it is open in Excel, close it and try again.",
                        "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (SqlException ex)
                {
                    Logger.Log("ERROR", "Export failed - database: " + ex.Message);
                    MessageBox.Show("The data could not be read from the database.",
                        "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Capstone App\nVersion " + Application.ProductVersion +
                            "\nSigned in as: " + userName +
                            "\nLog file: " + Logger.LogPath,
                            "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
