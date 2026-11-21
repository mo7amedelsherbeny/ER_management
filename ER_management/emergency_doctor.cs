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
    public partial class emergency_doctor : Form
    {
        public emergency_doctor()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }
        private void wating_list_Click1(object sender, EventArgs e)
        {
            // wating_list_panel.Dock = DockStyle.Fill;
            // wating_list_panel.Show();
            //examination_room_panal.Hide();
            // panelDepartments.Hide();
        }

        private void btnDepartments_Click1(object sender, EventArgs e)
        {
            // panelDepartments.Dock = DockStyle.Fill;
            // panelDepartments.Show();
          //  examination_room_panal.Hide();
            // wating_list_panel.Hide();
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bunifuGradientPanel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bunifuGradientPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void emergency_doctor_Load(object sender, EventArgs e)
        {
           // examination_room_panal.Visible = false;
            // wating_list_panel.Visible = false;
            // panelDepartments.Visible = false;
        }

        private void bunifuThinButton24_Click_1(object sender, EventArgs e)
        { 
            if (MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void Examination_room_Click(object sender, EventArgs e)
        {
           // examination_room_panal.Dock = DockStyle.Fill;
            //examination_room_panal.Show();
            // wating_list_panel.Hide();
            // panelDepartments.Hide();
        }

        private void bunifuGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}