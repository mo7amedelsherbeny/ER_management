using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ER_management
{
    public partial class ReceptionForm : Form
    {
        public ReceptionForm()
        {
            InitializeComponent();
        }

        private void Examination_room_Click(object sender, EventArgs e)
        {

        }

        private void wating_list_Click(object sender, EventArgs e)
        {
            
        }

        private void wating_list_Click_1(object sender, EventArgs e)
        {
            if (bunifuGradientPanel4.Visible == false || tableLayoutPanel1.Visible == true)
            {
                bunifuGradientPanel4.Show();
                tableLayoutPanel1.Hide();
            }
            else
            {
                bunifuGradientPanel4.Hide();
            }
        }

        private void Examination_room_Click_1(object sender, EventArgs e)
        {
            if (tableLayoutPanel1.Visible == false || bunifuGradientPanel4.Visible == true)
            {
                tableLayoutPanel1.Show();
                bunifuGradientPanel4.Hide();
            }
            else
            {
                tableLayoutPanel1.Hide();
            }
        }
    }
}
