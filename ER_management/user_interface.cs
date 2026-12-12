using System;
using System.Windows.Forms;
namespace ER_management
{
    public partial class user_interface : Form
    {
        public enum UserRole
        {
            reception,
            doctor,
            pharmacy
        }
        public user_interface()
        {
            InitializeComponent();
            hide_password.Visible = true;
            show_password.Visible = false;
        }
        private void user_interface_Load(object sender, EventArgs e)
        {
            username_combobox.DataSource = Enum.GetValues(typeof(UserRole));
            string last = Properties.Settings.Default.LastUsername;

            if (!string.IsNullOrEmpty(last))
            {
                username_combobox.Text = last;
            }
            username_combobox.Focus();
        }
        private void username_combobox_Enter(object sender, EventArgs e)
        {
            if (username_combobox.Text == "اختر  الموظف")
            {
                username_combobox.Text = "";
            }
        }
        private void username_combobox_Leave(object sender, EventArgs e)
        {
            if (username_combobox.Text == "")
            {
                username_combobox.Text = "اختر  الموظف";
            }
        }
        private void bunifuCustomTextbox1_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "اكتب الرقم السري")
            {
                txtPassword.Focus();
                txtPassword.Text = "";
                txtPassword.PasswordChar = '*';
            }
            else if (!string.IsNullOrEmpty(txtPassword.Text) && !show_password.Visible)
            {
                txtPassword.PasswordChar = '*';
            }
        }
        private void bunifuCustomTextbox1_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "اكتب الرقم السري";
                txtPassword.PasswordChar = '\0';
            }
        }
        private void username_combobox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtPassword.Focus();
            }
        }
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                button_Login_Click(this, EventArgs.Empty);
            }
        }
        private void hide_password_Click(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';
            hide_password.Visible = false;
            show_password.Visible = true;
        }
        private void show_password_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != "اكتب الرقم السري")
            {
                txtPassword.PasswordChar = '*';
            }
            show_password.Visible = false;
            hide_password.Visible = true;
        }

        private void button_Login_Click(object sender, EventArgs e)
        {
            string user = username_combobox.Text.Trim();
            string pass = txtPassword.Text == "اكتب الرقم السري" ? "" : txtPassword.Text.Trim();
            string targetForm;
            bool isValid = user_verify.VerifyUser(user, pass, out targetForm);
            if (!isValid)
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Properties.Settings.Default.LastUsername = user;
            Properties.Settings.Default.Save();

            if (targetForm == "doctor") OpenScreen(new emergency_doctor());
            else if (targetForm == "reception") OpenScreen(new ReceptionForm());
            else if (targetForm == "pharmacy") OpenScreen(new pharmacy());
            else MessageBox.Show("اسم الشاشة غير معروف لهذا المستخدم", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void OpenScreen(Form screen)
        {
            screen.FormClosed += (s, args) =>
            {
                if (screen.DialogResult == DialogResult.Retry)
                {
                    ResetPassword();
                    this.Show();
                    username_combobox.Focus();
                }
                else if (args.CloseReason != CloseReason.ApplicationExitCall)
                {
                    Application.Exit();
                }
            };
            screen.Show();
            this.Hide();
        }

        private void ResetPassword()
        {
            txtPassword.PasswordChar = '\0';
            txtPassword.Text = "اكتب الرقم السري";
            show_password.Visible = false;
            hide_password.Visible = true;
        }

        private void button_Logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد تسجيل الخروج؟", "تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}