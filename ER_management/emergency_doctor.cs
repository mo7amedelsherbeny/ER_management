using Bunifu.Framework.UI;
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
        }
        private void emergency_doctor_Load_1(object sender, EventArgs e)
        {
            bunifuGradientPanel2.Visible = false;
        }
        
        private void Examination_room_Click(object sender, EventArgs e)
        {
            if (bunifuGradientPanel2.Visible == false)
            {
                bunifuGradientPanel2.Show();
            }
            else
            {
                bunifuGradientPanel2.Hide();
            }
        }


        private void bunifuThinButton24_Click_1(object sender, EventArgs e)
        { 
            if (MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bunifuThinButton25_Click(object sender, EventArgs e)
        {
            MessageBox.Show("هل تريد فعلا تسجيل الاجراء ", "",MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            
        }
    }

}