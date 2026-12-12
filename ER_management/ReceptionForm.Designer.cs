using System.Windows.Forms;

namespace ER_management
{
    partial class ReceptionForm : Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceptionForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.bunifuThinButton22 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.label6 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label8 = new System.Windows.Forms.Label();
            this.bunifuImageButton3 = new Bunifu.Framework.UI.BunifuImageButton();
            this.label7 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.reception_table_panel = new System.Windows.Forms.TableLayoutPanel();
            this.bunifuGradientPanel3 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.lbl_Warning_field_empty5 = new System.Windows.Forms.Label();
            this.lbl_Warning_field_empty4 = new System.Windows.Forms.Label();
            this.lbl_Warning_field_empty3 = new System.Windows.Forms.Label();
            this.btn_Emergency_diversion = new Bunifu.Framework.UI.BunifuThinButton2();
            this.lbl_Warning_field_empty2 = new System.Windows.Forms.Label();
            this.lbl_Warning_field_empty1 = new System.Windows.Forms.Label();
            this.combo_patient_degree_of_seriousness = new System.Windows.Forms.ComboBox();
            this.combo_patient_bloodtype = new System.Windows.Forms.ComboBox();
            this.txt_patient_age = new System.Windows.Forms.TextBox();
            this.txt_patient_nationalnumber = new System.Windows.Forms.TextBox();
            this.txt_patient_name = new System.Windows.Forms.TextBox();
            this.btn_Add_to_waiting_queue1 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel2 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel3 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel4 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel5 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.label15 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.bunifuImageButton2 = new Bunifu.Framework.UI.BunifuImageButton();
            this.label3 = new System.Windows.Forms.Label();
            this.bunifuGradientPanel2 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.btn_Add_to_waiting_queue2 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.dataGridView_Search_oldpatient = new System.Windows.Forms.DataGridView();
            this.txt_Search_oldpatient = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.bunifuImageButton4 = new Bunifu.Framework.UI.BunifuImageButton();
            this.label5 = new System.Windows.Forms.Label();
            this.bunifuGradientPanel1 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.bunifuThinButton21 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.reception_management = new Bunifu.Framework.UI.BunifuThinButton2();
            this.bunifuThinButton24 = new Bunifu.Framework.UI.BunifuThinButton2();
            this.label1 = new System.Windows.Forms.Label();
            this.bunifuImageButton1 = new Bunifu.Framework.UI.BunifuImageButton();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton3)).BeginInit();
            this.reception_table_panel.SuspendLayout();
            this.bunifuGradientPanel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).BeginInit();
            this.bunifuGradientPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Search_oldpatient)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton4)).BeginInit();
            this.bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuThinButton22
            // 
            this.bunifuThinButton22.ActiveBorderThickness = 1;
            this.bunifuThinButton22.ActiveCornerRadius = 20;
            this.bunifuThinButton22.ActiveFillColor = System.Drawing.Color.White;
            this.bunifuThinButton22.ActiveForecolor = System.Drawing.Color.SeaGreen;
            this.bunifuThinButton22.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.bunifuThinButton22.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuThinButton22.BackColor = System.Drawing.SystemColors.Control;
            this.bunifuThinButton22.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuThinButton22.BackgroundImage")));
            this.bunifuThinButton22.ButtonText = "اضافة للانتظار";
            this.bunifuThinButton22.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuThinButton22.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuThinButton22.ForeColor = System.Drawing.Color.SeaGreen;
            this.bunifuThinButton22.IdleBorderThickness = 1;
            this.bunifuThinButton22.IdleCornerRadius = 20;
            this.bunifuThinButton22.IdleFillColor = System.Drawing.Color.SeaGreen;
            this.bunifuThinButton22.IdleForecolor = System.Drawing.Color.White;
            this.bunifuThinButton22.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.bunifuThinButton22.Location = new System.Drawing.Point(8, 293);
            this.bunifuThinButton22.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.bunifuThinButton22.Name = "bunifuThinButton22";
            this.bunifuThinButton22.Size = new System.Drawing.Size(285, 62);
            this.bunifuThinButton22.TabIndex = 8;
            this.bunifuThinButton22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(33, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 32);
            this.label6.TabIndex = 4;
            this.label6.Text = "...";
            // 
            // toolTip1
            // 
            this.toolTip1.AutomaticDelay = 100;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(35, 23);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 32);
            this.label8.TabIndex = 4;
            this.label8.Text = "...";
            // 
            // bunifuImageButton3
            // 
            this.bunifuImageButton3.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton3.Image = global::ER_management.Properties.Resources.siren;
            this.bunifuImageButton3.ImageActive = null;
            this.bunifuImageButton3.Location = new System.Drawing.Point(276, 10);
            this.bunifuImageButton3.Name = "bunifuImageButton3";
            this.bunifuImageButton3.Size = new System.Drawing.Size(31, 57);
            this.bunifuImageButton3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton3.TabIndex = 5;
            this.bunifuImageButton3.TabStop = false;
            this.bunifuImageButton3.Zoom = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cairo", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(80, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(189, 56);
            this.label7.TabIndex = 3;
            this.label7.Text = ": حالات حرجه ";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.Control;
            this.panel4.Location = new System.Drawing.Point(4, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(308, 71);
            this.panel4.TabIndex = 8;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.SystemColors.Control;
            this.panel5.Location = new System.Drawing.Point(320, 4);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(308, 71);
            this.panel5.TabIndex = 7;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Cairo", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(80, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(231, 56);
            this.label9.TabIndex = 3;
            this.label9.Text = ": الاسره المتاحه";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(38, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(271, 46);
            this.label10.TabIndex = 1;
            this.label10.Text = ":بحث عن مريض";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(120, 149);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(175, 25);
            this.label11.TabIndex = 13;
            this.label11.Text = "*استني حط اسم المريض ";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.comboBox1.Location = new System.Drawing.Point(4, 382);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(122, 33);
            this.comboBox1.TabIndex = 12;
            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-",
            "O+",
            "O-"});
            this.comboBox2.Location = new System.Drawing.Point(16, 327);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(136, 33);
            this.comboBox2.TabIndex = 11;
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Font = new System.Drawing.Font("Cairo SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(107, 312);
            this.textBox2.MaxLength = 3;
            this.textBox2.Name = "textBox2";
            this.textBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textBox2.Size = new System.Drawing.Size(131, 45);
            this.textBox2.TabIndex = 10;
            // 
            // textBox3
            // 
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox3.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Bold);
            this.textBox3.Location = new System.Drawing.Point(7, 242);
            this.textBox3.Name = "textBox3";
            this.textBox3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textBox3.Size = new System.Drawing.Size(292, 51);
            this.textBox3.TabIndex = 9;
            // 
            // textBox4
            // 
            this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox4.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox4.Location = new System.Drawing.Point(5, 96);
            this.textBox4.Name = "textBox4";
            this.textBox4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textBox4.Size = new System.Drawing.Size(297, 51);
            this.textBox4.TabIndex = 8;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.White;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(10, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(300, 46);
            this.label12.TabIndex = 0;
            this.label12.Text = ":تسجيل وتقييم حالة مريض";
            // 
            // reception_table_panel
            // 
            this.reception_table_panel.ColumnCount = 2;
            this.reception_table_panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.reception_table_panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.reception_table_panel.Controls.Add(this.bunifuGradientPanel3, 1, 1);
            this.reception_table_panel.Controls.Add(this.panel1, 0, 0);
            this.reception_table_panel.Controls.Add(this.bunifuGradientPanel2, 0, 1);
            this.reception_table_panel.Controls.Add(this.panel2, 1, 0);
            this.reception_table_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reception_table_panel.Location = new System.Drawing.Point(0, 0);
            this.reception_table_panel.Name = "reception_table_panel";
            this.reception_table_panel.RowCount = 2;
            this.reception_table_panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.53429F));
            this.reception_table_panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 85.46571F));
            this.reception_table_panel.Size = new System.Drawing.Size(1597, 780);
            this.reception_table_panel.TabIndex = 0;
            // 
            // bunifuGradientPanel3
            // 
            this.bunifuGradientPanel3.AccessibleDescription = "ارقام بس ";
            this.bunifuGradientPanel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel3.BackgroundImage")));
            this.bunifuGradientPanel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel3.Controls.Add(this.lbl_Warning_field_empty5);
            this.bunifuGradientPanel3.Controls.Add(this.lbl_Warning_field_empty4);
            this.bunifuGradientPanel3.Controls.Add(this.lbl_Warning_field_empty3);
            this.bunifuGradientPanel3.Controls.Add(this.btn_Emergency_diversion);
            this.bunifuGradientPanel3.Controls.Add(this.lbl_Warning_field_empty2);
            this.bunifuGradientPanel3.Controls.Add(this.lbl_Warning_field_empty1);
            this.bunifuGradientPanel3.Controls.Add(this.combo_patient_degree_of_seriousness);
            this.bunifuGradientPanel3.Controls.Add(this.combo_patient_bloodtype);
            this.bunifuGradientPanel3.Controls.Add(this.txt_patient_age);
            this.bunifuGradientPanel3.Controls.Add(this.txt_patient_nationalnumber);
            this.bunifuGradientPanel3.Controls.Add(this.txt_patient_name);
            this.bunifuGradientPanel3.Controls.Add(this.btn_Add_to_waiting_queue1);
            this.bunifuGradientPanel3.Controls.Add(this.bunifuCustomLabel1);
            this.bunifuGradientPanel3.Controls.Add(this.bunifuCustomLabel2);
            this.bunifuGradientPanel3.Controls.Add(this.bunifuCustomLabel3);
            this.bunifuGradientPanel3.Controls.Add(this.bunifuCustomLabel4);
            this.bunifuGradientPanel3.Controls.Add(this.bunifuCustomLabel5);
            this.bunifuGradientPanel3.Controls.Add(this.label15);
            this.bunifuGradientPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bunifuGradientPanel3.GradientBottomLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel3.GradientBottomRight = System.Drawing.Color.White;
            this.bunifuGradientPanel3.GradientTopLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel3.GradientTopRight = System.Drawing.Color.White;
            this.bunifuGradientPanel3.Location = new System.Drawing.Point(801, 115);
            this.bunifuGradientPanel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bunifuGradientPanel3.Name = "bunifuGradientPanel3";
            this.bunifuGradientPanel3.Quality = 10;
            this.bunifuGradientPanel3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.bunifuGradientPanel3.Size = new System.Drawing.Size(793, 663);
            this.bunifuGradientPanel3.TabIndex = 5;
            // 
            // lbl_Warning_field_empty5
            // 
            this.lbl_Warning_field_empty5.AutoSize = true;
            this.lbl_Warning_field_empty5.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Warning_field_empty5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Warning_field_empty5.ForeColor = System.Drawing.Color.Red;
            this.lbl_Warning_field_empty5.Location = new System.Drawing.Point(450, 429);
            this.lbl_Warning_field_empty5.Name = "lbl_Warning_field_empty5";
            this.lbl_Warning_field_empty5.Size = new System.Drawing.Size(186, 24);
            this.lbl_Warning_field_empty5.TabIndex = 18;
            this.lbl_Warning_field_empty5.Text = "*استني حط درجه الخطوره   ";
            this.lbl_Warning_field_empty5.Visible = false;
            // 
            // lbl_Warning_field_empty4
            // 
            this.lbl_Warning_field_empty4.AutoSize = true;
            this.lbl_Warning_field_empty4.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Warning_field_empty4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Warning_field_empty4.ForeColor = System.Drawing.Color.Red;
            this.lbl_Warning_field_empty4.Location = new System.Drawing.Point(65, 350);
            this.lbl_Warning_field_empty4.Name = "lbl_Warning_field_empty4";
            this.lbl_Warning_field_empty4.Size = new System.Drawing.Size(155, 24);
            this.lbl_Warning_field_empty4.TabIndex = 17;
            this.lbl_Warning_field_empty4.Text = "*استني حط فصيله الدم  ";
            this.lbl_Warning_field_empty4.Visible = false;
            // 
            // lbl_Warning_field_empty3
            // 
            this.lbl_Warning_field_empty3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Warning_field_empty3.AutoSize = true;
            this.lbl_Warning_field_empty3.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Warning_field_empty3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Warning_field_empty3.ForeColor = System.Drawing.Color.Red;
            this.lbl_Warning_field_empty3.Location = new System.Drawing.Point(576, 350);
            this.lbl_Warning_field_empty3.Name = "lbl_Warning_field_empty3";
            this.lbl_Warning_field_empty3.Size = new System.Drawing.Size(121, 24);
            this.lbl_Warning_field_empty3.TabIndex = 16;
            this.lbl_Warning_field_empty3.Text = "*استني حط السن  ";
            this.lbl_Warning_field_empty3.Visible = false;
            // 
            // btn_Emergency_diversion
            // 
            this.btn_Emergency_diversion.ActiveBorderThickness = 1;
            this.btn_Emergency_diversion.ActiveCornerRadius = 20;
            this.btn_Emergency_diversion.ActiveFillColor = System.Drawing.Color.Khaki;
            this.btn_Emergency_diversion.ActiveForecolor = System.Drawing.Color.Black;
            this.btn_Emergency_diversion.ActiveLineColor = System.Drawing.Color.Transparent;
            this.btn_Emergency_diversion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Emergency_diversion.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Emergency_diversion.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_Emergency_diversion.BackgroundImage")));
            this.btn_Emergency_diversion.ButtonText = "+تحويل الي طبيب الطوارئ (حاله طارئه )";
            this.btn_Emergency_diversion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Emergency_diversion.Font = new System.Drawing.Font("Cairo", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Emergency_diversion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            this.btn_Emergency_diversion.IdleBorderThickness = 1;
            this.btn_Emergency_diversion.IdleCornerRadius = 20;
            this.btn_Emergency_diversion.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            this.btn_Emergency_diversion.IdleForecolor = System.Drawing.Color.White;
            this.btn_Emergency_diversion.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(118)))), ((int)(((byte)(250)))));
            this.btn_Emergency_diversion.Location = new System.Drawing.Point(15, 588);
            this.btn_Emergency_diversion.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.btn_Emergency_diversion.Name = "btn_Emergency_diversion";
            this.btn_Emergency_diversion.Size = new System.Drawing.Size(766, 58);
            this.btn_Emergency_diversion.TabIndex = 15;
            this.btn_Emergency_diversion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_Emergency_diversion.Click += new System.EventHandler(this.bunifuThinButton26_Click);
            // 
            // lbl_Warning_field_empty2
            // 
            this.lbl_Warning_field_empty2.AutoSize = true;
            this.lbl_Warning_field_empty2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Warning_field_empty2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Warning_field_empty2.ForeColor = System.Drawing.Color.Red;
            this.lbl_Warning_field_empty2.Location = new System.Drawing.Point(629, 268);
            this.lbl_Warning_field_empty2.Name = "lbl_Warning_field_empty2";
            this.lbl_Warning_field_empty2.Size = new System.Drawing.Size(165, 24);
            this.lbl_Warning_field_empty2.TabIndex = 14;
            this.lbl_Warning_field_empty2.Text = "*استني حط الرقم القومي  ";
            this.lbl_Warning_field_empty2.Visible = false;
            // 
            // lbl_Warning_field_empty1
            // 
            this.lbl_Warning_field_empty1.AutoSize = true;
            this.lbl_Warning_field_empty1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Warning_field_empty1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Warning_field_empty1.ForeColor = System.Drawing.Color.Red;
            this.lbl_Warning_field_empty1.Location = new System.Drawing.Point(630, 150);
            this.lbl_Warning_field_empty1.Name = "lbl_Warning_field_empty1";
            this.lbl_Warning_field_empty1.Size = new System.Drawing.Size(163, 24);
            this.lbl_Warning_field_empty1.TabIndex = 13;
            this.lbl_Warning_field_empty1.Text = "*استني حط اسم المريض ";
            this.lbl_Warning_field_empty1.Visible = false;
            // 
            // combo_patient_degree_of_seriousness
            // 
            this.combo_patient_degree_of_seriousness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_patient_degree_of_seriousness.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_patient_degree_of_seriousness.FormattingEnabled = true;
            this.combo_patient_degree_of_seriousness.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.combo_patient_degree_of_seriousness.Location = new System.Drawing.Point(65, 393);
            this.combo_patient_degree_of_seriousness.Name = "combo_patient_degree_of_seriousness";
            this.combo_patient_degree_of_seriousness.Size = new System.Drawing.Size(567, 33);
            this.combo_patient_degree_of_seriousness.TabIndex = 12;
            this.combo_patient_degree_of_seriousness.SelectedIndexChanged += new System.EventHandler(this.combo_patient_degree_of_seriousness_SelectedIndexChanged);
            // 
            // combo_patient_bloodtype
            // 
            this.combo_patient_bloodtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_patient_bloodtype.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_patient_bloodtype.FormattingEnabled = true;
            this.combo_patient_bloodtype.Items.AddRange(new object[] {
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-",
            "O+",
            "O-"});
            this.combo_patient_bloodtype.Location = new System.Drawing.Point(65, 303);
            this.combo_patient_bloodtype.Name = "combo_patient_bloodtype";
            this.combo_patient_bloodtype.Size = new System.Drawing.Size(160, 45);
            this.combo_patient_bloodtype.TabIndex = 11;
            // 
            // txt_patient_age
            // 
            this.txt_patient_age.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_patient_age.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_patient_age.Font = new System.Drawing.Font("Cairo SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_patient_age.Location = new System.Drawing.Point(606, 303);
            this.txt_patient_age.MaxLength = 3;
            this.txt_patient_age.Name = "txt_patient_age";
            this.txt_patient_age.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_patient_age.Size = new System.Drawing.Size(100, 45);
            this.txt_patient_age.TabIndex = 10;
            // 
            // txt_patient_nationalnumber
            // 
            this.txt_patient_nationalnumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_patient_nationalnumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_patient_nationalnumber.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Bold);
            this.txt_patient_nationalnumber.Location = new System.Drawing.Point(15, 220);
            this.txt_patient_nationalnumber.Name = "txt_patient_nationalnumber";
            this.txt_patient_nationalnumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_patient_nationalnumber.Size = new System.Drawing.Size(766, 51);
            this.txt_patient_nationalnumber.TabIndex = 9;
            // 
            // txt_patient_name
            // 
            this.txt_patient_name.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_patient_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_patient_name.Font = new System.Drawing.Font("Cairo", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_patient_name.Location = new System.Drawing.Point(15, 102);
            this.txt_patient_name.Name = "txt_patient_name";
            this.txt_patient_name.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_patient_name.Size = new System.Drawing.Size(766, 51);
            this.txt_patient_name.TabIndex = 8;
            // 
            // btn_Add_to_waiting_queue1
            // 
            this.btn_Add_to_waiting_queue1.ActiveBorderThickness = 1;
            this.btn_Add_to_waiting_queue1.ActiveCornerRadius = 20;
            this.btn_Add_to_waiting_queue1.ActiveFillColor = System.Drawing.Color.Khaki;
            this.btn_Add_to_waiting_queue1.ActiveForecolor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue1.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Add_to_waiting_queue1.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Add_to_waiting_queue1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_Add_to_waiting_queue1.BackgroundImage")));
            this.btn_Add_to_waiting_queue1.ButtonText = "اضافة للانتظار";
            this.btn_Add_to_waiting_queue1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Add_to_waiting_queue1.Font = new System.Drawing.Font("Cairo", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add_to_waiting_queue1.ForeColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue1.IdleBorderThickness = 1;
            this.btn_Add_to_waiting_queue1.IdleCornerRadius = 20;
            this.btn_Add_to_waiting_queue1.IdleFillColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue1.IdleForecolor = System.Drawing.Color.White;
            this.btn_Add_to_waiting_queue1.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue1.Location = new System.Drawing.Point(15, 515);
            this.btn_Add_to_waiting_queue1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.btn_Add_to_waiting_queue1.Name = "btn_Add_to_waiting_queue1";
            this.btn_Add_to_waiting_queue1.Size = new System.Drawing.Size(766, 58);
            this.btn_Add_to_waiting_queue1.TabIndex = 7;
            this.btn_Add_to_waiting_queue1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.BackColor = System.Drawing.Color.White;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(635, 390);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(179, 37);
            this.bunifuCustomLabel1.TabIndex = 6;
            this.bunifuCustomLabel1.Text = "درجة الخطورة(5-1):";
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.BackColor = System.Drawing.Color.White;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(235, 305);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(120, 37);
            this.bunifuCustomLabel2.TabIndex = 5;
            this.bunifuCustomLabel2.Text = "فصيلة الدم:";
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.BackColor = System.Drawing.Color.White;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(714, 305);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(67, 37);
            this.bunifuCustomLabel3.TabIndex = 4;
            this.bunifuCustomLabel3.Text = "السن:";
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuCustomLabel4.AutoSize = true;
            this.bunifuCustomLabel4.BackColor = System.Drawing.Color.White;
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(640, 180);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(141, 37);
            this.bunifuCustomLabel4.TabIndex = 3;
            this.bunifuCustomLabel4.Text = "الرقم القومي:";
            // 
            // bunifuCustomLabel5
            // 
            this.bunifuCustomLabel5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuCustomLabel5.AutoSize = true;
            this.bunifuCustomLabel5.BackColor = System.Drawing.Color.White;
            this.bunifuCustomLabel5.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel5.Location = new System.Drawing.Point(650, 62);
            this.bunifuCustomLabel5.Name = "bunifuCustomLabel5";
            this.bunifuCustomLabel5.Size = new System.Drawing.Size(131, 37);
            this.bunifuCustomLabel5.TabIndex = 1;
            this.bunifuCustomLabel5.Text = "اسم المريض:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.White;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(515, 10);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(346, 41);
            this.label15.TabIndex = 0;
            this.label15.Text = ":تسجيل وتقييم حالة مريض";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.bunifuImageButton2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(790, 105);
            this.panel1.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(531, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 32);
            this.label2.TabIndex = 4;
            this.label2.Text = "...";
            // 
            // bunifuImageButton2
            // 
            this.bunifuImageButton2.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton2.Enabled = false;
            this.bunifuImageButton2.Image = global::ER_management.Properties.Resources.siren;
            this.bunifuImageButton2.ImageActive = null;
            this.bunifuImageButton2.Location = new System.Drawing.Point(736, 5);
            this.bunifuImageButton2.Name = "bunifuImageButton2";
            this.bunifuImageButton2.Size = new System.Drawing.Size(45, 50);
            this.bunifuImageButton2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton2.TabIndex = 5;
            this.bunifuImageButton2.TabStop = false;
            this.bunifuImageButton2.Zoom = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cairo", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(575, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(173, 50);
            this.label3.TabIndex = 3;
            this.label3.Text = ": حالات حرجه ";
            // 
            // bunifuGradientPanel2
            // 
            this.bunifuGradientPanel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel2.BackgroundImage")));
            this.bunifuGradientPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel2.Controls.Add(this.btn_Add_to_waiting_queue2);
            this.bunifuGradientPanel2.Controls.Add(this.dataGridView_Search_oldpatient);
            this.bunifuGradientPanel2.Controls.Add(this.txt_Search_oldpatient);
            this.bunifuGradientPanel2.Controls.Add(this.label13);
            this.bunifuGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bunifuGradientPanel2.GradientBottomLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel2.GradientBottomRight = System.Drawing.Color.White;
            this.bunifuGradientPanel2.GradientTopLeft = System.Drawing.Color.White;
            this.bunifuGradientPanel2.GradientTopRight = System.Drawing.Color.White;
            this.bunifuGradientPanel2.Location = new System.Drawing.Point(3, 115);
            this.bunifuGradientPanel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bunifuGradientPanel2.Name = "bunifuGradientPanel2";
            this.bunifuGradientPanel2.Quality = 10;
            this.bunifuGradientPanel2.Size = new System.Drawing.Size(792, 663);
            this.bunifuGradientPanel2.TabIndex = 6;
            // 
            // btn_Add_to_waiting_queue2
            // 
            this.btn_Add_to_waiting_queue2.ActiveBorderThickness = 1;
            this.btn_Add_to_waiting_queue2.ActiveCornerRadius = 20;
            this.btn_Add_to_waiting_queue2.ActiveFillColor = System.Drawing.Color.Khaki;
            this.btn_Add_to_waiting_queue2.ActiveForecolor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue2.ActiveLineColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Add_to_waiting_queue2.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Add_to_waiting_queue2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_Add_to_waiting_queue2.BackgroundImage")));
            this.btn_Add_to_waiting_queue2.ButtonText = "اضافة للانتظار";
            this.btn_Add_to_waiting_queue2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Add_to_waiting_queue2.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add_to_waiting_queue2.ForeColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue2.IdleBorderThickness = 1;
            this.btn_Add_to_waiting_queue2.IdleCornerRadius = 20;
            this.btn_Add_to_waiting_queue2.IdleFillColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue2.IdleForecolor = System.Drawing.Color.White;
            this.btn_Add_to_waiting_queue2.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btn_Add_to_waiting_queue2.Location = new System.Drawing.Point(15, 586);
            this.btn_Add_to_waiting_queue2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.btn_Add_to_waiting_queue2.Name = "btn_Add_to_waiting_queue2";
            this.btn_Add_to_waiting_queue2.Size = new System.Drawing.Size(762, 60);
            this.btn_Add_to_waiting_queue2.TabIndex = 8;
            this.btn_Add_to_waiting_queue2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dataGridView_Search_oldpatient
            // 
            this.dataGridView_Search_oldpatient.AllowUserToAddRows = false;
            this.dataGridView_Search_oldpatient.AllowUserToDeleteRows = false;
            this.dataGridView_Search_oldpatient.AllowUserToResizeRows = false;
            this.dataGridView_Search_oldpatient.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView_Search_oldpatient.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_Search_oldpatient.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView_Search_oldpatient.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(79)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Cairo", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_Search_oldpatient.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_Search_oldpatient.ColumnHeadersHeight = 44;
            this.dataGridView_Search_oldpatient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView_Search_oldpatient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Cairo", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(235)))), ((int)(((byte)(235)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView_Search_oldpatient.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView_Search_oldpatient.EnableHeadersVisualStyles = false;
            this.dataGridView_Search_oldpatient.Location = new System.Drawing.Point(15, 130);
            this.dataGridView_Search_oldpatient.Name = "dataGridView_Search_oldpatient";
            this.dataGridView_Search_oldpatient.ReadOnly = true;
            this.dataGridView_Search_oldpatient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dataGridView_Search_oldpatient.RowHeadersVisible = false;
            this.dataGridView_Search_oldpatient.RowHeadersWidth = 51;
            this.dataGridView_Search_oldpatient.RowTemplate.Height = 36;
            this.dataGridView_Search_oldpatient.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Search_oldpatient.Size = new System.Drawing.Size(762, 436);
            this.dataGridView_Search_oldpatient.TabIndex = 3;
        
            // 
            // txt_Search_oldpatient
            // 
            this.txt_Search_oldpatient.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Search_oldpatient.Font = new System.Drawing.Font("Cairo", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Search_oldpatient.Location = new System.Drawing.Point(15, 62);
            this.txt_Search_oldpatient.Name = "txt_Search_oldpatient";
            this.txt_Search_oldpatient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txt_Search_oldpatient.Size = new System.Drawing.Size(762, 51);
            this.txt_Search_oldpatient.TabIndex = 2;
            this.txt_Search_oldpatient.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.White;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(573, 10);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(220, 41);
            this.label13.TabIndex = 1;
            this.label13.Text = ":بحث عن مريض";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.bunifuImageButton4);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(802, 4);
            this.panel2.Margin = new System.Windows.Forms.Padding(4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(791, 105);
            this.panel2.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(469, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 32);
            this.label4.TabIndex = 4;
            this.label4.Text = "...";
            // 
            // bunifuImageButton4
            // 
            this.bunifuImageButton4.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton4.Enabled = false;
            this.bunifuImageButton4.Image = global::ER_management.Properties.Resources.surgery_room;
            this.bunifuImageButton4.ImageActive = null;
            this.bunifuImageButton4.Location = new System.Drawing.Point(714, 5);
            this.bunifuImageButton4.Name = "bunifuImageButton4";
            this.bunifuImageButton4.Size = new System.Drawing.Size(73, 66);
            this.bunifuImageButton4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton4.TabIndex = 5;
            this.bunifuImageButton4.TabStop = false;
            this.bunifuImageButton4.Zoom = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cairo", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(513, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(208, 50);
            this.label5.TabIndex = 3;
            this.label5.Text = ": الاسره المتاحه";
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.Controls.Add(this.bunifuThinButton21);
            this.bunifuGradientPanel1.Controls.Add(this.reception_management);
            this.bunifuGradientPanel1.Controls.Add(this.bunifuThinButton24);
            this.bunifuGradientPanel1.Controls.Add(this.label1);
            this.bunifuGradientPanel1.Controls.Add(this.bunifuImageButton1);
            this.bunifuGradientPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(79)))));
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(79)))));
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(79)))));
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(79)))));
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(1597, 0);
            this.bunifuGradientPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(240, 780);
            this.bunifuGradientPanel1.TabIndex = 3;
            // 
            // bunifuThinButton21
            // 
            this.bunifuThinButton21.ActiveBorderThickness = 1;
            this.bunifuThinButton21.ActiveCornerRadius = 20;
            this.bunifuThinButton21.ActiveFillColor = System.Drawing.Color.Khaki;
            this.bunifuThinButton21.ActiveForecolor = System.Drawing.Color.Black;
            this.bunifuThinButton21.ActiveLineColor = System.Drawing.Color.Transparent;
            this.bunifuThinButton21.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.bunifuThinButton21.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuThinButton21.BackgroundImage")));
            this.bunifuThinButton21.ButtonText = "تبديل المستخدمين";
            this.bunifuThinButton21.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuThinButton21.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.bunifuThinButton21.ForeColor = System.Drawing.Color.White;
            this.bunifuThinButton21.IdleBorderThickness = 1;
            this.bunifuThinButton21.IdleCornerRadius = 20;
            this.bunifuThinButton21.IdleFillColor = System.Drawing.Color.Transparent;
            this.bunifuThinButton21.IdleForecolor = System.Drawing.Color.White;
            this.bunifuThinButton21.IdleLineColor = System.Drawing.Color.Transparent;
            this.bunifuThinButton21.Location = new System.Drawing.Point(5, 318);
            this.bunifuThinButton21.Margin = new System.Windows.Forms.Padding(9);
            this.bunifuThinButton21.Name = "bunifuThinButton21";
            this.bunifuThinButton21.Size = new System.Drawing.Size(230, 75);
            this.bunifuThinButton21.TabIndex = 7;
            this.bunifuThinButton21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bunifuThinButton21.Click += new System.EventHandler(this.bunifuThinButton21_Click);
            // 
            // reception_management
            // 
            this.reception_management.ActiveBorderThickness = 1;
            this.reception_management.ActiveCornerRadius = 20;
            this.reception_management.ActiveFillColor = System.Drawing.Color.Khaki;
            this.reception_management.ActiveForecolor = System.Drawing.Color.Black;
            this.reception_management.ActiveLineColor = System.Drawing.Color.Transparent;
            this.reception_management.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.reception_management.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("reception_management.BackgroundImage")));
            this.reception_management.ButtonText = "اداره الاستقبال ";
            this.reception_management.Cursor = System.Windows.Forms.Cursors.Hand;
            this.reception_management.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reception_management.ForeColor = System.Drawing.Color.White;
            this.reception_management.IdleBorderThickness = 1;
            this.reception_management.IdleCornerRadius = 20;
            this.reception_management.IdleFillColor = System.Drawing.Color.Transparent;
            this.reception_management.IdleForecolor = System.Drawing.Color.White;
            this.reception_management.IdleLineColor = System.Drawing.Color.Transparent;
            this.reception_management.Location = new System.Drawing.Point(5, 225);
            this.reception_management.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.reception_management.Name = "reception_management";
            this.reception_management.Size = new System.Drawing.Size(230, 75);
            this.reception_management.TabIndex = 4;
            this.reception_management.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.reception_management.Click += new System.EventHandler(this.reception_management_Click);
            // 
            // bunifuThinButton24
            // 
            this.bunifuThinButton24.ActiveBorderThickness = 1;
            this.bunifuThinButton24.ActiveCornerRadius = 20;
            this.bunifuThinButton24.ActiveFillColor = System.Drawing.Color.Khaki;
            this.bunifuThinButton24.ActiveForecolor = System.Drawing.Color.Black;
            this.bunifuThinButton24.ActiveLineColor = System.Drawing.Color.Transparent;
            this.bunifuThinButton24.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuThinButton24.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.bunifuThinButton24.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuThinButton24.BackgroundImage")));
            this.bunifuThinButton24.ButtonText = "تسجيل خروج";
            this.bunifuThinButton24.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bunifuThinButton24.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuThinButton24.ForeColor = System.Drawing.Color.White;
            this.bunifuThinButton24.IdleBorderThickness = 1;
            this.bunifuThinButton24.IdleCornerRadius = 20;
            this.bunifuThinButton24.IdleFillColor = System.Drawing.Color.Transparent;
            this.bunifuThinButton24.IdleForecolor = System.Drawing.Color.White;
            this.bunifuThinButton24.IdleLineColor = System.Drawing.Color.Transparent;
            this.bunifuThinButton24.Location = new System.Drawing.Point(5, 687);
            this.bunifuThinButton24.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.bunifuThinButton24.Name = "bunifuThinButton24";
            this.bunifuThinButton24.Size = new System.Drawing.Size(230, 75);
            this.bunifuThinButton24.TabIndex = 5;
            this.bunifuThinButton24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.bunifuThinButton24.Click += new System.EventHandler(this.bunifuThinButton24_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(20, 165);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 36);
            this.label1.TabIndex = 4;
            this.label1.Text = "موظف الاستقبال ";
            // 
            // bunifuImageButton1
            // 
            this.bunifuImageButton1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton1.Enabled = false;
            this.bunifuImageButton1.Image = global::ER_management.Properties.Resources.man;
            this.bunifuImageButton1.ImageActive = null;
            this.bunifuImageButton1.Location = new System.Drawing.Point(46, 27);
            this.bunifuImageButton1.Name = "bunifuImageButton1";
            this.bunifuImageButton1.Size = new System.Drawing.Size(148, 121);
            this.bunifuImageButton1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton1.TabIndex = 0;
            this.bunifuImageButton1.TabStop = false;
            this.bunifuImageButton1.Zoom = 10;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.FillWeight = 220F;
            this.dataGridViewTextBoxColumn1.HeaderText = "اسم المريض";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.FillWeight = 180F;
            this.dataGridViewTextBoxColumn2.HeaderText = "الرقم القومي ";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.FillWeight = 150F;
            this.dataGridViewTextBoxColumn3.HeaderText = "الاجراء";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.FillWeight = 70F;
            this.dataGridViewTextBoxColumn4.HeaderText = "العمر ";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // ReceptionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1837, 780);
            this.Controls.Add(this.reception_table_panel);
            this.Controls.Add(this.bunifuGradientPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ReceptionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ReceptionForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.ReceptionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton3)).EndInit();
            this.reception_table_panel.ResumeLayout(false);
            this.bunifuGradientPanel3.ResumeLayout(false);
            this.bunifuGradientPanel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).EndInit();
            this.bunifuGradientPanel2.ResumeLayout(false);
            this.bunifuGradientPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Search_oldpatient)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton4)).EndInit();
            this.bunifuGradientPanel1.ResumeLayout(false);
            this.bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Bunifu.Framework.UI.BunifuThinButton2 bunifuThinButton22;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label8;
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TableLayoutPanel reception_table_panel;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel1;
        private Bunifu.Framework.UI.BunifuThinButton2 bunifuThinButton24;
        private System.Windows.Forms.Label label1;
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton1;
        private Bunifu.Framework.UI.BunifuThinButton2 reception_management;
        private Bunifu.Framework.UI.BunifuThinButton2 bunifuThinButton21;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton2;
        private System.Windows.Forms.Label label3;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel2;
        private Bunifu.Framework.UI.BunifuThinButton2 btn_Add_to_waiting_queue2;
        private System.Windows.Forms.DataGridView dataGridView_Search_oldpatient;
        private System.Windows.Forms.TextBox txt_Search_oldpatient;
        private System.Windows.Forms.Label label13;
        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel3;
        private System.Windows.Forms.Label lbl_Warning_field_empty1;
        private System.Windows.Forms.ComboBox combo_patient_degree_of_seriousness;
        private System.Windows.Forms.ComboBox combo_patient_bloodtype;
        private System.Windows.Forms.TextBox txt_patient_age;
        private System.Windows.Forms.TextBox txt_patient_nationalnumber;
        private System.Windows.Forms.TextBox txt_patient_name;
        private Bunifu.Framework.UI.BunifuThinButton2 btn_Add_to_waiting_queue1;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel1;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel2;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel3;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel4;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel5;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lbl_Warning_field_empty2;
        private Bunifu.Framework.UI.BunifuThinButton2 btn_Emergency_diversion;
        private System.Windows.Forms.Label lbl_Warning_field_empty5;
        private System.Windows.Forms.Label lbl_Warning_field_empty4;
        private System.Windows.Forms.Label lbl_Warning_field_empty3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
