using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Morabe_IT202WMT_Assignment2_Midterm
{
    public partial class BillingForm : Form
    {
        public BillingForm()
        {
            InitializeComponent();
            BillingFormNum();
		}

		private void BillingFormNum()
		{
			Random rand = new Random();
			int formid = rand.Next(100, 999);
			lblFormNum.Text = "Form No.: 2026-3-" + formid.ToString();
		}
		private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
		}

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || comboBox1.Text == "")
            {
                MessageBox.Show("Please fill in all fields before saving.");
                return;
            }
            else
            {
                textBox1.Clear();
                textBox2.Clear();
                comboBox1.Text = "";
                textBox1.Focus();
                MessageBox.Show("New billing record added successfully!");
                BillingFormNum();
            }

            }
        }
}
