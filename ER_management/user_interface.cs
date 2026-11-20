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
    public partial class user_interface : Form
    {
        public user_interface()
        {
            InitializeComponent();
             hide_password.Visible = true; 
        }

        private void user_interface_Load(object sender, EventArgs e)
        {

        }

        private void hide_password_Click(object sender, EventArgs e)
        {
            hide_password.Visible = false;
            show_password.Visible = true;
        }

        private void show_password_Click(object sender, EventArgs e)
        {
            show_password.Visible = false;
            hide_password.Visible = true;
        }

    

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_Enter(object sender, EventArgs e)
        {
            if (comboBox1.Text == "اختر  الموظف")
            {
                comboBox1.Text = "";
            }
        }

        private void comboBox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                comboBox1.Text = "اختر  الموظف";
            }
        }

        private void bunifuCustomTextbox1_Enter(object sender, EventArgs e)
        {
            if (bunifuCustomTextbox1.Text == "اكتب الرقم السري")
            {
                bunifuCustomTextbox1.Text = "";
            }
        }

        private void bunifuCustomTextbox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(bunifuCustomTextbox1.Text))
            {
                bunifuCustomTextbox1.Text = "اكتب الرقم السري";
            }
        }

        private void button_Login_Click(object sender, EventArgs e)
        {
            MessageBox.Show("تم تسجيل الدخول بنجاح");
        }

        private void button_Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد تسجيل الخروج؟", "تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
