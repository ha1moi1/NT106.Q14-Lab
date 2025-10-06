using Lab1.Forms._3._1_ReadNum_version_Pro;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnBT1_Click(object sender, EventArgs e)
        {
            Form existingForm = Application.OpenForms["SumTwoNumber"];
            if (existingForm == null)
            {
                SumTwoNumber bt1 = new SumTwoNumber();
                bt1.Show();
            }
            else
            {
                existingForm.Focus();
            }
        }
        private void btnBT2_Click(object sender, EventArgs e)
        {
            Form existingForm = Application.OpenForms["FindMaxAndMin"];
            if (existingForm == null)
            {
                FindMaxAndMin bt2 = new FindMaxAndMin();
                bt2.Show();
            }
            else
            {
                existingForm.Focus();
            }
        }

        private void btnBT3_Click(object sender, EventArgs e)
        {
            Form existingForm = Application.OpenForms["ReadNum"];
            if (existingForm == null)
            {
                ReadNum bt3 = new ReadNum();
                bt3.Show();
            }
            else
            {
                existingForm.Focus();
            }
        }

        private void btnBT3_1_Click(object sender, EventArgs e)
        {
            Form existingForm = Application.OpenForms["ReadNumPro"];
            if (existingForm == null)
            {
                ReadNumPro bt3_1 = new ReadNumPro();
                bt3_1.Show();
            }
            else
            {
                existingForm.Focus();
            }
        }

        private void btnBT4_Click(object sender, EventArgs e)
        {
            Form existingForm = Application.OpenForms["TicketManagement"];
            if (existingForm == null)
            {
                TicketManagement bt4 = new TicketManagement();
                bt4.Show();
            }
            else
            {
                existingForm.Focus();
            }
        }
    }
}
