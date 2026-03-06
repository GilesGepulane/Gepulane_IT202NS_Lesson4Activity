using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gepulane_IT202NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BrowseButton_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {

                // check if required textboxes are empty
                if (string.IsNullOrWhiteSpace(textBox10.Text) ||
                    string.IsNullOrWhiteSpace(textBox12.Text) ||
                    string.IsNullOrWhiteSpace(textBox15.Text) ||
                    string.IsNullOrWhiteSpace(textBox14.Text) ||
                    string.IsNullOrWhiteSpace(textBox18.Text) ||
                    string.IsNullOrWhiteSpace(textBox17.Text))
                {
                    throw new Exception("Please fill in all required fields.");
                }

                double basic_income, honorarium_income, other_income, gross_income;
                double basic_rate_per_hour, basic_num_of_hours_cutoff;
                double honorarium_rate_per_hour, honorarium_num_of_hours_cutoff;
                double other_rate_per_hour, other_num_of_hours_cutoff;

                double.TryParse(textBox10.Text, out basic_rate_per_hour);
                double.TryParse(textBox12.Text, out basic_num_of_hours_cutoff);

                double.TryParse(textBox15.Text, out honorarium_rate_per_hour);
                double.TryParse(textBox14.Text, out honorarium_num_of_hours_cutoff);

                double.TryParse(textBox18.Text, out other_rate_per_hour);
                double.TryParse(textBox17.Text, out other_num_of_hours_cutoff);

                basic_income = basic_rate_per_hour * basic_num_of_hours_cutoff;
                honorarium_income = honorarium_rate_per_hour * honorarium_num_of_hours_cutoff;
                other_income = other_rate_per_hour * other_num_of_hours_cutoff;

                textBox13.Text = basic_income.ToString();
                textBox11.Text = honorarium_income.ToString();
                textBox16.Text = other_income.ToString();

                textBox21.Text = (basic_income + honorarium_income + other_income).ToString();

                // deductions
                double sss_loan, pag_ibig_loan, faculty_savings_deposit, faculty_savings_loan, salary_loan, other_loans;
                double sss_contribution, phil_health_contribution, pagibig_contribution, tax;
                double total_deduction;

                double.TryParse(b.Text, out sss_contribution);
                double.TryParse(bb.Text, out phil_health_contribution);
                double.TryParse(bbb.Text, out pagibig_contribution);
                double.TryParse(bbbb.Text, out tax);

                double.TryParse(c.Text, out sss_loan);
                double.TryParse(cc.Text, out pag_ibig_loan);
                double.TryParse(ccc.Text, out faculty_savings_deposit);
                double.TryParse(cccc.Text, out faculty_savings_loan);
                double.TryParse(ccccc.Text, out salary_loan);
                double.TryParse(cccccc.Text, out other_loans);

                total_deduction = sss_loan + pag_ibig_loan + faculty_savings_loan + salary_loan + other_loans +
                                  sss_contribution + phil_health_contribution + pagibig_contribution + tax;

                d.Text = total_deduction.ToString();

                double.TryParse(textBox21.Text, out gross_income);

                textBox20.Text = (gross_income - total_deduction).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message,
                                "Computation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BrowseButton_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Title = "Select an Image";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(openFileDialog.FileName);
            }
        }

        public void remove_value() 
        {
            for (int i = 10; i <= 21; i++)
            {
                Control[] found = this.Controls.Find("textBox" + i, true);
                if (found.Length > 0 && found[0] is TextBox)
                {
                    ((TextBox)found[0]).Clear();
                }
            }
            b.Clear();
            bb.Clear();
            bbb.Clear();
            bbbb.Clear();
            c.Clear();
            cc.Clear();
            ccc.Clear();
            cccc.Clear();
            ccccc.Clear();
            cccccc.Clear();
            d.Clear();
            pictureBox1.Image = null;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            remove_value();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            remove_value();
        }

        public void payslip()
        {
            string payslip = "PAYSLIP\n\n";

            payslip += "INCOME DETAILS\n";
            payslip += "Basic Income: " + textBox13.Text + "\n";
            payslip += "Honorarium Income: " + textBox11.Text + "\n";
            payslip += "Other Income: " + textBox16.Text + "\n";
            payslip += "Gross Income: " + textBox21.Text + "\n\n";

            payslip += "DEDUCTIONS\n";
            payslip += "SSS Contribution: " + b.Text + "\n";
            payslip += "PhilHealth Contribution: " + bb.Text + "\n";
            payslip += "Pag-IBIG Contribution: " + bbb.Text + "\n";
            payslip += "Tax: " + bbbb.Text + "\n";
            payslip += "SSS Loan: " + c.Text + "\n";
            payslip += "Pag-IBIG Loan: " + cc.Text + "\n";
            payslip += "Faculty Savings Deposit: " + ccc.Text + "\n";
            payslip += "Faculty Savings Loan: " + cccc.Text + "\n";
            payslip += "Salary Loan: " + ccccc.Text + "\n";
            payslip += "Other Loans: " + cccccc.Text + "\n\n";

            payslip += "Total Deduction: " + d.Text + "\n";
            payslip += "Net Income: " + textBox20.Text;

            MessageBox.Show(payslip, "Payslip Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            payslip();
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox10.Text, out _) && textBox10.Text != "")
            {
                MessageBox.Show("Please enter numbers only.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                textBox10.Clear();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            payslip();
        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox12.Text, out _) && textBox12.Text != "")
            {
                MessageBox.Show("Please enter numbers only.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                textBox12.Clear();
            }
        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox15.Text, out _) && textBox15.Text != "")
            {
                MessageBox.Show("Please enter numbers only.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                textBox15.Clear();
            }
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox14.Text, out _) && textBox14.Text != "")
            {
                MessageBox.Show("Please enter numbers only.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                textBox14.Clear();
            }
        }

        private void textBox18_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox18.Text, out _) && textBox18.Text != "")
            {
                MessageBox.Show("Please enter numbers only.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                textBox18.Clear();
            }
        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox17.Text, out _) && textBox17.Text != "")
            {
                MessageBox.Show("Please enter numbers only.",
                                "Invalid Input",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                textBox17.Clear();
            }
        }
    }
}
