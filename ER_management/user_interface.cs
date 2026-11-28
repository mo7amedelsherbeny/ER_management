using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO; 

namespace ER_management
{
    public partial class user_interface : Form
    {
          
        public user_interface()
        {
            InitializeComponent();
            hide_password.Visible = true;
            show_password.Visible = false;

            this.Load += user_interface_Load;
            bunifuCustomTextbox1.KeyDown += bunifuCustomTextbox1_KeyDown;
        }
        test t = new test();
        private void user_interface_Load(object sender, EventArgs e)
        {
            t.printtest();
        }


        private void LoadUsers()
        {
 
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
                bunifuCustomTextbox1.PasswordChar = '*';
            }
            else if (!string.IsNullOrEmpty(bunifuCustomTextbox1.Text) && !show_password.Visible)
            {
                bunifuCustomTextbox1.PasswordChar = '*';
            }
        }

        private void bunifuCustomTextbox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(bunifuCustomTextbox1.Text))
            {
                bunifuCustomTextbox1.Text = "اكتب الرقم السري";
                bunifuCustomTextbox1.PasswordChar = '\0';
            }
        }

        private void bunifuCustomTextbox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button_Login_Click(this, EventArgs.Empty);
            }
        }

        private void button_Login_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox1.Text == "اختر  الموظف")
            {
                MessageBox.Show("اختر الموظف أولاً");
                return;
            }

        }

        private void button_Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد تسجيل الخروج؟", "تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void hide_password_Click(object sender, EventArgs e)
        {
            bunifuCustomTextbox1.PasswordChar = '\0';
            hide_password.Visible = false;
            show_password.Visible = true;
        }

        private void show_password_Click(object sender, EventArgs e)
        {
            if (bunifuCustomTextbox1.Text != "اكتب الرقم السري")
            {
                bunifuCustomTextbox1.PasswordChar = '*';
            }
            show_password.Visible = false;
            hide_password.Visible = true;
        }

        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void bunifuCustomTextbox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}