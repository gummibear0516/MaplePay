namespace MaplePay
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            picLogo = new PictureBox();
            btnSettings = new Button();
            btnReports = new Button();
            btnPayroll = new Button();
            btnDashboard = new Button();
            pnlMain = new Panel();
            lblFooter = new Label();
            dgvRecentActivity = new DataGridView();
            colPayrollDate = new DataGridViewTextBoxColumn();
            colEmployeeName = new DataGridViewTextBoxColumn();
            colGrossPay = new DataGridViewTextBoxColumn();
            colNetPay = new DataGridViewButtonColumn();
            colStatus = new DataGridViewButtonColumn();
            lblRecentActivity = new Label();
            pnlPayrollPeriod = new Panel();
            lblPayrollPeriodValue = new Label();
            lblPayrollPeriodTitle = new Label();
            pnlNetPayroll = new Panel();
            lblNetPayrollValue = new Label();
            lblNetPayrollTitle = new Label();
            pnlGrossPayroll = new Panel();
            lblGrossPayrollValue = new Label();
            lblGrossPayrollTitle = new Label();
            pnlTotalEmployees = new Panel();
            lblTotalEmployeesValue = new Label();
            lblTotalEmployeesTitle = new Label();
            lblWelcome = new Label();
            lblDashboardTitle = new Label();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).BeginInit();
            pnlPayrollPeriod.SuspendLayout();
            pnlNetPayroll.SuspendLayout();
            pnlGrossPayroll.SuspendLayout();
            pnlTotalEmployees.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(181, 31, 50);
            pnlSidebar.Controls.Add(picLogo);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnPayroll);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 2, 3, 2);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(232, 741);
            pnlSidebar.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picLogo.BackColor = Color.White;
            picLogo.Image = Properties.Resources.maplepay_logo_color;
            picLogo.Location = new Point(0, 0);
            picLogo.Margin = new Padding(3, 2, 3, 2);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(232, 64);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 9;
            picLogo.TabStop = false;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.FromArgb(248, 245, 242);
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSettings.ForeColor = Color.FromArgb(112, 38, 51);
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(18, 224);
            btnSettings.Margin = new Padding(3, 2, 3, 2);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(198, 34);
            btnSettings.TabIndex = 4;
            btnSettings.Text = "Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.FromArgb(248, 245, 242);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnReports.ForeColor = Color.FromArgb(112, 38, 51);
            btnReports.Image = (Image)resources.GetObject("btnReports.Image");
            btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnReports.Location = new Point(18, 183);
            btnReports.Margin = new Padding(3, 2, 3, 2);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(198, 34);
            btnReports.TabIndex = 3;
            btnReports.Text = "Payroll Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReports.UseVisualStyleBackColor = false;
            // 
            // btnPayroll
            // 
            btnPayroll.BackColor = Color.FromArgb(248, 245, 242);
            btnPayroll.FlatAppearance.BorderSize = 0;
            btnPayroll.FlatStyle = FlatStyle.Flat;
            btnPayroll.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnPayroll.ForeColor = Color.FromArgb(112, 38, 51);
            btnPayroll.Image = (Image)resources.GetObject("btnPayroll.Image");
            btnPayroll.ImageAlign = ContentAlignment.MiddleLeft;
            btnPayroll.Location = new Point(18, 142);
            btnPayroll.Margin = new Padding(3, 2, 3, 2);
            btnPayroll.Name = "btnPayroll";
            btnPayroll.Size = new Size(198, 34);
            btnPayroll.TabIndex = 2;
            btnPayroll.Text = "Employee Payroll";
            btnPayroll.TextAlign = ContentAlignment.MiddleLeft;
            btnPayroll.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPayroll.UseVisualStyleBackColor = false;
            btnPayroll.Click += btnPayroll_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(248, 245, 242);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.FromArgb(112, 38, 51);
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(18, 100);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(198, 34);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.GhostWhite;
            pnlMain.BackgroundImage = Properties.Resources.maple_falling_leaves;
            pnlMain.BackgroundImageLayout = ImageLayout.Zoom;
            pnlMain.Controls.Add(lblFooter);
            pnlMain.Controls.Add(dgvRecentActivity);
            pnlMain.Controls.Add(lblRecentActivity);
            pnlMain.Controls.Add(pnlPayrollPeriod);
            pnlMain.Controls.Add(pnlNetPayroll);
            pnlMain.Controls.Add(pnlGrossPayroll);
            pnlMain.Controls.Add(pnlTotalEmployees);
            pnlMain.Controls.Add(lblWelcome);
            pnlMain.Controls.Add(lblDashboardTitle);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(232, 0);
            pnlMain.Margin = new Padding(3, 2, 3, 2);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(852, 741);
            pnlMain.TabIndex = 1;
            // 
            // lblFooter
            // 
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.ForeColor = Color.FromArgb(52, 58, 64);
            lblFooter.Location = new Point(628, 717);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(196, 15);
            lblFooter.TabIndex = 8;
            lblFooter.Text = "MaplePay Payroll Calculator © 2026";
            // 
            // dgvRecentActivity
            // 
            dgvRecentActivity.AllowUserToAddRows = false;
            dgvRecentActivity.AllowUserToDeleteRows = false;
            dgvRecentActivity.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentActivity.BackgroundColor = SystemColors.ButtonHighlight;
            dgvRecentActivity.BorderStyle = BorderStyle.None;
            dgvRecentActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentActivity.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(181, 31, 50);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentActivity.Columns.AddRange(new DataGridViewColumn[] { colPayrollDate, colEmployeeName, colGrossPay, colNetPay, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(107, 62, 82);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 220, 231);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(107, 62, 82);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecentActivity.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentActivity.EnableHeadersVisualStyles = false;
            dgvRecentActivity.GridColor = Color.FromArgb(248, 220, 231);
            dgvRecentActivity.Location = new Point(26, 379);
            dgvRecentActivity.Margin = new Padding(3, 2, 3, 2);
            dgvRecentActivity.Name = "dgvRecentActivity";
            dgvRecentActivity.ReadOnly = true;
            dgvRecentActivity.RowHeadersVisible = false;
            dgvRecentActivity.RowHeadersWidth = 51;
            dgvRecentActivity.Size = new Size(798, 336);
            dgvRecentActivity.TabIndex = 7;
            // 
            // colPayrollDate
            // 
            colPayrollDate.HeaderText = "Payroll Date";
            colPayrollDate.MinimumWidth = 6;
            colPayrollDate.Name = "colPayrollDate";
            colPayrollDate.ReadOnly = true;
            // 
            // colEmployeeName
            // 
            colEmployeeName.HeaderText = "Employee Name";
            colEmployeeName.MinimumWidth = 6;
            colEmployeeName.Name = "colEmployeeName";
            colEmployeeName.ReadOnly = true;
            // 
            // colGrossPay
            // 
            colGrossPay.HeaderText = "Gross Pay";
            colGrossPay.MinimumWidth = 6;
            colGrossPay.Name = "colGrossPay";
            colGrossPay.ReadOnly = true;
            // 
            // colNetPay
            // 
            colNetPay.HeaderText = "Net Pay";
            colNetPay.MinimumWidth = 6;
            colNetPay.Name = "colNetPay";
            colNetPay.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // lblRecentActivity
            // 
            lblRecentActivity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRecentActivity.AutoSize = true;
            lblRecentActivity.BackColor = Color.Transparent;
            lblRecentActivity.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentActivity.ForeColor = Color.FromArgb(52, 58, 64);
            lblRecentActivity.Location = new Point(26, 352);
            lblRecentActivity.Name = "lblRecentActivity";
            lblRecentActivity.Size = new Size(210, 25);
            lblRecentActivity.TabIndex = 6;
            lblRecentActivity.Text = "Recent Payroll Activity";
            // 
            // pnlPayrollPeriod
            // 
            pnlPayrollPeriod.BackColor = Color.White;
            pnlPayrollPeriod.Controls.Add(lblPayrollPeriodValue);
            pnlPayrollPeriod.Controls.Add(lblPayrollPeriodTitle);
            pnlPayrollPeriod.Location = new Point(26, 211);
            pnlPayrollPeriod.Margin = new Padding(3, 2, 3, 2);
            pnlPayrollPeriod.Name = "pnlPayrollPeriod";
            pnlPayrollPeriod.Size = new Size(192, 90);
            pnlPayrollPeriod.TabIndex = 5;
            // 
            // lblPayrollPeriodValue
            // 
            lblPayrollPeriodValue.AutoSize = true;
            lblPayrollPeriodValue.BackColor = Color.Transparent;
            lblPayrollPeriodValue.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayrollPeriodValue.ForeColor = Color.FromArgb(181, 31, 50);
            lblPayrollPeriodValue.Location = new Point(13, 38);
            lblPayrollPeriodValue.Name = "lblPayrollPeriodValue";
            lblPayrollPeriodValue.Size = new Size(79, 50);
            lblPayrollPeriodValue.TabIndex = 2;
            lblPayrollPeriodValue.Text = "\r\nNot Set";
            // 
            // lblPayrollPeriodTitle
            // 
            lblPayrollPeriodTitle.AutoSize = true;
            lblPayrollPeriodTitle.BackColor = Color.Transparent;
            lblPayrollPeriodTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayrollPeriodTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblPayrollPeriodTitle.Location = new Point(13, 11);
            lblPayrollPeriodTitle.Name = "lblPayrollPeriodTitle";
            lblPayrollPeriodTitle.Size = new Size(160, 19);
            lblPayrollPeriodTitle.TabIndex = 0;
            lblPayrollPeriodTitle.Text = "Current Payroll Period";
            // 
            // pnlNetPayroll
            // 
            pnlNetPayroll.BackColor = Color.White;
            pnlNetPayroll.Controls.Add(lblNetPayrollValue);
            pnlNetPayroll.Controls.Add(lblNetPayrollTitle);
            pnlNetPayroll.Location = new Point(446, 98);
            pnlNetPayroll.Margin = new Padding(3, 2, 3, 2);
            pnlNetPayroll.Name = "pnlNetPayroll";
            pnlNetPayroll.Size = new Size(192, 90);
            pnlNetPayroll.TabIndex = 4;
            // 
            // lblNetPayrollValue
            // 
            lblNetPayrollValue.AutoSize = true;
            lblNetPayrollValue.BackColor = Color.Transparent;
            lblNetPayrollValue.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetPayrollValue.ForeColor = Color.FromArgb(181, 31, 50);
            lblNetPayrollValue.Location = new Point(13, 34);
            lblNetPayrollValue.Name = "lblNetPayrollValue";
            lblNetPayrollValue.Size = new Size(109, 47);
            lblNetPayrollValue.TabIndex = 1;
            lblNetPayrollValue.Text = "$0.00";
            // 
            // lblNetPayrollTitle
            // 
            lblNetPayrollTitle.AutoSize = true;
            lblNetPayrollTitle.BackColor = Color.Transparent;
            lblNetPayrollTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetPayrollTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblNetPayrollTitle.Location = new Point(13, 11);
            lblNetPayrollTitle.Name = "lblNetPayrollTitle";
            lblNetPayrollTitle.Size = new Size(122, 19);
            lblNetPayrollTitle.TabIndex = 0;
            lblNetPayrollTitle.Text = "Total Net Payroll";
            // 
            // pnlGrossPayroll
            // 
            pnlGrossPayroll.BackColor = Color.White;
            pnlGrossPayroll.Controls.Add(lblGrossPayrollValue);
            pnlGrossPayroll.Controls.Add(lblGrossPayrollTitle);
            pnlGrossPayroll.Location = new Point(236, 98);
            pnlGrossPayroll.Margin = new Padding(3, 2, 3, 2);
            pnlGrossPayroll.Name = "pnlGrossPayroll";
            pnlGrossPayroll.Size = new Size(192, 90);
            pnlGrossPayroll.TabIndex = 3;
            // 
            // lblGrossPayrollValue
            // 
            lblGrossPayrollValue.AutoSize = true;
            lblGrossPayrollValue.BackColor = Color.Transparent;
            lblGrossPayrollValue.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrossPayrollValue.ForeColor = Color.FromArgb(181, 31, 50);
            lblGrossPayrollValue.Location = new Point(13, 34);
            lblGrossPayrollValue.Name = "lblGrossPayrollValue";
            lblGrossPayrollValue.Size = new Size(109, 47);
            lblGrossPayrollValue.TabIndex = 1;
            lblGrossPayrollValue.Text = "$0.00";
            // 
            // lblGrossPayrollTitle
            // 
            lblGrossPayrollTitle.AutoSize = true;
            lblGrossPayrollTitle.BackColor = Color.Transparent;
            lblGrossPayrollTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGrossPayrollTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblGrossPayrollTitle.Location = new Point(13, 11);
            lblGrossPayrollTitle.Name = "lblGrossPayrollTitle";
            lblGrossPayrollTitle.Size = new Size(135, 19);
            lblGrossPayrollTitle.TabIndex = 0;
            lblGrossPayrollTitle.Text = "Total Gross Payroll";
            // 
            // pnlTotalEmployees
            // 
            pnlTotalEmployees.BackColor = Color.White;
            pnlTotalEmployees.Controls.Add(lblTotalEmployeesValue);
            pnlTotalEmployees.Controls.Add(lblTotalEmployeesTitle);
            pnlTotalEmployees.Location = new Point(26, 98);
            pnlTotalEmployees.Margin = new Padding(3, 2, 3, 2);
            pnlTotalEmployees.Name = "pnlTotalEmployees";
            pnlTotalEmployees.Size = new Size(192, 90);
            pnlTotalEmployees.TabIndex = 2;
            // 
            // lblTotalEmployeesValue
            // 
            lblTotalEmployeesValue.AutoSize = true;
            lblTotalEmployeesValue.BackColor = Color.Transparent;
            lblTotalEmployeesValue.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEmployeesValue.ForeColor = Color.FromArgb(181, 31, 50);
            lblTotalEmployeesValue.Location = new Point(13, 34);
            lblTotalEmployeesValue.Name = "lblTotalEmployeesValue";
            lblTotalEmployeesValue.Size = new Size(40, 47);
            lblTotalEmployeesValue.TabIndex = 1;
            lblTotalEmployeesValue.Text = "0";
            // 
            // lblTotalEmployeesTitle
            // 
            lblTotalEmployeesTitle.AutoSize = true;
            lblTotalEmployeesTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEmployeesTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblTotalEmployeesTitle.Location = new Point(13, 11);
            lblTotalEmployeesTitle.Name = "lblTotalEmployeesTitle";
            lblTotalEmployeesTitle.Size = new Size(118, 19);
            lblTotalEmployeesTitle.TabIndex = 0;
            lblTotalEmployeesTitle.Text = "Total Employees";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(112, 38, 51);
            lblWelcome.Location = new Point(26, 56);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(276, 20);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome to MaplePay Payroll Calculator";
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTitle.ForeColor = Color.FromArgb(52, 58, 64);
            lblDashboardTitle.Location = new Point(26, 19);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(138, 32);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "Dashboard";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1084, 741);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(790, 460);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MaplePay - Payroll Calculator";
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivity).EndInit();
            pnlPayrollPeriod.ResumeLayout(false);
            pnlPayrollPeriod.PerformLayout();
            pnlNetPayroll.ResumeLayout(false);
            pnlNetPayroll.PerformLayout();
            pnlGrossPayroll.ResumeLayout(false);
            pnlGrossPayroll.PerformLayout();
            pnlTotalEmployees.ResumeLayout(false);
            pnlTotalEmployees.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Button btnPayroll;
        private Button btnDashboard;
        private Button btnSettings;
        private Button btnReports;
        private Panel pnlMain;
        private Label lblDashboardTitle;
        private Panel pnlTotalEmployees;
        private Label lblTotalEmployeesValue;
        private Label lblTotalEmployeesTitle;
        private Label lblWelcome;
        private Panel pnlGrossPayroll;
        private Label lblGrossPayrollTitle;
        private Label lblGrossPayrollValue;
        private Panel pnlNetPayroll;
        private Panel pnlPayrollPeriod;
        private Label lblNetPayrollValue;
        private Label lblNetPayrollTitle;
        private Label lblPayrollPeriodTitle;
        private Label lblPayrollPeriodValue;
        private Label lblRecentActivity;
        private DataGridView dgvRecentActivity;
        private DataGridViewTextBoxColumn colPayrollDate;
        private DataGridViewTextBoxColumn colEmployeeName;
        private DataGridViewTextBoxColumn colGrossPay;
        private DataGridViewButtonColumn colNetPay;
        private DataGridViewButtonColumn colStatus;
        private Label lblFooter;
        private PictureBox picLogo;
    }
}
