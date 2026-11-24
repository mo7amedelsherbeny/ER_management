using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ER_management
{
    public partial class user_interface : Form
    {
        private readonly string connectionString =
            @"Server=MOHAMED\SQLEXPRESS01;Database=ER_Management;Trusted_Connection=True;TrustServerCertificate=True;";

        public user_interface()
        {
            InitializeComponent();
            hide_password.Visible = true;
            show_password.Visible = false;

            this.Load += user_interface_Load;
            bunifuCustomTextbox1.KeyDown += bunifuCustomTextbox1_KeyDown;
        }

        private void user_interface_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void FocusPasswordBox()
        {
            this.BeginInvoke(new Action(() =>
            {
                this.ActiveControl = bunifuCustomTextbox1;
                bunifuCustomTextbox1.Focus();
            }));
        }

        private void LoadUsers()
        {
            string lastUser = Properties.Settings.Default.LastUsername;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT UserId, Username FROM dbo.Users ORDER BY Username", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DisplayMember = "Username";
                    comboBox1.ValueMember = "UserId";
                    comboBox1.DataSource = dt;

                    if (!string.IsNullOrEmpty(lastUser))
                    {
                        int idx = comboBox1.FindStringExact(lastUser);
                        if (idx >= 0)
                        {
                            comboBox1.SelectedIndex = idx;
                            bunifuCustomTextbox1.Text = "";
                            bunifuCustomTextbox1.PasswordChar = '*';
                            hide_password.Visible = true;
                            show_password.Visible = false;
                            FocusPasswordBox();
                            return;
                        }
                    }

                    // لو مفيش مستخدم سابق محفوظ
                    comboBox1.SelectedIndex = -1;
                    comboBox1.Text = "اختر  الموظف";
                    bunifuCustomTextbox1.Text = "اكتب الرقم السري";
                    bunifuCustomTextbox1.PasswordChar = '\0';
                    hide_password.Visible = true;
                    show_password.Visible = false;
                    FocusPasswordBox();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل المستخدمين: " + ex.Message);
            }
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

            string password = bunifuCustomTextbox1.Text == "اكتب الرقم السري" ? "" : bunifuCustomTextbox1.Text;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT Role FROM dbo.Users WHERE UserId = @UserId AND PasswordHash = @Pass";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", Convert.ToInt32(comboBox1.SelectedValue));
                        cmd.Parameters.AddWithValue("@Pass", password);

                        object role = cmd.ExecuteScalar();
                        if (role != null)
                        {
                            Properties.Settings.Default.LastUsername = comboBox1.Text;
                            Properties.Settings.Default.Save();

                            MessageBox.Show("تم تسجيل الدخول بنجاح - الصلاحية: " + role.ToString());
                            if (role.ToString() == "doctor")
                            {
                                emergency_doctor emergency_Doctor = new emergency_doctor();
                                emergency_Doctor.FormClosed += (s, args) => Application.Exit();
                                emergency_Doctor.Show();
                                this.Hide();
                            }
                            /*if (role.ToString() == "admin")
                            {
                                admin_interface admin_Interface = new admin_interface();
                               admin_Interface.FormClosed += (s, args) => Application.Exit();
                                admin_Interface.Show();
                                this.Hide();
                            
                        }
                        else
                        {
                            MessageBox.Show("الرقم السري غير صحيح");
                        }*/
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حصل خطأ أثناء الدخول: " + ex.Message);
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