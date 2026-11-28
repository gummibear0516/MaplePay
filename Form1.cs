
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MaplePay
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

            // Apply special styling to sidebar buttons.
            StyleSidebarButton(btnDashboard);
            MakeButtonRounded(btnDashboard, 12);

            StyleSidebarButton(btnPayroll);
            MakeButtonRounded(btnPayroll, 12);

            StyleSidebarButton(btnReports);
            MakeButtonRounded(btnReports, 12);

            StyleSidebarButton(btnSettings);
            MakeButtonRounded(btnSettings, 12);

            // Apply rounded corners to dashboard cards.
            MakeRoundedCorners(pnlTotalEmployees, 20);
            MakeRoundedCorners(pnlGrossPayroll, 20);
            MakeRoundedCorners(pnlNetPayroll, 20);
            MakeRoundedCorners(pnlPayrollPeriod, 20);

            // Round the recent payroll activity grid.
            MakeRoundedCorners(dgvRecentActivity, 12);

            // Keep the corners correct if the grid is resized.
            dgvRecentActivity.SizeChanged += (s, e) => MakeRoundedCorners(dgvRecentActivity, 12);

            // Remove the square outline and keep the red header color.
            dgvRecentActivity.BorderStyle = BorderStyle.None;
            dgvRecentActivity.EnableHeadersVisualStyles = false;
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(176, 30, 47);
            dgvRecentActivity.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        // Applies special styling to sidebar buttons.
        private void StyleSidebarButton(Button btn)
        {
            // Remove the standard button border.
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            // Change the button appearance when the mouse hovers over it.
            btn.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(217, 148, 176);

            // Change the button appearance when clicked.
            btn.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(199, 107, 145);

            // Display the hand cursor when hovering over the button.
            btn.Cursor = Cursors.Hand;
        }

        // Applies rounded corners to a sidebar button.
        private void MakeButtonRounded(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(btn.Width - diameter, 0, diameter, diameter, 270, 90);

            path.AddArc(
                btn.Width - diameter,
                btn.Height - diameter,
                diameter,
                diameter,
                0, 90);

            path.AddArc(
                0,
                btn.Height - diameter,
                diameter,
                diameter,
                90, 90);

            path.CloseFigure();

            // Apply the rounded shape to the button.
            btn.Region = new Region(path);
        }

        // Applies rounded corners to dashboard cards.
        private void MakeRoundedCorners(Control panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(0, 0, diameter, diameter, 180, 90);

            path.AddArc(
                panel.Width - diameter,
                0,
                diameter,
                diameter,
                270, 90);

            path.AddArc(
                panel.Width - diameter,
                panel.Height - diameter,
                diameter,
                diameter,
                0, 90);

            path.AddArc(
                0,
                panel.Height - diameter,
                diameter,
                diameter,
                90, 90);

            path.CloseFigure();

            // Apply the rounded shape to the panel.
            panel.Region = new Region(path);
        }

        private void btnPayroll_Click(object sender, EventArgs e)
        {
            frmEmployees employeesForm = new frmEmployees();
            employeesForm.Show();
        }
    }
}
