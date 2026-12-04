namespace ABCEnrollmentSystem.Forms
{
    partial class StudentDetailsForm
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
            txtStudentId = new TextBox();
            label2 = new Label();
            txtFirstName = new TextBox();
            label3 = new Label();
            txtMiddleName = new TextBox();
            label4 = new Label();
            txtLastName = new TextBox();
            label5 = new Label();
            txtHouseNo = new TextBox();
            label6 = new Label();
            txtStreet = new TextBox();
            label7 = new Label();
            txtMunicipality = new TextBox();
            label8 = new Label();
            txtProvince = new TextBox();
            label9 = new Label();
            txtZipCode = new TextBox();
            label10 = new Label();
            dtpBirthDate = new DateTimePicker();
            label11 = new Label();
            cboGender = new ComboBox();
            label12 = new Label();
            txtMobile = new TextBox();
            label13 = new Label();
            txtLandline = new TextBox();
            label14 = new Label();
            txtEmail = new TextBox();
            groupBox2 = new GroupBox();
            label15 = new Label();
            txtGuardianName = new TextBox();
            label16 = new Label();
            txtGuardianAddress = new TextBox();
            label17 = new Label();
            txtGuardianMobile = new TextBox();
            label18 = new Label();
            txtGuardianLandline = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(26, 38, 64);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtStudentId);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtMiddleName);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtHouseNo);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtStreet);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtMunicipality);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtProvince);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(txtZipCode);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(dtpBirthDate);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(cboGender);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(txtMobile);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(txtLandline);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.ForeColor = Color.FromArgb(242, 184, 75);
            groupBox1.Location = new Point(14, 20);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(466, 573);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student Profile Details";
            // 
            // label1
            // 
            label1.ForeColor = Color.FromArgb(232, 238, 252);
            label1.Location = new Point(35, 33);
            label1.Name = "label1";
            label1.Size = new Size(143, 31);
            label1.TabIndex = 14;
            label1.Text = "Student ID";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStudentId
            // 
            txtStudentId.BackColor = Color.FromArgb(34, 50, 83);
            txtStudentId.BorderStyle = BorderStyle.FixedSingle;
            txtStudentId.ForeColor = Color.FromArgb(232, 238, 252);
            txtStudentId.Location = new Point(184, 29);
            txtStudentId.Margin = new Padding(3, 4, 3, 4);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.ReadOnly = true;
            txtStudentId.Size = new Size(257, 27);
            txtStudentId.TabIndex = 0;
            // 
            // label2
            // 
            label2.ForeColor = Color.FromArgb(232, 238, 252);
            label2.Location = new Point(35, 71);
            label2.Name = "label2";
            label2.Size = new Size(143, 31);
            label2.TabIndex = 15;
            label2.Text = "First Name";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = Color.FromArgb(34, 50, 83);
            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.ForeColor = Color.FromArgb(232, 238, 252);
            txtFirstName.Location = new Point(184, 67);
            txtFirstName.Margin = new Padding(3, 4, 3, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(257, 27);
            txtFirstName.TabIndex = 1;
            // 
            // label3
            // 
            label3.ForeColor = Color.FromArgb(232, 238, 252);
            label3.Location = new Point(-13, 101);
            label3.Name = "label3";
            label3.Size = new Size(191, 31);
            label3.TabIndex = 16;
            label3.Text = "Middle Name (optional)";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtMiddleName
            // 
            txtMiddleName.BackColor = Color.FromArgb(34, 50, 83);
            txtMiddleName.BorderStyle = BorderStyle.FixedSingle;
            txtMiddleName.ForeColor = Color.FromArgb(232, 238, 252);
            txtMiddleName.Location = new Point(184, 104);
            txtMiddleName.Margin = new Padding(3, 4, 3, 4);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(257, 27);
            txtMiddleName.TabIndex = 2;
            // 
            // label4
            // 
            label4.ForeColor = Color.FromArgb(232, 238, 252);
            label4.Location = new Point(35, 145);
            label4.Name = "label4";
            label4.Size = new Size(143, 31);
            label4.TabIndex = 17;
            label4.Text = "Last Name";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLastName
            // 
            txtLastName.BackColor = Color.FromArgb(34, 50, 83);
            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.ForeColor = Color.FromArgb(232, 238, 252);
            txtLastName.Location = new Point(184, 141);
            txtLastName.Margin = new Padding(3, 4, 3, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(257, 27);
            txtLastName.TabIndex = 3;
            // 
            // label5
            // 
            label5.ForeColor = Color.FromArgb(232, 238, 252);
            label5.Location = new Point(35, 183);
            label5.Name = "label5";
            label5.Size = new Size(143, 31);
            label5.TabIndex = 18;
            label5.Text = "House No.";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtHouseNo
            // 
            txtHouseNo.BackColor = Color.FromArgb(34, 50, 83);
            txtHouseNo.BorderStyle = BorderStyle.FixedSingle;
            txtHouseNo.ForeColor = Color.FromArgb(232, 238, 252);
            txtHouseNo.Location = new Point(184, 179);
            txtHouseNo.Margin = new Padding(3, 4, 3, 4);
            txtHouseNo.Name = "txtHouseNo";
            txtHouseNo.Size = new Size(257, 27);
            txtHouseNo.TabIndex = 4;
            // 
            // label6
            // 
            label6.ForeColor = Color.FromArgb(232, 238, 252);
            label6.Location = new Point(35, 220);
            label6.Name = "label6";
            label6.Size = new Size(143, 31);
            label6.TabIndex = 19;
            label6.Text = "Street";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtStreet
            // 
            txtStreet.BackColor = Color.FromArgb(34, 50, 83);
            txtStreet.BorderStyle = BorderStyle.FixedSingle;
            txtStreet.ForeColor = Color.FromArgb(232, 238, 252);
            txtStreet.Location = new Point(184, 216);
            txtStreet.Margin = new Padding(3, 4, 3, 4);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(257, 27);
            txtStreet.TabIndex = 5;
            // 
            // label7
            // 
            label7.ForeColor = Color.FromArgb(232, 238, 252);
            label7.Location = new Point(35, 257);
            label7.Name = "label7";
            label7.Size = new Size(143, 31);
            label7.TabIndex = 20;
            label7.Text = "Municipality";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtMunicipality
            // 
            txtMunicipality.BackColor = Color.FromArgb(34, 50, 83);
            txtMunicipality.BorderStyle = BorderStyle.FixedSingle;
            txtMunicipality.ForeColor = Color.FromArgb(232, 238, 252);
            txtMunicipality.Location = new Point(184, 253);
            txtMunicipality.Margin = new Padding(3, 4, 3, 4);
            txtMunicipality.Name = "txtMunicipality";
            txtMunicipality.Size = new Size(257, 27);
            txtMunicipality.TabIndex = 6;
            // 
            // label8
            // 
            label8.ForeColor = Color.FromArgb(232, 238, 252);
            label8.Location = new Point(35, 295);
            label8.Name = "label8";
            label8.Size = new Size(143, 31);
            label8.TabIndex = 21;
            label8.Text = "City / Province";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtProvince
            // 
            txtProvince.BackColor = Color.FromArgb(34, 50, 83);
            txtProvince.BorderStyle = BorderStyle.FixedSingle;
            txtProvince.ForeColor = Color.FromArgb(232, 238, 252);
            txtProvince.Location = new Point(184, 291);
            txtProvince.Margin = new Padding(3, 4, 3, 4);
            txtProvince.Name = "txtProvince";
            txtProvince.Size = new Size(257, 27);
            txtProvince.TabIndex = 7;
            // 
            // label9
            // 
            label9.ForeColor = Color.FromArgb(232, 238, 252);
            label9.Location = new Point(35, 332);
            label9.Name = "label9";
            label9.Size = new Size(143, 31);
            label9.TabIndex = 22;
            label9.Text = "Zip Code";
            label9.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtZipCode
            // 
            txtZipCode.BackColor = Color.FromArgb(34, 50, 83);
            txtZipCode.BorderStyle = BorderStyle.FixedSingle;
            txtZipCode.ForeColor = Color.FromArgb(232, 238, 252);
            txtZipCode.Location = new Point(184, 328);
            txtZipCode.Margin = new Padding(3, 4, 3, 4);
            txtZipCode.MaxLength = 4;
            txtZipCode.Name = "txtZipCode";
            txtZipCode.Size = new Size(257, 27);
            txtZipCode.TabIndex = 8;
            // 
            // label10
            // 
            label10.ForeColor = Color.FromArgb(232, 238, 252);
            label10.Location = new Point(35, 369);
            label10.Name = "label10";
            label10.Size = new Size(143, 31);
            label10.TabIndex = 23;
            label10.Text = "Date of Birth";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(184, 365);
            dtpBirthDate.Margin = new Padding(3, 4, 3, 4);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(257, 27);
            dtpBirthDate.TabIndex = 9;
            dtpBirthDate.Value = new DateTime(2008, 1, 1, 0, 0, 0, 0);
            // 
            // label11
            // 
            label11.ForeColor = Color.FromArgb(232, 238, 252);
            label11.Location = new Point(35, 407);
            label11.Name = "label11";
            label11.Size = new Size(143, 31);
            label11.TabIndex = 24;
            label11.Text = "Gender";
            label11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboGender
            // 
            cboGender.BackColor = Color.FromArgb(34, 50, 83);
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.FlatStyle = FlatStyle.Flat;
            cboGender.ForeColor = Color.FromArgb(232, 238, 252);
            cboGender.FormattingEnabled = true;
            cboGender.Items.AddRange(new object[] { "Male", "Female" });
            cboGender.Location = new Point(184, 403);
            cboGender.Margin = new Padding(3, 4, 3, 4);
            cboGender.Name = "cboGender";
            cboGender.Size = new Size(257, 28);
            cboGender.TabIndex = 10;
            // 
            // label12
            // 
            label12.ForeColor = Color.FromArgb(232, 238, 252);
            label12.Location = new Point(35, 444);
            label12.Name = "label12";
            label12.Size = new Size(143, 31);
            label12.TabIndex = 25;
            label12.Text = "Mobile No. (optional)";
            label12.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtMobile
            // 
            txtMobile.BackColor = Color.FromArgb(34, 50, 83);
            txtMobile.BorderStyle = BorderStyle.FixedSingle;
            txtMobile.ForeColor = Color.FromArgb(232, 238, 252);
            txtMobile.Location = new Point(184, 440);
            txtMobile.Margin = new Padding(3, 4, 3, 4);
            txtMobile.MaxLength = 11;
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(257, 27);
            txtMobile.TabIndex = 11;
            // 
            // label13
            // 
            label13.ForeColor = Color.FromArgb(232, 238, 252);
            label13.Location = new Point(-5, 480);
            label13.Name = "label13";
            label13.Size = new Size(183, 31);
            label13.TabIndex = 26;
            label13.Text = "Landline No. (optional)";
            label13.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtLandline
            // 
            txtLandline.BackColor = Color.FromArgb(34, 50, 83);
            txtLandline.BorderStyle = BorderStyle.FixedSingle;
            txtLandline.ForeColor = Color.FromArgb(232, 238, 252);
            txtLandline.Location = new Point(184, 477);
            txtLandline.Margin = new Padding(3, 4, 3, 4);
            txtLandline.Name = "txtLandline";
            txtLandline.Size = new Size(257, 27);
            txtLandline.TabIndex = 12;
            // 
            // label14
            // 
            label14.ForeColor = Color.FromArgb(232, 238, 252);
            label14.Location = new Point(35, 519);
            label14.Name = "label14";
            label14.Size = new Size(143, 31);
            label14.TabIndex = 27;
            label14.Text = "Email";
            label14.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(34, 50, 83);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(232, 238, 252);
            txtEmail.Location = new Point(184, 515);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(257, 27);
            txtEmail.TabIndex = 13;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(26, 38, 64);
            groupBox2.Controls.Add(label15);
            groupBox2.Controls.Add(txtGuardianName);
            groupBox2.Controls.Add(label16);
            groupBox2.Controls.Add(txtGuardianAddress);
            groupBox2.Controls.Add(label17);
            groupBox2.Controls.Add(txtGuardianMobile);
            groupBox2.Controls.Add(label18);
            groupBox2.Controls.Add(txtGuardianLandline);
            groupBox2.ForeColor = Color.FromArgb(242, 184, 75);
            groupBox2.Location = new Point(486, 20);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(447, 200);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Guardian Details";
            // 
            // label15
            // 
            label15.ForeColor = Color.FromArgb(232, 238, 252);
            label15.Location = new Point(43, 33);
            label15.Name = "label15";
            label15.Size = new Size(120, 31);
            label15.TabIndex = 18;
            label15.Text = "Name";
            label15.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtGuardianName
            // 
            txtGuardianName.BackColor = Color.FromArgb(34, 50, 83);
            txtGuardianName.BorderStyle = BorderStyle.FixedSingle;
            txtGuardianName.ForeColor = Color.FromArgb(232, 238, 252);
            txtGuardianName.Location = new Point(177, 29);
            txtGuardianName.Margin = new Padding(3, 4, 3, 4);
            txtGuardianName.Name = "txtGuardianName";
            txtGuardianName.Size = new Size(245, 27);
            txtGuardianName.TabIndex = 14;
            // 
            // label16
            // 
            label16.ForeColor = Color.FromArgb(232, 238, 252);
            label16.Location = new Point(43, 71);
            label16.Name = "label16";
            label16.Size = new Size(120, 31);
            label16.TabIndex = 19;
            label16.Text = "Address";
            label16.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtGuardianAddress
            // 
            txtGuardianAddress.BackColor = Color.FromArgb(34, 50, 83);
            txtGuardianAddress.BorderStyle = BorderStyle.FixedSingle;
            txtGuardianAddress.ForeColor = Color.FromArgb(232, 238, 252);
            txtGuardianAddress.Location = new Point(177, 67);
            txtGuardianAddress.Margin = new Padding(3, 4, 3, 4);
            txtGuardianAddress.Name = "txtGuardianAddress";
            txtGuardianAddress.Size = new Size(245, 27);
            txtGuardianAddress.TabIndex = 15;
            // 
            // label17
            // 
            label17.ForeColor = Color.FromArgb(232, 238, 252);
            label17.Location = new Point(19, 104);
            label17.Name = "label17";
            label17.Size = new Size(144, 31);
            label17.TabIndex = 20;
            label17.Text = "Mobile No. (optional)";
            label17.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtGuardianMobile
            // 
            txtGuardianMobile.BackColor = Color.FromArgb(34, 50, 83);
            txtGuardianMobile.BorderStyle = BorderStyle.FixedSingle;
            txtGuardianMobile.ForeColor = Color.FromArgb(232, 238, 252);
            txtGuardianMobile.Location = new Point(177, 104);
            txtGuardianMobile.Margin = new Padding(3, 4, 3, 4);
            txtGuardianMobile.MaxLength = 11;
            txtGuardianMobile.Name = "txtGuardianMobile";
            txtGuardianMobile.Size = new Size(245, 27);
            txtGuardianMobile.TabIndex = 16;
            // 
            // label18
            // 
            label18.ForeColor = Color.FromArgb(232, 238, 252);
            label18.Location = new Point(6, 137);
            label18.Name = "label18";
            label18.Size = new Size(165, 31);
            label18.TabIndex = 21;
            label18.Text = "Landline No. (optional)";
            label18.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtGuardianLandline
            // 
            txtGuardianLandline.BackColor = Color.FromArgb(34, 50, 83);
            txtGuardianLandline.BorderStyle = BorderStyle.FixedSingle;
            txtGuardianLandline.ForeColor = Color.FromArgb(232, 238, 252);
            txtGuardianLandline.Location = new Point(177, 141);
            txtGuardianLandline.Margin = new Padding(3, 4, 3, 4);
            txtGuardianLandline.Name = "txtGuardianLandline";
            txtGuardianLandline.Size = new Size(245, 27);
            txtGuardianLandline.TabIndex = 17;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(242, 184, 75);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.FromArgb(16, 25, 43);
            btnSave.Location = new Point(738, 611);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 40);
            btnSave.TabIndex = 18;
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
            btnCancel.Location = new Point(841, 611);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(91, 40);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // StudentDetailsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 25, 43);
            CancelButton = btnCancel;
            ClientSize = new Size(946, 680);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            ForeColor = Color.FromArgb(232, 238, 252);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Student Details";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtStudentId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtHouseNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtMunicipality;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtProvince;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtZipCode;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtLandline;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtGuardianName;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtGuardianAddress;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtGuardianMobile;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtGuardianLandline;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}