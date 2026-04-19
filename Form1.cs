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
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void HospitalDashboard_Load(object sender, EventArgs e)
        {

        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.Cascade);
		}

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.TileVertical);
		}

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.TileHorizontal);
		}

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Patient();
		}

        private void Patient()
        {
			PatientForm p = new PatientForm();
			p.MdiParent = this;
			p.Show();
		}

        private void Doctor()
        {
			DoctorForm d = new DoctorForm();
			d.MdiParent = this;
			d.Show();
		}

        private void Billing()
        {
			BillingForm b = new BillingForm();
			b.MdiParent = this;
			b.Show();
		}

		private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Doctor();
		}

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Billing();
		}

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Doctor();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Patient();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Billing();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
			Random rand = new Random();

			MdiLayout[] layouts = {
		    MdiLayout.Cascade,
		    MdiLayout.TileHorizontal,
		    MdiLayout.TileVertical
	        };

			int index = rand.Next(layouts.Length);
			this.LayoutMdi(layouts[index]);
		}

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Doctor();
        }

        private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Patient();
        }

        private void closeAllWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
			}
		}
    }
}
