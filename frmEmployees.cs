
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MaplePay
{
    public partial class frmEmployees : Form
    {
        public frmEmployees()
        {
            InitializeComponent();

            // Configure Employee Records grid
            dgvEmployees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dgvEmployees.ScrollBars = ScrollBars.Both;
            dgvEmployees.AllowUserToResizeColumns = false;
            dgvEmployees.AllowUserToOrderColumns = false;

            // Ensure custom header styling is applied
            dgvEmployees.EnableHeadersVisualStyles = false;

            // Configure visible columns and widths
            dgvEmployees.Columns["colEmployeeID"]!.Visible = true;
            dgvEmployees.Columns["colEmployeeID"]!.Width = 110;

            dgvEmployees.Columns["colEmployeeName"]!.Visible = true;
            dgvEmployees.Columns["colEmployeeName"]!.Width = 160;

            dgvEmployees.Columns["colPosition"]!.Visible = true;
            dgvEmployees.Columns["colPosition"]!.Width = 110;

            dgvEmployees.Columns["colDepartment"]!.Visible = true;
            dgvEmployees.Columns["colDepartment"]!.Width = 110;

            dgvEmployees.Columns["colEmploymentType"]!.Visible = true;
            dgvEmployees.Columns["colEmploymentType"]!.Width = 150;

            dgvEmployees.Columns["colEmployeeStatus"]!.Visible = true;
            dgvEmployees.Columns["colEmployeeStatus"]!.Width = 110;

            // Hide additional columns
            dgvEmployees.Columns["colEmail"]!.Visible = false;
            dgvEmployees.Columns["colPhone"]!.Visible = false;
            dgvEmployees.Columns["colHourlyRate"]!.Visible = false;
            dgvEmployees.Columns["colHireDate"]!.Visible = false;

            // Center column headers and employee information
            dgvEmployees.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn column in dgvEmployees.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;

                column.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }

            // Round Employee Information panel
            MakeRoundedCorners(pnlEmployeeDetails, 20);

            // Round employee buttons
            MakeButtonRounded(btnSaveEmployee, 12);
            MakeButtonRounded(btnClear, 12);
            MakeButtonRounded(btnUpdateEmployee, 12);

            // Apply employee button styling
            StyleEmployeeButton(btnSaveEmployee, true);
            StyleEmployeeButton(btnClear, false);
            StyleEmployeeButton(btnUpdateEmployee, false);

            // Clear default combo box selections
            cboEmploymentType.SelectedIndex = -1;
            cboEmployeeStatus.SelectedIndex = -1;
        }

        private void MakeRoundedCorners(Control panel, int radius)
        {
            System.Drawing.Drawing2D.GraphicsPath path =
                new System.Drawing.Drawing2D.GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(0, 0, diameter, diameter, 180, 90);

            path.AddArc(
                panel.Width - diameter, 0,
                diameter, diameter, 270, 90);

            path.AddArc(
                panel.Width - diameter,
                panel.Height - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(
                0, panel.Height - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            panel.Region = new System.Drawing.Region(path);
        }

        private void StyleEmployeeButton(Button btn, bool isPrimary)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            if (isPrimary)
            {
                btn.BackColor = Color.FromArgb(181, 31, 50);
                btn.ForeColor = Color.White;

                btn.FlatAppearance.MouseOverBackColor =
                    Color.FromArgb(217, 74, 85);
            }
            else
            {
                btn.ForeColor = Color.FromArgb(112, 38, 51);
            }
        }

        private void MakeButtonRounded(Button btn, int radius)
        {
            System.Drawing.Drawing2D.GraphicsPath path =
                new System.Drawing.Drawing2D.GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(0, 0, diameter, diameter, 180, 90);

            path.AddArc(
                btn.Width - diameter, 0,
                diameter, diameter, 270, 90);

            path.AddArc(
                btn.Width - diameter,
                btn.Height - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(
                0, btn.Height - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            btn.Region = new System.Drawing.Region(path);
        }
    }
}
