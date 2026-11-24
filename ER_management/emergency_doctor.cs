using Bunifu.Framework.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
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
        private void admin_interface_Load(object sender, EventArgs e)
        {
        }

        private void Examination_room_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bunifuThinButton25_Click(object sender, EventArgs e)
        {
            MessageBox.Show("هل تريد فعلا تسجيل الاجراء ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {

        }

        private void Examination_room_Click_1(object sender, EventArgs e)
        {

            if (tableLayoutPanel1.Visible == false || panel8.Visible == true)
            {
                tableLayoutPanel1.Show();
                panel8.Hide();
            }
            else
            {
                tableLayoutPanel1.Hide();
            }
        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void emergency_doctor_Load(object sender, EventArgs e)
        {
            tableLayoutPanel1.Visible = false;
            panel8.Visible = false;
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void bunifuThinButton21_Click_1(object sender, EventArgs e)
        {
            user_interface login = new user_interface();
            emergency_doctor emergency_doctor = new emergency_doctor();
            login.Shown += (s, args) =>
            {
                if (login.Visible && emergency_doctor.Visible == true)
                {
                    this.Close();
                }
            };
            login.Show();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {

        }

        private void wating_list_Click(object sender, EventArgs e)
        {
            if (panel8.Visible == false || tableLayoutPanel1.Visible == true)
            {
                panel8.Show();
                tableLayoutPanel1.Hide();
            }
            else
            {
                panel8.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
