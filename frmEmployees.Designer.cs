
namespace MaplePay
{
    partial class frmEmployees
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblEmployeesTitle = new Label();
            lblEmployeesSubtitle = new Label();
            pnlEmployeeDetails = new Panel();
            btnUpdateEmployee = new Button();
            btnClear = new Button();
            btnSaveEmployee = new Button();
            lblEmployeeStatus = new Label();
            cboEmployeeStatus = new ComboBox();
            dtpHireDate = new DateTimePicker();
            lblHireDate = new Label();
            txtSalary = new TextBox();
            lblSalary = new Label();
            lblEmployeeDetailsTitle = new Label();
            lblEmployeeID = new Label();
            txtEmployeeID = new TextBox();
            lblEmployeeName = new Label();
            txtEmployeeName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblPosition = new Label();
            txtPosition = new TextBox();
            lblDepartment = new Label();
            txtDepartment = new TextBox();
            lblEmploymentType = new Label();
            cboEmploymentType = new ComboBox();
            dgvEmployees = new DataGridView();
            lblEmployeeRecords = new Label();
            colEmployeeID = new DataGridViewTextBoxColumn();
            colEmployeeStatus = new DataGridViewTextBoxColumn();
            colHireDate = new DataGridViewTextBoxColumn();
            colHourlyRate = new DataGridViewTextBoxColumn();
            colEmploymentType = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colPosition = new DataGridViewTextBoxColumn();
            colEmployeeName = new DataGridViewTextBoxColumn();
            colDepartment = new DataGridViewTextBoxColumn();
            pnlEmployeeDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // lblEmployeesTitle
            // 
            lblEmployeesTitle.AutoSize = true;
            lblEmployeesTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblEmployeesTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblEmployeesTitle.Location = new Point(30, 30);
            lblEmployeesTitle.Name = "lblEmployeesTitle";
            lblEmployeesTitle.Size = new Size(350, 41);
            lblEmployeesTitle.TabIndex = 0;
            lblEmployeesTitle.Text = "Employee Management";
            // 
            // lblEmployeesSubtitle
            // 
            lblEmployeesSubtitle.AutoSize = true;
            lblEmployeesSubtitle.Font = new Font("Segoe UI", 9F);
            lblEmployeesSubtitle.ForeColor = Color.FromArgb(112, 38, 51);
            lblEmployeesSubtitle.Location = new Point(30, 70);
            lblEmployeesSubtitle.Name = "lblEmployeesSubtitle";
            lblEmployeesSubtitle.Size = new Size(219, 20);
            lblEmployeesSubtitle.TabIndex = 1;
            lblEmployeesSubtitle.Text = "Manage your employee records";
            // 
            // pnlEmployeeDetails
            // 
            pnlEmployeeDetails.BackColor = Color.White;
            pnlEmployeeDetails.Controls.Add(btnUpdateEmployee);
            pnlEmployeeDetails.Controls.Add(btnClear);
            pnlEmployeeDetails.Controls.Add(btnSaveEmployee);
            pnlEmployeeDetails.Controls.Add(lblEmployeeStatus);
            pnlEmployeeDetails.Controls.Add(cboEmployeeStatus);
            pnlEmployeeDetails.Controls.Add(dtpHireDate);
            pnlEmployeeDetails.Controls.Add(lblHireDate);
            pnlEmployeeDetails.Controls.Add(txtSalary);
            pnlEmployeeDetails.Controls.Add(lblSalary);
            pnlEmployeeDetails.Controls.Add(lblEmployeeDetailsTitle);
            pnlEmployeeDetails.Controls.Add(lblEmployeeID);
            pnlEmployeeDetails.Controls.Add(txtEmployeeID);
            pnlEmployeeDetails.Controls.Add(lblEmployeeName);
            pnlEmployeeDetails.Controls.Add(txtEmployeeName);
            pnlEmployeeDetails.Controls.Add(lblEmail);
            pnlEmployeeDetails.Controls.Add(txtEmail);
            pnlEmployeeDetails.Controls.Add(lblPhone);
            pnlEmployeeDetails.Controls.Add(txtPhone);
            pnlEmployeeDetails.Controls.Add(lblPosition);
            pnlEmployeeDetails.Controls.Add(txtPosition);
            pnlEmployeeDetails.Controls.Add(lblDepartment);
            pnlEmployeeDetails.Controls.Add(txtDepartment);
            pnlEmployeeDetails.Controls.Add(lblEmploymentType);
            pnlEmployeeDetails.Controls.Add(cboEmploymentType);
            pnlEmployeeDetails.Location = new Point(30, 110);
            pnlEmployeeDetails.Name = "pnlEmployeeDetails";
            pnlEmployeeDetails.Size = new Size(850, 340);
            pnlEmployeeDetails.TabIndex = 2;
            // 
            // btnUpdateEmployee
            // 
            btnUpdateEmployee.BackColor = Color.FromArgb(232, 220, 216);
            btnUpdateEmployee.Cursor = Cursors.Hand;
            btnUpdateEmployee.FlatStyle = FlatStyle.Flat;
            btnUpdateEmployee.ForeColor = Color.FromArgb(112, 38, 51);
            btnUpdateEmployee.Location = new Point(270, 295);
            btnUpdateEmployee.Name = "btnUpdateEmployee";
            btnUpdateEmployee.Size = new Size(140, 35);
            btnUpdateEmployee.TabIndex = 23;
            btnUpdateEmployee.Text = "Update Employee";
            btnUpdateEmployee.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(232, 220, 216);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.FromArgb(112, 38, 51);
            btnClear.Location = new Point(160, 295);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 35);
            btnClear.TabIndex = 22;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSaveEmployee
            // 
            btnSaveEmployee.BackColor = Color.FromArgb(181, 31, 50);
            btnSaveEmployee.Cursor = Cursors.Hand;
            btnSaveEmployee.FlatStyle = FlatStyle.Flat;
            btnSaveEmployee.ForeColor = Color.White;
            btnSaveEmployee.Location = new Point(20, 295);
            btnSaveEmployee.Name = "btnSaveEmployee";
            btnSaveEmployee.Size = new Size(130, 35);
            btnSaveEmployee.TabIndex = 21;
            btnSaveEmployee.Text = "Save Employee";
            btnSaveEmployee.UseVisualStyleBackColor = false;
            // 
            // lblEmployeeStatus
            // 
            lblEmployeeStatus.AutoSize = true;
            lblEmployeeStatus.Location = new Point(420, 180);
            lblEmployeeStatus.Name = "lblEmployeeStatus";
            lblEmployeeStatus.Size = new Size(119, 20);
            lblEmployeeStatus.TabIndex = 19;
            lblEmployeeStatus.Text = "Employee Status";
            // 
            // cboEmployeeStatus
            // 
            cboEmployeeStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployeeStatus.FormattingEnabled = true;
            cboEmployeeStatus.Items.AddRange(new object[] { "Active", "", "Inactive", "", "On Leave" });
            cboEmployeeStatus.Location = new Point(570, 175);
            cboEmployeeStatus.Name = "cboEmployeeStatus";
            cboEmployeeStatus.Size = new Size(250, 28);
            cboEmployeeStatus.TabIndex = 20;
            // 
            // dtpHireDate
            // 
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Location = new Point(570, 135);
            dtpHireDate.Name = "dtpHireDate";
            dtpHireDate.Size = new Size(250, 27);
            dtpHireDate.TabIndex = 18;
            // 
            // lblHireDate
            // 
            lblHireDate.AutoSize = true;
            lblHireDate.Location = new Point(420, 140);
            lblHireDate.Name = "lblHireDate";
            lblHireDate.Size = new Size(73, 20);
            lblHireDate.TabIndex = 17;
            lblHireDate.Text = "Hire Date";
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(570, 95);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(250, 27);
            txtSalary.TabIndex = 16;
            // 
            // lblSalary
            // 
            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(420, 100);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(87, 20);
            lblSalary.TabIndex = 15;
            lblSalary.Text = "Hourly Rate";
            // 
            // lblEmployeeDetailsTitle
            // 
            lblEmployeeDetailsTitle.AutoSize = true;
            lblEmployeeDetailsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblEmployeeDetailsTitle.ForeColor = Color.FromArgb(181, 31, 50);
            lblEmployeeDetailsTitle.Location = new Point(20, 15);
            lblEmployeeDetailsTitle.Name = "lblEmployeeDetailsTitle";
            lblEmployeeDetailsTitle.Size = new Size(223, 28);
            lblEmployeeDetailsTitle.TabIndex = 0;
            lblEmployeeDetailsTitle.Text = "Employee Information";
            // 
            // lblEmployeeID
            // 
            lblEmployeeID.AutoSize = true;
            lblEmployeeID.Location = new Point(20, 60);
            lblEmployeeID.Name = "lblEmployeeID";
            lblEmployeeID.Size = new Size(94, 20);
            lblEmployeeID.TabIndex = 1;
            lblEmployeeID.Text = "Employee ID";
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(150, 55);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.ReadOnly = true;
            txtEmployeeID.Size = new Size(250, 27);
            txtEmployeeID.TabIndex = 2;
            // 
            // lblEmployeeName
            // 
            lblEmployeeName.AutoSize = true;
            lblEmployeeName.Location = new Point(20, 100);
            lblEmployeeName.Name = "lblEmployeeName";
            lblEmployeeName.Size = new Size(119, 20);
            lblEmployeeName.TabIndex = 3;
            lblEmployeeName.Text = "Employee Name";
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Location = new Point(150, 95);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.Size = new Size(250, 27);
            txtEmployeeName.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 140);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(103, 20);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 135);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 27);
            txtEmail.TabIndex = 6;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 180);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(108, 20);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(150, 175);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(250, 27);
            txtPhone.TabIndex = 8;
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(20, 220);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(61, 20);
            lblPosition.TabIndex = 9;
            lblPosition.Text = "Position";
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(150, 215);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(250, 27);
            txtPosition.TabIndex = 10;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(20, 260);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(89, 20);
            lblDepartment.TabIndex = 11;
            lblDepartment.Text = "Department";
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(150, 255);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(250, 27);
            txtDepartment.TabIndex = 12;
            // 
            // lblEmploymentType
            // 
            lblEmploymentType.AutoSize = true;
            lblEmploymentType.Location = new Point(420, 60);
            lblEmploymentType.Name = "lblEmploymentType";
            lblEmploymentType.Size = new Size(128, 20);
            lblEmploymentType.TabIndex = 13;
            lblEmploymentType.Text = "Employment Type";
            // 
            // cboEmploymentType
            // 
            cboEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmploymentType.FormattingEnabled = true;
            cboEmploymentType.Items.AddRange(new object[] { "Full-Time", "Part-Time", "Contract", "Casual" });
            cboEmploymentType.Location = new Point(570, 55);
            cboEmploymentType.Name = "cboEmploymentType";
            cboEmploymentType.Size = new Size(250, 28);
            cboEmploymentType.TabIndex = 14;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.BackgroundColor = SystemColors.ControlDarkDark;
            dgvEmployees.BorderStyle = BorderStyle.None;
            dgvEmployees.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(181, 31, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvEmployees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvEmployees.ColumnHeadersHeight = 35;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEmployees.Columns.AddRange(new DataGridViewColumn[] { colEmployeeID, colEmployeeStatus, colHireDate, colHourlyRate, colEmploymentType, colPhone, colEmail, colPosition, colEmployeeName, colDepartment });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(243, 221, 224);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvEmployees.DefaultCellStyle = dataGridViewCellStyle2;
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.GridColor = Color.FromArgb(229, 229, 229);
            dgvEmployees.Location = new Point(30, 495);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.RowHeadersWidth = 51;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(850, 180);
            dgvEmployees.TabIndex = 3;
            // 
            // lblEmployeeRecords
            // 
            lblEmployeeRecords.AutoSize = true;
            lblEmployeeRecords.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeRecords.Location = new Point(30, 465);
            lblEmployeeRecords.Name = "lblEmployeeRecords";
            lblEmployeeRecords.Size = new Size(185, 28);
            lblEmployeeRecords.TabIndex = 4;
            lblEmployeeRecords.Text = "Employee Records";
            // 
            // colEmployeeID
            // 
            colEmployeeID.DataPropertyName = "EmployeeID";
            colEmployeeID.FillWeight = 0.09599871F;
            colEmployeeID.HeaderText = "Employee ID";
            colEmployeeID.MinimumWidth = 6;
            colEmployeeID.Name = "colEmployeeID";
            colEmployeeID.ReadOnly = true;
            colEmployeeID.Width = 6;
            // 
            // colEmployeeStatus
            // 
            colEmployeeStatus.DataPropertyName = "EmployeeStatus";
            colEmployeeStatus.FillWeight = 534.75946F;
            colEmployeeStatus.HeaderText = "Status";
            colEmployeeStatus.MinimumWidth = 6;
            colEmployeeStatus.Name = "colEmployeeStatus";
            colEmployeeStatus.ReadOnly = true;
            colEmployeeStatus.Width = 444;
            // 
            // colHireDate
            // 
            colHireDate.DataPropertyName = "Hire Date";
            colHireDate.FillWeight = 248.791748F;
            colHireDate.HeaderText = "Hire Date";
            colHireDate.MinimumWidth = 6;
            colHireDate.Name = "colHireDate";
            colHireDate.ReadOnly = true;
            colHireDate.Visible = false;
            colHireDate.Width = 206;
            // 
            // colHourlyRate
            // 
            colHourlyRate.DataPropertyName = "Hourly Rate";
            colHourlyRate.FillWeight = 115.748055F;
            colHourlyRate.HeaderText = "Hourly Rate";
            colHourlyRate.MinimumWidth = 6;
            colHourlyRate.Name = "colHourlyRate";
            colHourlyRate.ReadOnly = true;
            colHourlyRate.Visible = false;
            colHourlyRate.Width = 96;
            // 
            // colEmploymentType
            // 
            colEmploymentType.DataPropertyName = "Employment Type";
            colEmploymentType.FillWeight = 14.3858271F;
            colEmploymentType.HeaderText = "Employment Type";
            colEmploymentType.MinimumWidth = 6;
            colEmploymentType.Name = "colEmploymentType";
            colEmploymentType.ReadOnly = true;
            colEmploymentType.Width = 11;
            // 
            // colPhone
            // 
            colPhone.DataPropertyName = "Phone";
            colPhone.FillWeight = 50.7735138F;
            colPhone.HeaderText = "Phone";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            colPhone.Visible = false;
            colPhone.Width = 42;
            // 
            // colEmail
            // 
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 30.4098053F;
            colEmail.HeaderText = "Email";
            colEmail.MinimumWidth = 6;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            colEmail.Visible = false;
            colEmail.Width = 26;
            // 
            // colPosition
            // 
            colPosition.DataPropertyName = "Position";
            colPosition.FillWeight = 1.27671373F;
            colPosition.HeaderText = "Position";
            colPosition.MinimumWidth = 6;
            colPosition.Name = "colPosition";
            colPosition.ReadOnly = true;
            colPosition.Width = 6;
            // 
            // colEmployeeName
            // 
            colEmployeeName.DataPropertyName = "EmployeeName";
            colEmployeeName.FillWeight = 1.01474214F;
            colEmployeeName.HeaderText = "Employee Name";
            colEmployeeName.MinimumWidth = 6;
            colEmployeeName.Name = "colEmployeeName";
            colEmployeeName.ReadOnly = true;
            colEmployeeName.Width = 6;
            // 
            // colDepartment
            // 
            colDepartment.DataPropertyName = "Department";
            colDepartment.FillWeight = 2.74420047F;
            colDepartment.HeaderText = "Department";
            colDepartment.MinimumWidth = 6;
            colDepartment.Name = "colDepartment";
            colDepartment.ReadOnly = true;
            colDepartment.Width = 6;
            // 
            // frmEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GhostWhite;
            ClientSize = new Size(1100, 700);
            Controls.Add(lblEmployeeRecords);
            Controls.Add(dgvEmployees);
            Controls.Add(lblEmployeesTitle);
            Controls.Add(lblEmployeesSubtitle);
            Controls.Add(pnlEmployeeDetails);
            Name = "frmEmployees";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MaplePay - Employee Management";
            pnlEmployeeDetails.ResumeLayout(false);
            pnlEmployeeDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEmployeesTitle;
        private System.Windows.Forms.Label lblEmployeesSubtitle;
        private System.Windows.Forms.Panel pnlEmployeeDetails;
        private System.Windows.Forms.Label lblEmployeeDetailsTitle;

        private System.Windows.Forms.Label lblEmployeeID;
        private System.Windows.Forms.TextBox txtEmployeeID;

        private System.Windows.Forms.Label lblEmployeeName;
        private System.Windows.Forms.TextBox txtEmployeeName;

        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;

        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;

        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;

        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;

        private System.Windows.Forms.Label lblEmploymentType;
        private System.Windows.Forms.ComboBox cboEmploymentType;
        private DateTimePicker dtpHireDate;
        private Label lblHireDate;
        private TextBox txtSalary;
        private Label lblSalary;
        private Label lblEmployeeStatus;
        private ComboBox cboEmployeeStatus;
        private Button btnSaveEmployee;
        private Button btnClear;
        private Button btnUpdateEmployee;
        private DataGridView dgvEmployees;
        private Label lblEmployeeRecords;
        private DataGridViewTextBoxColumn colEmployeeID;
        private DataGridViewTextBoxColumn colEmployeeStatus;
        private DataGridViewTextBoxColumn colHireDate;
        private DataGridViewTextBoxColumn colHourlyRate;
        private DataGridViewTextBoxColumn colEmploymentType;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colEmployeeName;
        private DataGridViewTextBoxColumn colDepartment;
    }
}
