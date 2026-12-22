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
            txtProvincialTax = new TextBox();
            txtFederalTax = new TextBox();
            lblProvincialTax = new Label();
            lblFederalTax = new Label();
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
            pnlResults = new Panel();
            lblNetPay = new Label();
            label8 = new Label();
            lblTotalDeductions = new Label();
            lblResultUnionDues = new Label();
            lblResultRRSP = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            lblIncomeTax = new Label();
            lblEI = new Label();
            lblCPP = new Label();
            lblGrossPay = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClear = new Button();
            btnCalculate = new Button();
            lblPaySummaryTitle = new Label();
            pnlPayInputs.SuspendLayout();
            pnlResults.SuspendLayout();
            SuspendLayout();
            // 
            // lblPayrollTitle
            // 
            lblPayrollTitle.AutoSize = true;
            lblPayrollTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayrollTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblPayrollTitle.Location = new Point(26, 22);
            lblPayrollTitle.Name = "lblPayrollTitle";
            lblPayrollTitle.Size = new Size(228, 32);
            lblPayrollTitle.TabIndex = 0;
            lblPayrollTitle.Text = "Payroll Calculation";
            // 
            // lblPayrollSubtitle
            // 
            lblPayrollSubtitle.AutoSize = true;
            lblPayrollSubtitle.ForeColor = Color.FromArgb(112, 38, 51);
            lblPayrollSubtitle.Location = new Point(26, 52);
            lblPayrollSubtitle.Name = "lblPayrollSubtitle";
            lblPayrollSubtitle.Size = new Size(167, 15);
            lblPayrollSubtitle.TabIndex = 1;
            lblPayrollSubtitle.Text = "Calculate pay for an employee";
            // 
            // pnlPayInputs
            // 
            pnlPayInputs.BackColor = Color.White;
            pnlPayInputs.Controls.Add(txtProvincialTax);
            pnlPayInputs.Controls.Add(txtFederalTax);
            pnlPayInputs.Controls.Add(lblProvincialTax);
            pnlPayInputs.Controls.Add(lblFederalTax);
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
            pnlPayInputs.Margin = new Padding(3, 2, 3, 2);
            pnlPayInputs.Name = "pnlPayInputs";
            pnlPayInputs.Size = new Size(520, 600);
            pnlPayInputs.TabIndex = 2;
            // 
            // txtProvincialTax
            // 
            txtProvincialTax.Location = new Point(166, 408);
            txtProvincialTax.Name = "txtProvincialTax";
            txtProvincialTax.Size = new Size(132, 23);
            txtProvincialTax.TabIndex = 24;
            // 
            // txtFederalTax
            // 
            txtFederalTax.Location = new Point(18, 408);
            txtFederalTax.Name = "txtFederalTax";
            txtFederalTax.Size = new Size(132, 23);
            txtFederalTax.TabIndex = 23;
            // 
            // lblProvincialTax
            // 
            lblProvincialTax.AutoSize = true;
            lblProvincialTax.Location = new Point(166, 390);
            lblProvincialTax.Name = "lblProvincialTax";
            lblProvincialTax.Size = new Size(96, 15);
            lblProvincialTax.TabIndex = 22;
            lblProvincialTax.Text = "Provincial Tax ($)";
            // 
            // lblFederalTax
            // 
            lblFederalTax.AutoSize = true;
            lblFederalTax.Location = new Point(18, 390);
            lblFederalTax.Name = "lblFederalTax";
            lblFederalTax.Size = new Size(82, 15);
            lblFederalTax.TabIndex = 21;
            lblFederalTax.Text = "Federal Tax ($)";
            // 
            // txtUnionDues
            // 
            txtUnionDues.Location = new Point(166, 352);
            txtUnionDues.Margin = new Padding(3, 2, 3, 2);
            txtUnionDues.Name = "txtUnionDues";
            txtUnionDues.Size = new Size(132, 23);
            txtUnionDues.TabIndex = 20;
            // 
            // lblUnionDues
            // 
            lblUnionDues.AutoSize = true;
            lblUnionDues.Location = new Point(166, 334);
            lblUnionDues.Name = "lblUnionDues";
            lblUnionDues.Size = new Size(85, 15);
            lblUnionDues.TabIndex = 19;
            lblUnionDues.Text = "Union Dues ($)";
            // 
            // txtRRSP
            // 
            txtRRSP.Location = new Point(18, 352);
            txtRRSP.Margin = new Padding(3, 2, 3, 2);
            txtRRSP.Name = "txtRRSP";
            txtRRSP.Size = new Size(132, 23);
            txtRRSP.TabIndex = 18;
            // 
            // lblRRSP
            // 
            lblRRSP.AutoSize = true;
            lblRRSP.Location = new Point(18, 334);
            lblRRSP.Name = "lblRRSP";
            lblRRSP.Size = new Size(51, 15);
            lblRRSP.TabIndex = 17;
            lblRRSP.Text = "RRSP ($)";
            // 
            // txtTaxableAllowances
            // 
            txtTaxableAllowances.Location = new Point(166, 296);
            txtTaxableAllowances.Margin = new Padding(3, 2, 3, 2);
            txtTaxableAllowances.Name = "txtTaxableAllowances";
            txtTaxableAllowances.Size = new Size(132, 23);
            txtTaxableAllowances.TabIndex = 16;
            // 
            // lblTaxableAllowances
            // 
            lblTaxableAllowances.AutoSize = true;
            lblTaxableAllowances.Location = new Point(166, 278);
            lblTaxableAllowances.Name = "lblTaxableAllowances";
            lblTaxableAllowances.Size = new Size(126, 15);
            lblTaxableAllowances.TabIndex = 15;
            lblTaxableAllowances.Text = "Taxable Allowances ($)";
            // 
            // txtBonuses
            // 
            txtBonuses.Location = new Point(18, 296);
            txtBonuses.Margin = new Padding(3, 2, 3, 2);
            txtBonuses.Name = "txtBonuses";
            txtBonuses.Size = new Size(132, 23);
            txtBonuses.TabIndex = 14;
            // 
            // lblBonuses
            // 
            lblBonuses.AutoSize = true;
            lblBonuses.Location = new Point(18, 278);
            lblBonuses.Name = "lblBonuses";
            lblBonuses.Size = new Size(68, 15);
            lblBonuses.TabIndex = 13;
            lblBonuses.Text = "Bonuses ($)";
            // 
            // txtVacationPay
            // 
            txtVacationPay.Location = new Point(166, 240);
            txtVacationPay.Margin = new Padding(3, 2, 3, 2);
            txtVacationPay.Name = "txtVacationPay";
            txtVacationPay.Size = new Size(132, 23);
            txtVacationPay.TabIndex = 12;
            // 
            // lblVacationPay
            // 
            lblVacationPay.AutoSize = true;
            lblVacationPay.Location = new Point(166, 221);
            lblVacationPay.Name = "lblVacationPay";
            lblVacationPay.Size = new Size(91, 15);
            lblVacationPay.TabIndex = 11;
            lblVacationPay.Text = "Vacation Pay ($)";
            // 
            // txtOvertimeHours
            // 
            txtOvertimeHours.Location = new Point(18, 240);
            txtOvertimeHours.Margin = new Padding(3, 2, 3, 2);
            txtOvertimeHours.Name = "txtOvertimeHours";
            txtOvertimeHours.Size = new Size(132, 23);
            txtOvertimeHours.TabIndex = 10;
            // 
            // lblOvertimeHours
            // 
            lblOvertimeHours.AutoSize = true;
            lblOvertimeHours.Location = new Point(18, 221);
            lblOvertimeHours.Name = "lblOvertimeHours";
            lblOvertimeHours.Size = new Size(91, 15);
            lblOvertimeHours.TabIndex = 9;
            lblOvertimeHours.Text = "Overtime Hours";
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(166, 184);
            txtHoursWorked.Margin = new Padding(3, 2, 3, 2);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(132, 23);
            txtHoursWorked.TabIndex = 8;
            // 
            // lblHoursWorked
            // 
            lblHoursWorked.AutoSize = true;
            lblHoursWorked.Location = new Point(166, 165);
            lblHoursWorked.Name = "lblHoursWorked";
            lblHoursWorked.Size = new Size(83, 15);
            lblHoursWorked.TabIndex = 7;
            lblHoursWorked.Text = "Hours Worked";
            // 
            // txtHourlyRate
            // 
            txtHourlyRate.Location = new Point(18, 184);
            txtHourlyRate.Margin = new Padding(3, 2, 3, 2);
            txtHourlyRate.Name = "txtHourlyRate";
            txtHourlyRate.Size = new Size(132, 23);
            txtHourlyRate.TabIndex = 6;
            // 
            // lblHourlyRate
            // 
            lblHourlyRate.AutoSize = true;
            lblHourlyRate.Location = new Point(18, 165);
            lblHourlyRate.Name = "lblHourlyRate";
            lblHourlyRate.Size = new Size(86, 15);
            lblHourlyRate.TabIndex = 5;
            lblHourlyRate.Text = "Hourly Rate ($)";
            // 
            // cboPayFrequency
            // 
            cboPayFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPayFrequency.FormattingEnabled = true;
            cboPayFrequency.Items.AddRange(new object[] { "Weekly", "Bi-Weekly", "Semi-Monthly", "Monthly" });
            cboPayFrequency.Location = new Point(18, 128);
            cboPayFrequency.Margin = new Padding(3, 2, 3, 2);
            cboPayFrequency.Name = "cboPayFrequency";
            cboPayFrequency.Size = new Size(263, 23);
            cboPayFrequency.TabIndex = 4;
            // 
            // lblPayFrequency
            // 
            lblPayFrequency.AutoSize = true;
            lblPayFrequency.Location = new Point(18, 109);
            lblPayFrequency.Name = "lblPayFrequency";
            lblPayFrequency.Size = new Size(84, 15);
            lblPayFrequency.TabIndex = 3;
            lblPayFrequency.Text = "Pay Frequency";
            // 
            // cboEmployee
            // 
            cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEmployee.FormattingEnabled = true;
            cboEmployee.Location = new Point(18, 77);
            cboEmployee.Margin = new Padding(3, 2, 3, 2);
            cboEmployee.Name = "cboEmployee";
            cboEmployee.Size = new Size(263, 23);
            cboEmployee.TabIndex = 2;
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(18, 54);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(59, 15);
            lblEmployee.TabIndex = 1;
            lblEmployee.Text = "Employee";
            // 
            // lblPayDetailsTitle
            // 
            lblPayDetailsTitle.AutoSize = true;
            lblPayDetailsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayDetailsTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblPayDetailsTitle.Location = new Point(18, 15);
            lblPayDetailsTitle.Name = "lblPayDetailsTitle";
            lblPayDetailsTitle.Size = new Size(95, 21);
            lblPayDetailsTitle.TabIndex = 0;
            lblPayDetailsTitle.Text = "Pay Details";
            // 
            // pnlResults
            // 
            pnlResults.BackColor = Color.White;
            pnlResults.Controls.Add(lblNetPay);
            pnlResults.Controls.Add(label8);
            pnlResults.Controls.Add(lblTotalDeductions);
            pnlResults.Controls.Add(lblResultUnionDues);
            pnlResults.Controls.Add(lblResultRRSP);
            pnlResults.Controls.Add(label7);
            pnlResults.Controls.Add(label6);
            pnlResults.Controls.Add(label5);
            pnlResults.Controls.Add(lblIncomeTax);
            pnlResults.Controls.Add(lblEI);
            pnlResults.Controls.Add(lblCPP);
            pnlResults.Controls.Add(lblGrossPay);
            pnlResults.Controls.Add(label4);
            pnlResults.Controls.Add(label3);
            pnlResults.Controls.Add(label2);
            pnlResults.Controls.Add(label1);
            pnlResults.Controls.Add(btnClear);
            pnlResults.Controls.Add(btnCalculate);
            pnlResults.Controls.Add(lblPaySummaryTitle);
            pnlResults.Location = new Point(580, 110);
            pnlResults.Name = "pnlResults";
            pnlResults.Size = new Size(480, 600);
            pnlResults.TabIndex = 3;
            // 
            // lblNetPay
            // 
            lblNetPay.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNetPay.ForeColor = Color.FromArgb(112, 38, 51);
            lblNetPay.Location = new Point(300, 380);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(160, 30);
            lblNetPay.TabIndex = 18;
            lblNetPay.Text = "$0.00";
            lblNetPay.TextAlign = ContentAlignment.TopRight;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(20, 380);
            label8.Name = "label8";
            label8.Size = new Size(70, 21);
            label8.TabIndex = 17;
            label8.Text = "Net Pay";
            // 
            // lblTotalDeductions
            // 
            lblTotalDeductions.Location = new Point(300, 310);
            lblTotalDeductions.Name = "lblTotalDeductions";
            lblTotalDeductions.Size = new Size(160, 25);
            lblTotalDeductions.TabIndex = 16;
            lblTotalDeductions.Text = "$0.00";
            lblTotalDeductions.TextAlign = ContentAlignment.TopRight;
            // 
            // lblResultUnionDues
            // 
            lblResultUnionDues.Location = new Point(300, 270);
            lblResultUnionDues.Name = "lblResultUnionDues";
            lblResultUnionDues.Size = new Size(160, 25);
            lblResultUnionDues.TabIndex = 15;
            lblResultUnionDues.Text = "$0.00";
            lblResultUnionDues.TextAlign = ContentAlignment.TopRight;
            // 
            // lblResultRRSP
            // 
            lblResultRRSP.Location = new Point(300, 230);
            lblResultRRSP.Name = "lblResultRRSP";
            lblResultRRSP.Size = new Size(160, 25);
            lblResultRRSP.TabIndex = 14;
            lblResultRRSP.Text = "$0.00";
            lblResultRRSP.TextAlign = ContentAlignment.TopRight;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 310);
            label7.Name = "label7";
            label7.Size = new Size(96, 15);
            label7.TabIndex = 13;
            label7.Text = "Total Deductions";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 270);
            label6.Name = "label6";
            label6.Size = new Size(68, 15);
            label6.TabIndex = 12;
            label6.Text = "Union Dues";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 230);
            label5.Name = "label5";
            label5.Size = new Size(34, 15);
            label5.TabIndex = 11;
            label5.Text = "RRSP";
            // 
            // lblIncomeTax
            // 
            lblIncomeTax.Location = new Point(300, 190);
            lblIncomeTax.Name = "lblIncomeTax";
            lblIncomeTax.Size = new Size(160, 25);
            lblIncomeTax.TabIndex = 10;
            lblIncomeTax.Text = "$0.00";
            lblIncomeTax.TextAlign = ContentAlignment.TopRight;
            // 
            // lblEI
            // 
            lblEI.Location = new Point(300, 150);
            lblEI.Name = "lblEI";
            lblEI.Size = new Size(160, 25);
            lblEI.TabIndex = 9;
            lblEI.Text = "$0.00";
            lblEI.TextAlign = ContentAlignment.TopRight;
            // 
            // lblCPP
            // 
            lblCPP.Location = new Point(300, 110);
            lblCPP.Name = "lblCPP";
            lblCPP.Size = new Size(160, 25);
            lblCPP.TabIndex = 8;
            lblCPP.Text = "$0.00";
            lblCPP.TextAlign = ContentAlignment.TopRight;
            // 
            // lblGrossPay
            // 
            lblGrossPay.Location = new Point(300, 70);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.Size = new Size(160, 25);
            lblGrossPay.TabIndex = 7;
            lblGrossPay.Text = "$0.00";
            lblGrossPay.TextAlign = ContentAlignment.TopRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 190);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 6;
            label4.Text = "Income Tax";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 150);
            label3.Name = "label3";
            label3.Size = new Size(16, 15);
            label3.TabIndex = 5;
            label3.Text = "EI";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 110);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 4;
            label2.Text = "CPP";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 70);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 3;
            label1.Text = "Gross Pay";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(108, 117, 125);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(240, 530);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 45);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(112, 38, 51);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(20, 530);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(200, 45);
            btnCalculate.TabIndex = 1;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblPaySummaryTitle
            // 
            lblPaySummaryTitle.AutoSize = true;
            lblPaySummaryTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaySummaryTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblPaySummaryTitle.Location = new Point(20, 20);
            lblPaySummaryTitle.Name = "lblPaySummaryTitle";
            lblPaySummaryTitle.Size = new Size(116, 21);
            lblPaySummaryTitle.TabIndex = 0;
            lblPaySummaryTitle.Text = "Pay Summary";
            // 
            // frmPayroll
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.GhostWhite;
            BackgroundImage = Properties.Resources.maple_falling_leaves;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1084, 741);
            Controls.Add(pnlResults);
            Controls.Add(pnlPayInputs);
            Controls.Add(lblPayrollSubtitle);
            Controls.Add(lblPayrollTitle);
            DoubleBuffered = true;
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmPayroll";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payroll Calculation";
            pnlPayInputs.ResumeLayout(false);
            pnlPayInputs.PerformLayout();
            pnlResults.ResumeLayout(false);
            pnlResults.PerformLayout();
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
        private Panel pnlResults;
        private Label lblPaySummaryTitle;
        private Button btnClear;
        private Button btnCalculate;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label lblIncomeTax;
        private Label lblEI;
        private Label lblCPP;
        private Label lblGrossPay;
        private Label label5;
        private Label lblTotalDeductions;
        private Label lblResultUnionDues;
        private Label lblResultRRSP;
        private Label label7;
        private Label label6;
        private Label lblNetPay;
        private Label label8;
        private TextBox txtProvincialTax;
        private TextBox txtFederalTax;
        private Label lblProvincialTax;
        private Label lblFederalTax;
    }
}