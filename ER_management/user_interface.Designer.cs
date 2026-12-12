namespace ER_management
{
    partial class user_interface
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(user_interface));
            this.username_combobox = new System.Windows.Forms.ComboBox();
            this.bunifuCustomLabel2 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.bunifuCustomLabel3 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.txtPassword = new WindowsFormsControlLibrary1.BunifuCustomTextbox();
            this.button_Logout = new Bunifu.Framework.UI.BunifuThinButton2();
            this.hide_password = new Bunifu.Framework.UI.BunifuImageButton();
            this.show_password = new Bunifu.Framework.UI.BunifuImageButton();
            this.bunifuImageButton2 = new Bunifu.Framework.UI.BunifuImageButton();
            this.bunifuImageButton1 = new Bunifu.Framework.UI.BunifuImageButton();
            this.button_Login = new Bunifu.Framework.UI.BunifuThinButton2();
            this.bunifuGradientPanel1 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
            ((System.ComponentModel.ISupportInitialize)(this.hide_password)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.show_password)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).BeginInit();
            this.bunifuGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // username_combobox
            // 
            this.username_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.username_combobox.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.username_combobox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(78)))), ((int)(((byte)(76)))));
            this.username_combobox.FormattingEnabled = true;
            this.username_combobox.Items.AddRange(new object[] {
            "مدير النظام ",
            "موظف الاستقبال ",
            "دكتور الطوارئ ",
            "الصيدليه"});
            this.username_combobox.Location = new System.Drawing.Point(256, 206);
            this.username_combobox.Margin = new System.Windows.Forms.Padding(4);
            this.username_combobox.Name = "username_combobox";
            this.username_combobox.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.username_combobox.Size = new System.Drawing.Size(368, 44);
            this.username_combobox.TabIndex = 1;
            this.username_combobox.Enter += new System.EventHandler(this.username_combobox_Enter);
            this.username_combobox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.username_combobox_KeyDown);
            this.username_combobox.Leave += new System.EventHandler(this.username_combobox_Leave);
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Cairo", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(78)))), ((int)(((byte)(76)))));
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(641, 191);
            this.bunifuCustomLabel2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(286, 70);
            this.bunifuCustomLabel2.TabIndex = 2;
            this.bunifuCustomLabel2.Text = "اسم المستخدم ";
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Cairo", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(78)))), ((int)(((byte)(76)))));
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(660, 308);
            this.bunifuCustomLabel3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(238, 70);
            this.bunifuCustomLabel3.TabIndex = 3;
            this.bunifuCustomLabel3.Text = "الرقم السري ";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderColor = System.Drawing.Color.ForestGreen;
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(78)))), ((int)(((byte)(76)))));
            this.txtPassword.Location = new System.Drawing.Point(256, 322);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPassword.Size = new System.Drawing.Size(368, 41);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.Text = "اكتب الرقم السري";
            this.txtPassword.Enter += new System.EventHandler(this.bunifuCustomTextbox1_Enter);
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);
            this.txtPassword.Leave += new System.EventHandler(this.bunifuCustomTextbox1_Leave);
            // 
            // button_Logout
            // 
            this.button_Logout.ActiveBorderThickness = 1;
            this.button_Logout.ActiveCornerRadius = 20;
            this.button_Logout.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(78)))), ((int)(((byte)(76)))));
            this.button_Logout.ActiveForecolor = System.Drawing.Color.White;
            this.button_Logout.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(105)))), ((int)(((byte)(102)))));
            this.button_Logout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.button_Logout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button_Logout.BackgroundImage")));
            this.button_Logout.ButtonText = "خروج";
            this.button_Logout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Logout.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Logout.ForeColor = System.Drawing.Color.Transparent;
            this.button_Logout.IdleBorderThickness = 1;
            this.button_Logout.IdleCornerRadius = 20;
            this.button_Logout.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(52)))), ((int)(((byte)(51)))));
            this.button_Logout.IdleForecolor = System.Drawing.Color.White;
            this.button_Logout.IdleLineColor = System.Drawing.Color.White;
            this.button_Logout.Location = new System.Drawing.Point(113, 433);
            this.button_Logout.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.button_Logout.Name = "button_Logout";
            this.button_Logout.Size = new System.Drawing.Size(239, 75);
            this.button_Logout.TabIndex = 10;
            this.button_Logout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.button_Logout.Click += new System.EventHandler(this.button_Logout_Click);
            // 
            // hide_password
            // 
            this.hide_password.BackColor = System.Drawing.Color.Transparent;
            this.hide_password.Image = ((System.Drawing.Image)(resources.GetObject("hide_password.Image")));
            this.hide_password.ImageActive = null;
            this.hide_password.Location = new System.Drawing.Point(157, 322);
            this.hide_password.Margin = new System.Windows.Forms.Padding(4);
            this.hide_password.Name = "hide_password";
            this.hide_password.Size = new System.Drawing.Size(72, 48);
            this.hide_password.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.hide_password.TabIndex = 9;
            this.hide_password.TabStop = false;
            this.hide_password.Zoom = 10;
            this.hide_password.Click += new System.EventHandler(this.hide_password_Click);
            // 
            // show_password
            // 
            this.show_password.BackColor = System.Drawing.Color.Transparent;
            this.show_password.Image = ((System.Drawing.Image)(resources.GetObject("show_password.Image")));
            this.show_password.ImageActive = null;
            this.show_password.Location = new System.Drawing.Point(157, 322);
            this.show_password.Margin = new System.Windows.Forms.Padding(4);
            this.show_password.Name = "show_password";
            this.show_password.Size = new System.Drawing.Size(72, 48);
            this.show_password.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.show_password.TabIndex = 8;
            this.show_password.TabStop = false;
            this.show_password.Zoom = 10;
            this.show_password.Click += new System.EventHandler(this.show_password_Click);
            // 
            // bunifuImageButton2
            // 
            this.bunifuImageButton2.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton2.Enabled = false;
            this.bunifuImageButton2.Image = ((System.Drawing.Image)(resources.GetObject("bunifuImageButton2.Image")));
            this.bunifuImageButton2.ImageActive = null;
            this.bunifuImageButton2.Location = new System.Drawing.Point(915, 308);
            this.bunifuImageButton2.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuImageButton2.Name = "bunifuImageButton2";
            this.bunifuImageButton2.Size = new System.Drawing.Size(76, 70);
            this.bunifuImageButton2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton2.TabIndex = 7;
            this.bunifuImageButton2.TabStop = false;
            this.bunifuImageButton2.Zoom = 10;
            // 
            // bunifuImageButton1
            // 
            this.bunifuImageButton1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuImageButton1.Enabled = false;
            this.bunifuImageButton1.Image = ((System.Drawing.Image)(resources.GetObject("bunifuImageButton1.Image")));
            this.bunifuImageButton1.ImageActive = null;
            this.bunifuImageButton1.Location = new System.Drawing.Point(915, 198);
            this.bunifuImageButton1.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuImageButton1.Name = "bunifuImageButton1";
            this.bunifuImageButton1.Size = new System.Drawing.Size(76, 60);
            this.bunifuImageButton1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton1.TabIndex = 6;
            this.bunifuImageButton1.TabStop = false;
            this.bunifuImageButton1.Zoom = 10;
            // 
            // button_Login
            // 
            this.button_Login.ActiveBorderThickness = 1;
            this.button_Login.ActiveCornerRadius = 20;
            this.button_Login.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(78)))), ((int)(((byte)(76)))));
            this.button_Login.ActiveForecolor = System.Drawing.Color.White;
            this.button_Login.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button_Login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.button_Login.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button_Login.BackgroundImage")));
            this.button_Login.ButtonText = "تسجيل الدخول ";
            this.button_Login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_Login.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Login.ForeColor = System.Drawing.Color.White;
            this.button_Login.IdleBorderThickness = 1;
            this.button_Login.IdleCornerRadius = 20;
            this.button_Login.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(52)))), ((int)(((byte)(51)))));
            this.button_Login.IdleForecolor = System.Drawing.Color.White;
            this.button_Login.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button_Login.Location = new System.Drawing.Point(673, 433);
            this.button_Login.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.button_Login.Name = "button_Login";
            this.button_Login.Size = new System.Drawing.Size(267, 75);
            this.button_Login.TabIndex = 5;
            this.button_Login.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.button_Login.Click += new System.EventHandler(this.button_Login_Click);
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.Controls.Add(this.bunifuCustomLabel1);
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(52)))), ((int)(((byte)(51)))));
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(52)))), ((int)(((byte)(51)))));
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(52)))), ((int)(((byte)(51)))));
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(52)))), ((int)(((byte)(51)))));
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(3, 4);
            this.bunifuGradientPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(1057, 110);
            this.bunifuGradientPanel1.TabIndex = 0;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.White;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(13, 22);
            this.bunifuCustomLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(692, 69);
            this.bunifuCustomLabel1.TabIndex = 0;
            this.bunifuCustomLabel1.Text = "ER_Management - Login";
            // 
            // user_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.ControlBox = false;
            this.Controls.Add(this.button_Logout);
            this.Controls.Add(this.hide_password);
            this.Controls.Add(this.show_password);
            this.Controls.Add(this.bunifuImageButton2);
            this.Controls.Add(this.bunifuImageButton1);
            this.Controls.Add(this.button_Login);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.bunifuCustomLabel3);
            this.Controls.Add(this.bunifuCustomLabel2);
            this.Controls.Add(this.username_combobox);
            this.Controls.Add(this.bunifuGradientPanel1);
            this.ForeColor = System.Drawing.Color.Transparent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "user_interface";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.user_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.hide_password)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.show_password)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton1)).EndInit();
            this.bunifuGradientPanel1.ResumeLayout(false);
            this.bunifuGradientPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Bunifu.Framework.UI.BunifuGradientPanel bunifuGradientPanel1;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel1;
        private System.Windows.Forms.ComboBox username_combobox;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel2;
        private Bunifu.Framework.UI.BunifuCustomLabel bunifuCustomLabel3;
        private WindowsFormsControlLibrary1.BunifuCustomTextbox txtPassword;
        private Bunifu.Framework.UI.BunifuThinButton2 button_Login;
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton1;
        private Bunifu.Framework.UI.BunifuImageButton bunifuImageButton2;
        private Bunifu.Framework.UI.BunifuImageButton show_password;
        private Bunifu.Framework.UI.BunifuImageButton hide_password;
        private Bunifu.Framework.UI.BunifuThinButton2 button_Logout;
    }
}

