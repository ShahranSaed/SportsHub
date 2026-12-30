using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace SportsHub.Forms.Auth
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            Color Dark = Color.FromArgb(5, 7, 16);
            Color Green = Color.FromArgb(24, 210, 112);
            Color LightGreen = Color.FromArgb(125, 255, 190);
            Color InputColor = Color.FromArgb(23, 24, 37);

            this.leftPanel = new Guna2Panel();
            this.logoRow = new FlowLayoutPanel();
            this.lblLogo = new Label();
            this.lblLogoHub = new Label();
            this.lblTagline = new Label();
            this.lblWelcome = new Label();
            this.lblIntro = new Label();
            this.flow = new FlowLayoutPanel();
            this.lblHeading = new Label();
            this.lblSubtitle = new Label();
            this.lblEmail = new Label();
            this.txtEmail = new Guna2TextBox();
            this.lblPassword = new Label();
            this.passwordRow = new TableLayoutPanel();
            this.txtPassword = new Guna2TextBox();
            this.btnShowPassword = new Guna2Button();
            this.lblStatus = new Label();
            this.btnLogin = new Guna2Button();
            this.btnSignUp = new Guna2Button();

            this.leftPanel.SuspendLayout();
            this.logoRow.SuspendLayout();
            this.flow.SuspendLayout();
            this.passwordRow.SuspendLayout();
            this.SuspendLayout();

            // 
            // leftPanel
            // 
            this.leftPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.leftPanel.BorderRadius = 0;
            this.leftPanel.FillColor = Color.FromArgb(16, 140, 82);
            this.leftPanel.Location = new Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new Size(400, 600);
            this.leftPanel.Controls.Add(this.logoRow);
            this.leftPanel.Controls.Add(this.lblTagline);
            this.leftPanel.Controls.Add(this.lblWelcome);
            this.leftPanel.Controls.Add(this.lblIntro);

            // logoRow
            this.logoRow.BackColor = Color.Transparent;
            this.logoRow.Location = new Point(45, 60);
            this.logoRow.Margin = new Padding(0);
            this.logoRow.Name = "logoRow";
            this.logoRow.Size = new Size(340, 70);
            this.logoRow.WrapContents = false;
            this.logoRow.Controls.Add(this.lblLogo);
            this.logoRow.Controls.Add(this.lblLogoHub);

            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = Color.Transparent;
            this.lblLogo.Font = new Font("Segoe UI", 34, FontStyle.Bold);
            this.lblLogo.ForeColor = Color.White;
            this.lblLogo.Location = new Point(0, 0);
            this.lblLogo.Margin = new Padding(0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new Size(141, 63);
            this.lblLogo.Text = "SPORTS";

            this.lblLogoHub.AutoSize = true;
            this.lblLogoHub.BackColor = Color.Transparent;
            this.lblLogoHub.Font = new Font("Segoe UI", 34, FontStyle.Bold);
            this.lblLogoHub.ForeColor = Color.FromArgb(0, 70, 35);
            this.lblLogoHub.Location = new Point(141, 0);
            this.lblLogoHub.Margin = new Padding(0);
            this.lblLogoHub.Name = "lblLogoHub";
            this.lblLogoHub.Size = new Size(88, 63);
            this.lblLogoHub.Text = "HUB";

            this.lblTagline.AutoSize = true;
            this.lblTagline.BackColor = Color.Transparent;
            this.lblTagline.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblTagline.ForeColor = Color.FromArgb(0, 70, 35);
            this.lblTagline.Location = new Point(52, 132);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new Size(180, 23);
            this.lblTagline.Text = "YOUR SPORTS MARKETPLACE";

            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = Color.Transparent;
            this.lblWelcome.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.White;
            this.lblWelcome.Location = new Point(45, 250);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(206, 48);
            this.lblWelcome.Text = "Welcome back";

            this.lblIntro.AutoSize = true;
            this.lblIntro.BackColor = Color.Transparent;
            this.lblIntro.Font = new Font("Segoe UI", 10);
            this.lblIntro.ForeColor = Color.White;
            this.lblIntro.Location = new Point(48, 300);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new Size(310, 46);
            this.lblIntro.Text = "Log in to browse sports products,\nmanage your shop or run the platform.";

            // 
            // flow
            // 
            this.flow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.flow.AutoScroll = true;
            this.flow.BackColor = Dark;
            this.flow.FlowDirection = FlowDirection.TopDown;
            this.flow.Location = new Point(400, 0);
            this.flow.Name = "flow";
            this.flow.Padding = new Padding(60, 60, 0, 10);
            this.flow.Size = new Size(540, 600);
            this.flow.WrapContents = false;
            this.flow.Controls.Add(this.lblHeading);
            this.flow.Controls.Add(this.lblSubtitle);
            this.flow.Controls.Add(this.lblEmail);
            this.flow.Controls.Add(this.txtEmail);
            this.flow.Controls.Add(this.lblPassword);
            this.flow.Controls.Add(this.passwordRow);
            this.flow.Controls.Add(this.lblStatus);
            this.flow.Controls.Add(this.btnLogin);
            this.flow.Controls.Add(this.btnSignUp);

            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = Color.Transparent;
            this.lblHeading.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.lblHeading.ForeColor = Color.White;
            this.lblHeading.Location = new Point(60, 60);
            this.lblHeading.Margin = new Padding(0, 0, 0, 2);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new Size(85, 48);
            this.lblHeading.Text = "Login";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = Color.Transparent;
            this.lblSubtitle.Font = new Font("Segoe UI", 9);
            this.lblSubtitle.ForeColor = Color.Silver;
            this.lblSubtitle.Location = new Point(62, 114);
            this.lblSubtitle.Margin = new Padding(2, 0, 0, 10);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(240, 21);
            this.lblSubtitle.Text = "Enter your email and password to continue.";

            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = Color.Transparent;
            this.lblEmail.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblEmail.ForeColor = Color.White;
            this.lblEmail.Location = new Point(62, 149);
            this.lblEmail.Margin = new Padding(2, 12, 0, 4);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new Size(110, 21);
            this.lblEmail.Text = "Email (Login ID)";

            this.txtEmail.BorderColor = Color.FromArgb(42, 45, 60);
            this.txtEmail.BorderRadius = 9;
            this.txtEmail.BorderThickness = 1;
            this.txtEmail.Cursor = Cursors.IBeam;
            this.txtEmail.FillColor = InputColor;
            this.txtEmail.Font = new Font("Segoe UI", 10);
            this.txtEmail.ForeColor = Color.White;
            this.txtEmail.HoverState.BorderColor = Green;
            this.txtEmail.Location = new Point(60, 176);
            this.txtEmail.Margin = new Padding(0);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderForeColor = Color.FromArgb(155, 160, 175);
            this.txtEmail.PlaceholderText = "Enter your email address";
            this.txtEmail.Size = new Size(440, 42);
            this.txtEmail.TabIndex = 0;

            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = Color.Transparent;
            this.lblPassword.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.White;
            this.lblPassword.Location = new Point(62, 230);
            this.lblPassword.Margin = new Padding(2, 12, 0, 4);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(74, 21);
            this.lblPassword.Text = "Password";

            this.passwordRow.BackColor = Color.Transparent;
            this.passwordRow.ColumnCount = 2;
            this.passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            this.passwordRow.Location = new Point(60, 257);
            this.passwordRow.Margin = new Padding(0);
            this.passwordRow.Name = "passwordRow";
            this.passwordRow.RowCount = 1;
            this.passwordRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.passwordRow.Size = new Size(440, 52);
            this.passwordRow.Controls.Add(this.txtPassword, 0, 0);
            this.passwordRow.Controls.Add(this.btnShowPassword, 1, 0);

            this.txtPassword.BorderColor = Color.FromArgb(42, 45, 60);
            this.txtPassword.BorderRadius = 9;
            this.txtPassword.BorderThickness = 1;
            this.txtPassword.Cursor = Cursors.IBeam;
            this.txtPassword.Dock = DockStyle.Fill;
            this.txtPassword.FillColor = InputColor;
            this.txtPassword.Font = new Font("Segoe UI", 10);
            this.txtPassword.ForeColor = Color.White;
            this.txtPassword.HoverState.BorderColor = Green;
            this.txtPassword.Margin = new Padding(0, 0, 8, 0);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = Color.FromArgb(155, 160, 175);
            this.txtPassword.PlaceholderText = "Enter your password";
            this.txtPassword.Size = new Size(342, 52);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnShowPassword.BorderRadius = 8;
            this.btnShowPassword.Cursor = Cursors.Hand;
            this.btnShowPassword.Dock = DockStyle.Fill;
            this.btnShowPassword.FillColor = Color.FromArgb(30, 34, 48);
            this.btnShowPassword.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            this.btnShowPassword.ForeColor = LightGreen;
            this.btnShowPassword.Location = new Point(352, 0);
            this.btnShowPassword.Margin = new Padding(0);
            this.btnShowPassword.Name = "btnShowPassword";
            this.btnShowPassword.Size = new Size(88, 52);
            this.btnShowPassword.TabStop = false;
            this.btnShowPassword.Text = "SHOW";
            this.btnShowPassword.Click += new System.EventHandler(this.BtnShowPassword_Click);

            this.lblStatus.AutoSize = false;
            this.lblStatus.BackColor = Color.Transparent;
            this.lblStatus.Font = new Font("Segoe UI", 9);
            this.lblStatus.ForeColor = Color.Silver;
            this.lblStatus.Location = new Point(60, 321);
            this.lblStatus.Margin = new Padding(0, 10, 0, 4);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(440, 44);
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            this.btnLogin.BorderRadius = 10;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.FillColor = Color.FromArgb(20, 170, 90);
            this.btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.HoverState.FillColor = Color.FromArgb(35, 200, 110);
            this.btnLogin.Location = new Point(60, 379);
            this.btnLogin.Margin = new Padding(0);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(440, 50);
            this.btnLogin.TabIndex = 2;
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);

            this.btnSignUp.BorderRadius = 10;
            this.btnSignUp.Cursor = Cursors.Hand;
            this.btnSignUp.FillColor = Color.FromArgb(30, 34, 48);
            this.btnSignUp.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.btnSignUp.ForeColor = LightGreen;
            this.btnSignUp.Location = new Point(60, 439);
            this.btnSignUp.Margin = new Padding(0, 10, 0, 0);
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Size = new Size(440, 42);
            this.btnSignUp.TabIndex = 3;
            this.btnSignUp.Text = "CREATE A NEW ACCOUNT";
            this.btnSignUp.Click += new System.EventHandler(this.BtnSignUp_Click);

            // 
            // LoginForm
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Dark;
            this.ClientSize = new Size(940, 600);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.leftPanel);
            this.DoubleBuffered = true;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SportsHub | Login";
            this.KeyDown += new KeyEventHandler(this.LoginForm_KeyDown);

            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.logoRow.ResumeLayout(false);
            this.logoRow.PerformLayout();
            this.flow.ResumeLayout(false);
            this.flow.PerformLayout();
            this.passwordRow.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Guna2Panel leftPanel;
        private FlowLayoutPanel logoRow;
        private Label lblLogo;
        private Label lblLogoHub;
        private Label lblTagline;
        private Label lblWelcome;
        private Label lblIntro;
        private FlowLayoutPanel flow;
        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblEmail;
        private Guna2TextBox txtEmail;
        private Label lblPassword;
        private TableLayoutPanel passwordRow;
        private Guna2TextBox txtPassword;
        private Guna2Button btnShowPassword;
        private Label lblStatus;
        private Guna2Button btnLogin;
        private Guna2Button btnSignUp;
    }
}
