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
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
			PatientFormNum();
		}

        private void PatientFormNum()
        {
			Random rand = new Random();
			int formid = rand.Next(100, 999);
			lblFormNum.Text = "Form No.: 2026-2-" + formid.ToString();
		}

        private void PatientForm_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Please fill in all fields before saving.");
                return;
            }
            else
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                textBox1.Focus();
                MessageBox.Show("New doctor added successfully!");
                PatientFormNum();
            }
		}

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
		}
    }
    }

