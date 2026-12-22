using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MaplePay
{
    public partial class frmPayroll : Form
    {
        public frmPayroll()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Read the numbers from the boxes (an empty box counts as 0)
            decimal hourlyRate = GetAmount(txtHourlyRate);
            decimal hoursWorked = GetAmount(txtHoursWorked);
            decimal overtimeHours = GetAmount(txtOvertimeHours);
            decimal vacationPay = GetAmount(txtVacationPay);
            decimal bonuses = GetAmount(txtBonuses);
            decimal taxableAllowances = GetAmount(txtTaxableAllowances);

            // Same steps as your Excel sheet
            decimal regularPay = hourlyRate * hoursWorked;
            decimal overtimePay = hourlyRate * 1.5m * overtimeHours;
            decimal grossPay = regularPay + overtimePay + vacationPay + bonuses + taxableAllowances;

            // Show the answer on the screen
            lblGrossPay.Text = grossPay.ToString("C2");
        }

        // Turns the text in a box into a number. If it is empty or not a number, gives 0.
        private decimal GetAmount(TextBox box)
        {
            decimal value;
            if (decimal.TryParse(box.Text, out value))
            {
                return value;
            }
            return 0m;
        }
    }
}