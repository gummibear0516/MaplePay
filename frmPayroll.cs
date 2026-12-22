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
        // Rates from your Excel sheet. Change them here when they change each year.
        private const decimal CppRate = 0.0595m;
        private const decimal CppYearlyExemption = 3500m;
        private const decimal EiRate = 0.0164m;

        public frmPayroll()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // We need the pay frequency to work out CPP
            int payPeriods = GetPayPeriods();
            if (payPeriods == 0)
            {
                MessageBox.Show("Please choose a pay frequency first.", "MaplePay");
                return;
            }

            // Read the numbers from the boxes (an empty box counts as 0)
            decimal hourlyRate = GetAmount(txtHourlyRate);
            decimal hoursWorked = GetAmount(txtHoursWorked);
            decimal overtimeHours = GetAmount(txtOvertimeHours);
            decimal vacationPay = GetAmount(txtVacationPay);
            decimal bonuses = GetAmount(txtBonuses);
            decimal taxableAllowances = GetAmount(txtTaxableAllowances);
            decimal rrsp = GetAmount(txtRRSP);
            decimal unionDues = GetAmount(txtUnionDues);
            decimal federalTax = GetAmount(txtFederalTax);
            decimal provincialTax = GetAmount(txtProvincialTax);

            // Gross pay (same steps as your Excel sheet)
            decimal regularPay = hourlyRate * hoursWorked;
            decimal overtimePay = hourlyRate * 1.5m * overtimeHours;
            decimal grossPay = regularPay + overtimePay + vacationPay + bonuses + taxableAllowances;

            // CPP: take off the exemption for one pay period, then apply the rate
            decimal exemptionPerPeriod = CppYearlyExemption / payPeriods;
            decimal cppEarnings = Math.Max(0m, grossPay - exemptionPerPeriod);
            decimal cpp = Math.Round(cppEarnings * CppRate, 2, MidpointRounding.AwayFromZero);

            // EI: insurable earnings (same as gross pay here) times the EI rate
            decimal ei = Math.Round(grossPay * EiRate, 2, MidpointRounding.AwayFromZero);

            // Income tax is typed in (like your Excel sheet): federal plus provincial
            decimal incomeTax = federalTax + provincialTax;

            // Total deductions and net pay
            decimal totalDeductions = cpp + ei + incomeTax + rrsp + unionDues;
            decimal netPay = grossPay - totalDeductions;

            // Show the answers on the screen
            lblGrossPay.Text = grossPay.ToString("C2");
            lblCPP.Text = cpp.ToString("C2");
            lblEI.Text = ei.ToString("C2");
            lblIncomeTax.Text = incomeTax.ToString("C2");
            lblResultRRSP.Text = rrsp.ToString("C2");
            lblResultUnionDues.Text = unionDues.ToString("C2");
            lblTotalDeductions.Text = totalDeductions.ToString("C2");
            lblNetPay.Text = netPay.ToString("C2");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Empty the boxes
            txtHourlyRate.Clear();
            txtHoursWorked.Clear();
            txtOvertimeHours.Clear();
            txtVacationPay.Clear();
            txtBonuses.Clear();
            txtTaxableAllowances.Clear();
            txtRRSP.Clear();
            txtUnionDues.Clear();
            txtFederalTax.Clear();
            txtProvincialTax.Clear();

            // Unselect the dropdowns
            cboEmployee.SelectedIndex = -1;
            cboPayFrequency.SelectedIndex = -1;

            // Put the Pay Summary back to zero
            lblGrossPay.Text = "$0.00";
            lblCPP.Text = "$0.00";
            lblEI.Text = "$0.00";
            lblIncomeTax.Text = "$0.00";
            lblResultRRSP.Text = "$0.00";
            lblResultUnionDues.Text = "$0.00";
            lblTotalDeductions.Text = "$0.00";
            lblNetPay.Text = "$0.00";

            // Put the cursor back in the first box
            txtHourlyRate.Focus();
        }

        // Turns the pay frequency choice into the number of pay periods in a year.
        // Gives 0 if nothing is chosen.
        private int GetPayPeriods()
        {
            switch (cboPayFrequency.Text)
            {
                case "Weekly": return 52;
                case "Bi-Weekly": return 26;
                case "Semi-Monthly": return 24;
                case "Monthly": return 12;
                default: return 0;
            }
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