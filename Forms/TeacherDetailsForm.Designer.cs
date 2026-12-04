namespace ABCEnrollmentSystem.Forms
{
    partial class TeacherDetailsForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtTeacherId = new TextBox();
            label2 = new Label();
            txtFirstName = new TextBox();
            label3 = new Label();
            txtMiddleName = new TextBox();
            label4 = new Label();
            txtLastName = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            pnlAccount = new Panel();
            txtConfirm = new TextBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            pnlAccount.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(26, 38, 64);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTeacherId);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMiddleName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.ForeColor = Color.FromArgb(242, 184, 75);
            groupBox1.Location = new Point(12, 16);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(451, 204);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Teacher Details";
            // 
            // label1
            // 
            label1.ForeColor = Color.FromArgb(232, 238, 252);
            label1.Location = new Point(50, 37);
            label1.Name = "label1";
            label1.Size = new Size(114, 31);
            label1.TabIndex = 4;
            label1.Text = "Teacher ID";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtTeacherId
            // 
            txtTeacherId.BackColor = Color.FromArgb(34, 50, 83);
            txtTeacherId.BorderStyle = BorderStyle.FixedSingle;
            txtTeacherId.ForeColor = Color.FromArgb(232, 238, 252);
            txtTeacherId.Location = new Point(176, 33);
            txtTeacherId.Margin = new Padding(3, 4, 3, 4);
            txtTeacherId.Name = "txtTeacherId";
            txtTeacherId.Size = new Size(268, 27);
            txtTeacherId.TabIndex = 0;
            // 
            // label2
            // 
            label2.ForeColor = Color.FromArgb(232, 238, 252);
            label2.Location = new Point(50, 75);
            label2.Name = "label2";
            label2.Size = new Size(114, 31);
            label2.TabIndex = 5;
            label2.Text = "First Name";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = Color.FromArgb(34, 50, 83);
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.ForeColor = Color.FromArgb(232, 238, 252);
            txtFirstName.Location = new Point(176, 71);
            txtFirstName.Margin = new Padding(3, 4, 3, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(268, 27);
            txtFirstName.TabIndex = 1;
            // 
            // label3
            // 
            label3.ForeColor = Color.FromArgb(232, 238, 252);
            label3.Location = new Point(14, 111);
            label3.Name = "label3";
            label3.Size = new Size(155, 31);
            label3.TabIndex = 6;
            label3.Text = "Middle Name (optional)";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtMiddleName
            // 
            txtMiddleName.BackColor = Color.FromArgb(34, 50, 83);
            txtMiddleName.BorderStyle = BorderStyle.FixedSingle;
            txtMiddleName.ForeColor = Color.FromArgb(232, 238, 252);
            txtMiddleName.Location = new Point(176, 108);
            txtMiddleName.Margin = new Padding(3, 4, 3, 4);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(268, 27);
            txtMiddleName.TabIndex = 2;
            // 
            // label4
            // 
            label4.ForeColor = Color.FromArgb(232, 238, 252);
            label4.Location = new Point(50, 149);
            label4.Name = "label4";
            label4.Size = new Size(114, 31);
            label4.TabIndex = 7;
            label4.Text = "Last Name";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLastName
            // 
            txtLastName.BackColor = Color.FromArgb(34, 50, 83);
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.ForeColor = Color.FromArgb(232, 238, 252);
            txtLastName.Location = new Point(176, 145);
            txtLastName.Margin = new Padding(3, 4, 3, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(268, 27);
            txtLastName.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(242, 184, 75);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.FromArgb(16, 25, 43);
            btnSave.Location = new Point(283, 309);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 40);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(26, 38, 64);
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(46, 63, 102);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.FromArgb(232, 238, 252);
            btnCancel.Location = new Point(401, 309);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(91, 40);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlAccount
            // 
            pnlAccount.BackColor = Color.Transparent;
            pnlAccount.Controls.Add(txtConfirm);
            pnlAccount.Controls.Add(txtPassword);
            pnlAccount.Controls.Add(txtUsername);
            pnlAccount.Controls.Add(label7);
            pnlAccount.Controls.Add(label6);
            pnlAccount.Controls.Add(label5);
            pnlAccount.Location = new Point(12, 12);
            pnlAccount.Name = "pnlAccount";
            pnlAccount.Size = new Size(458, 227);
            pnlAccount.TabIndex = 8;
            // 
            // txtConfirm
            // 
            txtConfirm.BackColor = Color.FromArgb(34, 50, 83);
            txtConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtConfirm.ForeColor = Color.FromArgb(232, 238, 252);
            txtConfirm.Location = new Point(155, 117);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.PasswordChar = '●';
            txtConfirm.Size = new Size(207, 27);
            txtConfirm.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(34, 50, 83);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.ForeColor = Color.FromArgb(232, 238, 252);
            txtPassword.Location = new Point(155, 75);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(207, 27);
            txtPassword.TabIndex = 4;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(34, 50, 83);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.ForeColor = Color.FromArgb(232, 238, 252);
            txtUsername.Location = new Point(155, 33);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(207, 27);
            txtUsername.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 117);
            label7.Name = "label7";
            label7.Size = new Size(130, 20);
            label7.TabIndex = 2;
            label7.Text = "Confirm Password:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(71, 75);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 1;
            label6.Text = "Password:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(232, 238, 252);
            label5.Location = new Point(66, 33);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 0;
            label5.Text = "Username:";
            // 
            // TeacherDetailsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 25, 43);
            CancelButton = btnCancel;
            ClientSize = new Size(527, 363);
            Controls.Add(groupBox1);
            Controls.Add(pnlAccount);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            ForeColor = Color.FromArgb(232, 238, 252);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TeacherDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Teacher Details";
            Load += TeacherDetailsForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            pnlAccount.ResumeLayout(false);
            pnlAccount.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTeacherId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private Panel pnlAccount;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtConfirm;
        private TextBox txtPassword;
        private TextBox txtUsername;
    }
}