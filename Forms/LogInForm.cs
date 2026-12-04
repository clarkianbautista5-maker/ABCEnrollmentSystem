using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ABCEnrollmentSystem.Forms
{
    public partial class LogInForm : Form
    {
        private string _username, _password;
        public LogInForm()
        {
            InitializeComponent();
            ClearErrors();
            txtUser.KeyDown += txtUser_KeyDown;
            txtPass.KeyDown += txtPass_KeyDown;

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.PasswordChar = checkBox1.Checked ? '\0' : '●';

        }

        private void ClearErrors()
        {
            lblErrorUser.Text = string.Empty;
            lblerrorpass.Text = string.Empty;
            lblErrorUser.Visible = false;
            lblerrorpass.Visible = false;
        }
        private static void ShowError(Label label, string message)
        {
            label.Text = message;
            label.Visible = true;

        }

        private void LogInForm_Load(object sender, EventArgs e)
        {
            UpdateDateTime();
            Timer.Start();

            txtUser.Focus();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }
        private void UpdateDateTime()
        {
            DateTime now = DateTime.Now;

            string date = now.ToString("MMMM dd, yyyy");
            string time = now.ToString("hh:mm tt");

            if (lbldatedisplay.Text != date)
                lbldatedisplay.Text = date;

            if (lblTimeDisplay.Text != time)
                lblTimeDisplay.Text = time;
        }

        private bool CheckPassword(DataRow row, string password)
        {
            string stored = row["Password"].ToString();

            if (stored.StartsWith("PBKDF2$"))
                return PasswordHasher.Verify(password, stored);

            if (stored == password)
            {
                UserRepository.UpgradePassword(Convert.ToInt32(row["UserId"]), password);
                return true;
            }
            return false;
        }
        private void btnLogIn_Click(object sender, EventArgs e)
        {
            ClearErrors();

            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            bool hasError = false;

            if (string.IsNullOrEmpty(username))
            {
                ShowError(lblErrorUser, "Username is required.");
                hasError = true;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError(lblerrorpass, "Password is required.");
                hasError = true;
            }

            if (hasError)
            {
                return;
            }
            try
            {
                DataTable table = Database.GetTable(
                    "SELECT UserId, Username, Password, Role, TeacherId FROM Users WHERE Username = @k " +
                    "AND (TeacherId IS NULL OR TeacherId NOT IN (SELECT TeacherId FROM Teachers WHERE IsArchived = 1))", username);

                if (table.Rows.Count == 1 && CheckPassword(table.Rows[0], password))
                {
                    DataRow row = table.Rows[0];

                    Session.Start(
                        Convert.ToInt32(row["UserId"]),
                        row["Username"].ToString(),
                        row["Role"].ToString(),
                        row["TeacherId"].ToString());
                    LogRepository.AddUserLog("Login");

                    this.Hide();
                    MainForm main = new MainForm();
                    main.ShowDialog();


                    Session.Clear();

                    txtUser.Clear();
                    txtPass.Clear();
                    ClearErrors();
                    this.Show();
                    txtUser.Focus();
                }
                else
                {
                    ShowError(lblerrorpass, "Invalid username or password. Please try again.");
                    txtPass.Clear();
                    txtPass.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to log in. " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPass.Focus();
                e.SuppressKeyPress = true;
            }

        }

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogIn.PerformClick();
                e.SuppressKeyPress = true;
            }

        }
    }
}