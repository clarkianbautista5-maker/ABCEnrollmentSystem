using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Windows.Forms;

namespace ABCEnrollmentSystem.Forms
{
    public partial class TeacherDetailsForm : Form
    {
        private IRepository<Teacher> _repo;
        private Teacher _teacher;
        private int _step = 1;   // 1 = teacher details, 2 = login account (Add lang)

        public TeacherDetailsForm(IRepository<Teacher> repo, Teacher teacher)
        {
            InitializeComponent();
            _repo = repo;
            _teacher = teacher;

            if (_teacher != null)
            {
                txtTeacherId.Text = _teacher.TeacherId;
                txtFirstName.Text = _teacher.FirstName;
                txtMiddleName.Text = _teacher.MiddleName;
                txtLastName.Text = _teacher.LastName;
                txtTeacherId.ReadOnly = true;
            }

            ShowStep(1);

            this.Load += (s, e) =>
            {
                if (_teacher == null && !Session.IsAdmin)
                {
                    MessageBox.Show("Only the administrator can add a teacher.",
                        "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            };
        }
        private void ShowStep(int step)
        {
            _step = step;
            bool account = (step == 2);

            foreach (Control c in groupBox1.Controls)
            {
                if (c != pnlAccount)
                    c.Visible = !account;
            }

            pnlAccount.Visible = account;
            if (account)
            {
                pnlAccount.BringToFront();
            }
            else
            {
                pnlAccount.SendToBack();
            }


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_step == 1)
            {
                if (!ValidateInput())
                {
                    return;
                }

                if (_teacher == null)
                {
                    ShowStep(2);
                    txtUsername.Focus();
                    return;
                }
            }
            else
            {
                if (!ValidateAccount())
                {
                    return;
                }
            }

            // confirmation bago mag-save
            string message = _teacher == null
                ? "Do you want to save this new teacher?"
                : "Do you want to save the changes to this teacher?";

            DialogResult confirm = MessageBox.Show(message, "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.No)
            {
                return;
            }

            try
            {
                Teacher t = GetTeacher();
                if (_teacher == null)
                {
                    TeacherRepository teacherRepo = _repo as TeacherRepository;
                    if (teacherRepo == null)
                    {
                        throw new InvalidOperationException("Teacher repository is required to create an account.");
                    }
                    teacherRepo.AddWithAccount(t, txtUsername.Text.Trim(), txtPassword.Text);
                }
                else
                {
                    _repo.Update(t);
                }
                this.DialogResult = DialogResult.OK;
            }
            catch (DuplicateRecordException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (RecordNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_step == 2)
            {
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirm.Clear();

                ShowStep(1);
                return;
            }

            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Teacher ID at pangalan
        public bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtTeacherId.Text))
            {
                MessageBox.Show("Teacher ID is required.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeacherId.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First Name is required.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last Name is required.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }
            return true;
        }

        // Username at password
        private bool ValidateAccount()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }
            if (txtPassword.Text.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirm.Clear();
                txtConfirm.Focus();
                return false;
            }
            return true;
        }

        public Teacher GetTeacher()
        {
            Teacher t = new Teacher();
            t.TeacherId = txtTeacherId.Text.Trim();
            t.FirstName = txtFirstName.Text.Trim();
            t.MiddleName = txtMiddleName.Text.Trim();
            t.LastName = txtLastName.Text.Trim();
            return t;
        }

        private void TeacherDetailsForm_Load(object sender, EventArgs e)
        {

        }
    }
}