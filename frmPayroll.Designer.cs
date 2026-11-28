namespace MaplePay
{
    partial class frmPayroll
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPayrollTitle = new Label();
            lblPayrollSubtitle = new Label();
            pnlPayInputs = new Panel();
            txtUnionDues = new TextBox();
            lblUnionDues = new Label();
            txtRRSP = new TextBox();
            lblRRSP = new Label();
            txtTaxableAllowances = new TextBox();
            lblTaxableAllowances = new Label();
            txtBonuses = new TextBox();
            lblBonuses = new Label();
            txtVacationPay = new TextBox();
            lblVacationPay = new Label();
            txtOvertimeHours = new TextBox();
            lblOvertimeHours = new Label();
            txtHoursWorked = new TextBox();
            lblHoursWorked = new Label();
            txtHourlyRate = new TextBox();
            lblHourlyRate = new Label();
            cboPayFrequency = new ComboBox();
            lblPayFrequency = new Label();
            cboEmployee = new ComboBox();
            lblEmployee = new Label();
            lblPayDetailsTitle = new Label();
            pnlPayInputs.SuspendLayout();
            SuspendLayout();
            // 
            // lblPayrollTitle
            // 
            lblPayrollTitle.AutoSize = true;
            lblPayrollTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayrollTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblPayrollTitle.Location = new Point(30, 30);
            lblPayrollTitle.Name = "lblPayrollTitle";
            lblPayrollTitle.Size = new Size(281, 41);
            lblPayrollTitle.TabIndex = 0;
            lblPayrollTitle.Text = "Payroll Calculation";
            // 
            // lblPayrollSubtitle
            // 
            lblPayrollSubtitle.AutoSize = true;
            lblPayrollSubtitle.ForeColor = Color.FromArgb(112, 38, 51);
            lblPayrollSubtitle.Location = new Point(30, 70);
            lblPayrollSubtitle.Name = "lblPayrollSubtitle";
            lblPayrollSubtitle.Size = new Size(211, 20);
            lblPayrollSubtitle.TabIndex = 1;
            lblPayrollSubtitle.Text = "Calculate pay for an employee";
            // 
            // pnlPayInputs
            // 
            pnlPayInputs.BackColor = Color.White;
            pnlPayInputs.Controls.Add(txtUnionDues);
            pnlPayInputs.Controls.Add(lblUnionDues);
            pnlPayInputs.Controls.Add(txtRRSP);
            pnlPayInputs.Controls.Add(lblRRSP);
            pnlPayInputs.Controls.Add(txtTaxableAllowances);
            pnlPayInputs.Controls.Add(lblTaxableAllowances);
            pnlPayInputs.Controls.Add(txtBonuses);
            pnlPayInputs.Controls.Add(lblBonuses);
            pnlPayInputs.Controls.Add(txtVacationPay);
            pnlPayInputs.Controls.Add(lblVacationPay);
            pnlPayInputs.Controls.Add(txtOvertimeHours);
            pnlPayInputs.Controls.Add(lblOvertimeHours);
            pnlPayInputs.Controls.Add(txtHoursWorked);
            pnlPayInputs.Controls.Add(lblHoursWorked);
            pnlPayInputs.Controls.Add(txtHourlyRate);
            pnlPayInputs.Controls.Add(lblHourlyRate);
            pnlPayInputs.Controls.Add(cboPayFrequency);
            pnlPayInputs.Controls.Add(lblPayFrequency);
            pnlPayInputs.Controls.Add(cboEmployee);
            pnlPayInputs.Controls.Add(lblEmployee);
            pnlPayInputs.Controls.Add(lblPayDetailsTitle);
            pnlPayInputs.Location = new Point(30, 110);
            pnlPayInputs.Name = "pnlPayInputs";
            pnlPayInputs.Size = new Size(520, 540);
            pnlPayInputs.TabIndex = 2;
            // 
            // txtUnionDues
            // 
            txtUnionDues.Location = new Point(190, 470);
            txtUnionDues.Name = "txtUnionDues";
            txtUnionDues.Size = new Size(150, 27);
            txtUnionDues.TabIndex = 20;
            // 
            // lblUnionDues
            // 
            lblUnionDues.AutoSize = true;
            lblUnionDues.Location = new Point(190, 445);
            lblUnionDues.Name = "lblUnionDues";
            lblUnionDues.Size = new Size(107, 20);
            lblUnionDues.TabIndex = 19;
            lblUnionDues.Text = "Union Dues ($)";
            // 
            // txtRRSP
            // 
            txtRRSP.Location = new Point(20, 470);
            txtRRSP.Name = "txtRRSP";
            txtRRSP.Size = new Size(150, 27);
            txtRRSP.TabIndex = 18;
            // 
            // lblRRSP
            // 
            lblRRSP.AutoSize = true;
            lblRRSP.Location = new Point(20, 445);
            lblRRSP.Name = "lblRRSP";
            lblRRSP.Size = new Size(65, 20);
            lblRRSP.TabIndex = 17;
            lblRRSP.Text = "RRSP ($)";
            // 
            // txtTaxableAllowances
            // 
            txtTaxableAllowances.Location = new Point(190, 395);
            txtTaxableAllowances.Name = "txtTaxableAllowances";
            txtTaxableAllowances.Size = new Size(150, 27);
            txtTaxableAllowances.TabIndex = 16;
            // 
            // lblTaxableAllowances
            // 
            lblTaxableAllowances.AutoSize = true;
            lblTaxableAllowances.Location = new Point(190, 370);
            lblTaxableAllowances.Name = "lblTaxableAllowances";
            lblTaxableAllowances.Size = new Size(160, 20);
            lblTaxableAllowances.TabIndex = 15;
            lblTaxableAllowances.Text = "Taxable Allowances ($)";
            // 
            // txtBonuses
            // 
            txtBonuses.Location = new Point(20, 395);
            txtBonuses.Name = "txtBonuses";
            txtBonuses.Size = new Size(150, 27);
            txtBonuses.TabIndex = 14;
            // 
            // lblBonuses
            // 
            lblBonuses.AutoSize = true;
            lblBonuses.Location = new Point(20, 370);
            lblBonuses.Name = "lblBonuses";
            lblBonuses.Size = new Size(85, 20);
            lblBonuses.TabIndex = 13;
            lblBonuses.Text = "Bonuses ($)";
            // 
            // txtVacationPay
            // 
            txtVacationPay.Location = new Point(190, 320);
            txtVacationPay.Name = "txtVacationPay";
            txtVacationPay.Size = new Size(150, 27);
            txtVacationPay.TabIndex = 12;
            // 
            // lblVacationPay
            // 
            lblVacationPay.AutoSize = true;
            lblVacationPay.Location = new Point(190, 295);
            lblVacationPay.Name = "lblVacationPay";
            lblVacationPay.Size = new Size(114, 20);
            lblVacationPay.TabIndex = 11;
            lblVacationPay.Text = "Vacation Pay ($)";
            // 
            // txtOvertimeHours
            // 
            txtOvertimeHours.Location = new Point(20, 320);
            txtOvertimeHours.Name = "txtOvertimeHours";
            txtOvertimeHours.Size = new Size(150, 27);
            txtOvertimeHours.TabIndex = 10;
            // 
            // lblOvertimeHours
            // 
            lblOvertimeHours.AutoSize = true;
            lblOvertimeHours.Location = new Point(20, 295);
            lblOvertimeHours.Name = "lblOvertimeHours";
            lblOvertimeHours.Size = new Size(113, 20);
            lblOvertimeHours.TabIndex = 9;
            lblOvertimeHours.Text = "Overtime Hours";
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(190, 245);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(150, 27);
            txtHoursWorked.TabIndex = 8;
            // 
            // lblHoursWorked
            // 
            lblHoursWorked.AutoSize = true;
            lblHoursWorked.Location = new Point(190, 220);
            lblHoursWorked.Name = "lblHoursWorked";
            lblHoursWorked.Size = new Size(103, 20);
            lblHoursWorked.TabIndex = 7;
            lblHoursWorked.Text = "Hours Worked";
            // 
            // txtHourlyRate
            // 
            txtHourlyRate.Location = new Point(20, 245);
            txtHourlyRate.Name = "txtHourlyRate";
            txtHourlyRate.Size = new Size(150, 27);
            txtHourlyRate.TabIndex = 6;
            // 
            // lblHourlyRate
            // 
            lblHourlyRate.AutoSize = true;
            lblHourlyRate.Location = new Point(20, 220);
            lblHourlyRate.Name = "lblHourlyRate";
            lblHourlyRate.Size = new Size(109, 20);
            lblHourlyRate.TabIndex = 5;
            lblHourlyRate.Text = "Hourly Rate ($)";
            // 
            // cboPayFrequency
            // 
            cboPayFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayFrequency.FormattingEnabled = true;
            cboPayFrequency.Items.AddRange(new object[] { "Weekly", "Bi-Weekly", "Semi-Monthly", "Monthly" });
            cboPayFrequency.Location = new Point(20, 170);
            cboPayFrequency.Name = "cboPayFrequency";
            cboPayFrequency.Size = new Size(300, 28);
            cboPayFrequency.TabIndex = 4;
            // 
            // lblPayFrequency
            // 
            lblPayFrequency.AutoSize = true;
            lblPayFrequency.Location = new Point(20, 145);
            lblPayFrequency.Name = "lblPayFrequency";
            lblPayFrequency.Size = new Size(102, 20);
            lblPayFrequency.TabIndex = 3;
            lblPayFrequency.Text = "Pay Frequency";
            // 
            // cboEmployee
            // 
            cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployee.FormattingEnabled = true;
            cboEmployee.Location = new Point(20, 103);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(300, 28);
            cboEmployee.TabIndex = 2;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(20, 72);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(75, 20);
            lblEmployee.TabIndex = 1;
            lblEmployee.Text = "Employee";
            // 
            // lblPayDetailsTitle
            // 
            lblPayDetailsTitle.AutoSize = true;
            lblPayDetailsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayDetailsTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblPayDetailsTitle.Location = new Point(20, 20);
            lblPayDetailsTitle.Name = "lblPayDetailsTitle";
            lblPayDetailsTitle.Size = new Size(118, 28);
            lblPayDetailsTitle.TabIndex = 0;
            lblPayDetailsTitle.Text = "Pay Details";
            // 
            // frmPayroll
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GhostWhite;
            BackgroundImage = Properties.Resources.maple_falling_leaves;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1082, 653);
            Controls.Add(pnlPayInputs);
            Controls.Add(lblPayrollSubtitle);
            Controls.Add(lblPayrollTitle);
            DoubleBuffered = true;
            Name = "frmPayroll";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payroll Calculation";
            pnlPayInputs.ResumeLayout(false);
            pnlPayInputs.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPayrollTitle;
        private Label lblPayrollSubtitle;
        private Panel pnlPayInputs;
        private Label lblPayDetailsTitle;
        private Label lblPayFrequency;
        private ComboBox cboEmployee;
        private Label lblEmployee;
        private ComboBox cboPayFrequency;
        private TextBox txtHoursWorked;
        private Label lblHoursWorked;
        private TextBox txtHourlyRate;
        private Label lblHourlyRate;
        private TextBox txtVacationPay;
        private Label lblVacationPay;
        private TextBox txtOvertimeHours;
        private Label lblOvertimeHours;
        private TextBox txtBonuses;
        private Label lblBonuses;
        private TextBox txtUnionDues;
        private Label lblUnionDues;
        private TextBox txtRRSP;
        private Label lblRRSP;
        private TextBox txtTaxableAllowances;
        private Label lblTaxableAllowances;
    }
}