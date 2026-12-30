using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace SportsHub.Forms.SuperAdmin
{
    partial class AdminSetupForm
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
            this.lblHeadingBrand = new Label();
            this.lblIntro = new Label();
            this.progressLine = new Panel();
            this.card1 = new Guna2Panel();
            this.lblStep1Title = new Label();
            this.lblStep1Desc = new Label();
            this.circle1 = new Guna2Panel();
            this.lblStep1Num = new Label();
            this.card2 = new Guna2Panel();
            this.lblStep2Title = new Label();
            this.lblStep2Desc = new Label();
            this.circle2 = new Guna2Panel();
            this.lblStep2Num = new Label();
            this.card3 = new Guna2Panel();
            this.lblStep3Title = new Label();
            this.lblStep3Desc = new Label();
            this.circle3 = new Guna2Panel();
            this.lblStep3Num = new Label();
            this.lblFooter = new Label();

            this.flow = new FlowLayoutPanel();
            this.lblHeading = new Label();
            this.lblSubtitle = new Label();
            this.lblName = new Label();
            this.txtName = new Guna2TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new Guna2TextBox();
            this.lblPhone = new Label();
            this.txtPhone = new Guna2TextBox();
            this.lblPassword = new Label();
            this.passwordRow = new TableLayoutPanel();
            this.txtPassword = new Guna2TextBox();
            this.btnShowPassword = new Guna2Button();
            this.lblConfirmPassword = new Label();
            this.txtConfirmPassword = new Guna2TextBox();
            this.lblStatus = new Label();
            this.btnCreate = new Guna2Button();
            this.lblBottom = new Label();

            this.leftPanel.SuspendLayout();
            this.logoRow.SuspendLayout();
            this.card1.SuspendLayout();
            this.circle1.SuspendLayout();
            this.card2.SuspendLayout();
            this.circle2.SuspendLayout();
            this.card3.SuspendLayout();
            this.circle3.SuspendLayout();
            this.flow.SuspendLayout();
            this.passwordRow.SuspendLayout();
            this.SuspendLayout();

            // ---------- left branding panel ----------
            this.leftPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.leftPanel.BorderRadius = 0;
            this.leftPanel.FillColor = Color.FromArgb(16, 140, 82);
            this.leftPanel.Location = new Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new Size(440, 700);
            this.leftPanel.Controls.Add(this.progressLine);
            this.leftPanel.Controls.Add(this.logoRow);
            this.leftPanel.Controls.Add(this.lblTagline);
            this.leftPanel.Controls.Add(this.lblHeadingBrand);
            this.leftPanel.Controls.Add(this.lblIntro);
            this.leftPanel.Controls.Add(this.card1);
            this.leftPanel.Controls.Add(this.card2);
            this.leftPanel.Controls.Add(this.card3);
            this.leftPanel.Controls.Add(this.circle1);
            this.leftPanel.Controls.Add(this.circle2);
            this.leftPanel.Controls.Add(this.circle3);
            this.leftPanel.Controls.Add(this.lblFooter);

            this.logoRow.BackColor = Color.Transparent;
            this.logoRow.Location = new Point(45, 40);
            this.logoRow.Margin = new Padding(0);
            this.logoRow.Name = "logoRow";
            this.logoRow.Size = new Size(380, 70);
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
            this.lblLogo.Text = "SPORTS";

            this.lblLogoHub.AutoSize = true;
            this.lblLogoHub.BackColor = Color.Transparent;
            this.lblLogoHub.Font = new Font("Segoe UI", 34, FontStyle.Bold);
            this.lblLogoHub.ForeColor = Color.FromArgb(0, 70, 35);
            this.lblLogoHub.Location = new Point(141, 0);
            this.lblLogoHub.Margin = new Padding(0);
            this.lblLogoHub.Name = "lblLogoHub";
            this.lblLogoHub.Text = "HUB";

            this.lblTagline.BackColor = Color.Transparent;
            this.lblTagline.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblTagline.ForeColor = Color.FromArgb(0, 80, 40);
            this.lblTagline.Location = new Point(52, 112);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new Size(330, 28);
            this.lblTagline.Text = "YOUR SPORTS MARKETPLACE";
            this.lblTagline.TextAlign = ContentAlignment.MiddleLeft;

            this.lblHeadingBrand.BackColor = Color.Transparent;
            this.lblHeadingBrand.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.lblHeadingBrand.ForeColor = Color.White;
            this.lblHeadingBrand.Location = new Point(45, 170);
            this.lblHeadingBrand.Name = "lblHeadingBrand";
            this.lblHeadingBrand.Size = new Size(370, 48);
            this.lblHeadingBrand.Text = "Get started with us";
            this.lblHeadingBrand.TextAlign = ContentAlignment.MiddleLeft;

            this.lblIntro.BackColor = Color.Transparent;
            this.lblIntro.Font = new Font("Segoe UI", 10);
            this.lblIntro.ForeColor = Color.White;
            this.lblIntro.Location = new Point(48, 220);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new Size(355, 55);
            this.lblIntro.Text = "Complete these simple steps to set up\nyour SportsHub administrator account.";
            this.lblIntro.TextAlign = ContentAlignment.MiddleLeft;

            this.progressLine.BackColor = Color.FromArgb(110, 220, 165);
            this.progressLine.Location = new Point(94, 338);
            this.progressLine.Name = "progressLine";
            this.progressLine.Size = new Size(2, 180);

            // Step 1
            this.card1.BorderColor = Color.FromArgb(70, 170, 120);
            this.card1.BorderRadius = 12;
            this.card1.BorderThickness = 1;
            this.card1.FillColor = Color.FromArgb(20, 35, 32);
            this.card1.Location = new Point(95, 300);
            this.card1.Name = "card1";
            this.card1.Size = new Size(300, 76);
            this.card1.UseTransparentBackground = true;
            this.card1.Controls.Add(this.lblStep1Title);
            this.card1.Controls.Add(this.lblStep1Desc);

            this.lblStep1Title.BackColor = Color.Transparent;
            this.lblStep1Title.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblStep1Title.ForeColor = Color.White;
            this.lblStep1Title.Location = new Point(30, 12);
            this.lblStep1Title.Name = "lblStep1Title";
            this.lblStep1Title.Size = new Size(260, 25);
            this.lblStep1Title.Text = "Create your administrator profile";
            this.lblStep1Title.TextAlign = ContentAlignment.MiddleLeft;

            this.lblStep1Desc.BackColor = Color.Transparent;
            this.lblStep1Desc.Font = new Font("Segoe UI", 8);
            this.lblStep1Desc.ForeColor = Color.LightGray;
            this.lblStep1Desc.Location = new Point(30, 40);
            this.lblStep1Desc.Name = "lblStep1Desc";
            this.lblStep1Desc.Size = new Size(260, 22);
            this.lblStep1Desc.Text = "Enter your personal information.";
            this.lblStep1Desc.TextAlign = ContentAlignment.MiddleLeft;

            this.circle1.BorderColor = LightGreen;
            this.circle1.BorderRadius = 14;
            this.circle1.BorderThickness = 1;
            this.circle1.FillColor = Color.FromArgb(5, 45, 30);
            this.circle1.Location = new Point(81, 324);
            this.circle1.Name = "circle1";
            this.circle1.Size = new Size(28, 28);
            this.circle1.UseTransparentBackground = true;
            this.circle1.Controls.Add(this.lblStep1Num);

            this.lblStep1Num.BackColor = Color.Transparent;
            this.lblStep1Num.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblStep1Num.ForeColor = Color.White;
            this.lblStep1Num.Location = new Point(0, 0);
            this.lblStep1Num.Name = "lblStep1Num";
            this.lblStep1Num.Size = new Size(28, 28);
            this.lblStep1Num.Text = "1";
            this.lblStep1Num.TextAlign = ContentAlignment.MiddleCenter;

            // Step 2
            this.card2.BorderColor = Color.FromArgb(70, 170, 120);
            this.card2.BorderRadius = 12;
            this.card2.BorderThickness = 1;
            this.card2.FillColor = Color.FromArgb(20, 35, 32);
            this.card2.Location = new Point(95, 390);
            this.card2.Name = "card2";
            this.card2.Size = new Size(300, 76);
            this.card2.UseTransparentBackground = true;
            this.card2.Controls.Add(this.lblStep2Title);
            this.card2.Controls.Add(this.lblStep2Desc);

            this.lblStep2Title.BackColor = Color.Transparent;
            this.lblStep2Title.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblStep2Title.ForeColor = Color.White;
            this.lblStep2Title.Location = new Point(30, 12);
            this.lblStep2Title.Name = "lblStep2Title";
            this.lblStep2Title.Size = new Size(260, 25);
            this.lblStep2Title.Text = "Secure your account";
            this.lblStep2Title.TextAlign = ContentAlignment.MiddleLeft;

            this.lblStep2Desc.BackColor = Color.Transparent;
            this.lblStep2Desc.Font = new Font("Segoe UI", 8);
            this.lblStep2Desc.ForeColor = Color.LightGray;
            this.lblStep2Desc.Location = new Point(30, 40);
            this.lblStep2Desc.Name = "lblStep2Desc";
            this.lblStep2Desc.Size = new Size(260, 22);
            this.lblStep2Desc.Text = "Set a strong administrator password.";
            this.lblStep2Desc.TextAlign = ContentAlignment.MiddleLeft;

            this.circle2.BorderColor = LightGreen;
            this.circle2.BorderRadius = 14;
            this.circle2.BorderThickness = 1;
            this.circle2.FillColor = Color.FromArgb(5, 45, 30);
            this.circle2.Location = new Point(81, 414);
            this.circle2.Name = "circle2";
            this.circle2.Size = new Size(28, 28);
            this.circle2.UseTransparentBackground = true;
            this.circle2.Controls.Add(this.lblStep2Num);

            this.lblStep2Num.BackColor = Color.Transparent;
            this.lblStep2Num.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblStep2Num.ForeColor = Color.White;
            this.lblStep2Num.Location = new Point(0, 0);
            this.lblStep2Num.Name = "lblStep2Num";
            this.lblStep2Num.Size = new Size(28, 28);
            this.lblStep2Num.Text = "2";
            this.lblStep2Num.TextAlign = ContentAlignment.MiddleCenter;

            // Step 3
            this.card3.BorderColor = Color.FromArgb(70, 170, 120);
            this.card3.BorderRadius = 12;
            this.card3.BorderThickness = 1;
            this.card3.FillColor = Color.FromArgb(20, 35, 32);
            this.card3.Location = new Point(95, 480);
            this.card3.Name = "card3";
            this.card3.Size = new Size(300, 76);
            this.card3.UseTransparentBackground = true;
            this.card3.Controls.Add(this.lblStep3Title);
            this.card3.Controls.Add(this.lblStep3Desc);

            this.lblStep3Title.BackColor = Color.Transparent;
            this.lblStep3Title.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblStep3Title.ForeColor = Color.White;
            this.lblStep3Title.Location = new Point(30, 12);
            this.lblStep3Title.Name = "lblStep3Title";
            this.lblStep3Title.Size = new Size(260, 25);
            this.lblStep3Title.Text = "Start managing SportsHub";
            this.lblStep3Title.TextAlign = ContentAlignment.MiddleLeft;

            this.lblStep3Desc.BackColor = Color.Transparent;
            this.lblStep3Desc.Font = new Font("Segoe UI", 8);
            this.lblStep3Desc.ForeColor = Color.LightGray;
            this.lblStep3Desc.Location = new Point(30, 40);
            this.lblStep3Desc.Name = "lblStep3Desc";
            this.lblStep3Desc.Size = new Size(260, 22);
            this.lblStep3Desc.Text = "Access your platform administration.";
            this.lblStep3Desc.TextAlign = ContentAlignment.MiddleLeft;

            this.circle3.BorderColor = LightGreen;
            this.circle3.BorderRadius = 14;
            this.circle3.BorderThickness = 1;
            this.circle3.FillColor = Color.FromArgb(5, 45, 30);
            this.circle3.Location = new Point(81, 504);
            this.circle3.Name = "circle3";
            this.circle3.Size = new Size(28, 28);
            this.circle3.UseTransparentBackground = true;
            this.circle3.Controls.Add(this.lblStep3Num);

            this.lblStep3Num.BackColor = Color.Transparent;
            this.lblStep3Num.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblStep3Num.ForeColor = Color.White;
            this.lblStep3Num.Location = new Point(0, 0);
            this.lblStep3Num.Name = "lblStep3Num";
            this.lblStep3Num.Size = new Size(28, 28);
            this.lblStep3Num.Text = "3";
            this.lblStep3Num.TextAlign = ContentAlignment.MiddleCenter;

            this.lblFooter.BackColor = Color.Transparent;
            this.lblFooter.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblFooter.ForeColor = Color.FromArgb(220, 255, 235);
            this.lblFooter.Location = new Point(48, 650);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new Size(350, 25);
            this.lblFooter.Text = "SPORTSHUB  |  ADMINISTRATION";
            this.lblFooter.TextAlign = ContentAlignment.MiddleLeft;

            // ---------- right registration panel ----------
            this.flow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.flow.AutoScroll = true;
            this.flow.BackColor = Dark;
            this.flow.FlowDirection = FlowDirection.TopDown;
            this.flow.Location = new Point(440, 0);
            this.flow.Name = "flow";
            this.flow.Padding = new Padding(60, 30, 0, 10);
            this.flow.Size = new Size(560, 700);
            this.flow.WrapContents = false;
            this.flow.Controls.Add(this.lblHeading);
            this.flow.Controls.Add(this.lblSubtitle);
            this.flow.Controls.Add(this.lblName);
            this.flow.Controls.Add(this.txtName);
            this.flow.Controls.Add(this.lblEmail);
            this.flow.Controls.Add(this.txtEmail);
            this.flow.Controls.Add(this.lblPhone);
            this.flow.Controls.Add(this.txtPhone);
            this.flow.Controls.Add(this.lblPassword);
            this.flow.Controls.Add(this.passwordRow);
            this.flow.Controls.Add(this.lblConfirmPassword);
            this.flow.Controls.Add(this.txtConfirmPassword);
            this.flow.Controls.Add(this.lblStatus);
            this.flow.Controls.Add(this.btnCreate);
            this.flow.Controls.Add(this.lblBottom);

            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = Color.Transparent;
            this.lblHeading.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.lblHeading.ForeColor = Color.White;
            this.lblHeading.Location = new Point(60, 30);
            this.lblHeading.Margin = new Padding(0, 0, 0, 2);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Text = "Create Admin Account";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = Color.Transparent;
            this.lblSubtitle.Font = new Font("Segoe UI", 9);
            this.lblSubtitle.ForeColor = Color.Silver;
            this.lblSubtitle.Location = new Point(62, 81);
            this.lblSubtitle.Margin = new Padding(2, 0, 0, 6);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Enter your details to create your administrator account.";

            this.lblName.AutoSize = true;
            this.lblName.BackColor = Color.Transparent;
            this.lblName.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblName.ForeColor = Color.White;
            this.lblName.Location = new Point(62, 123);
            this.lblName.Margin = new Padding(2, 12, 0, 4);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Full Name";

            this.txtName.BorderColor = Color.FromArgb(42, 45, 60);
            this.txtName.BorderRadius = 9;
            this.txtName.BorderThickness = 1;
            this.txtName.Cursor = Cursors.IBeam;
            this.txtName.FillColor = InputColor;
            this.txtName.Font = new Font("Segoe UI", 10);
            this.txtName.ForeColor = Color.White;
            this.txtName.HoverState.BorderColor = Green;
            this.txtName.Location = new Point(60, 150);
            this.txtName.Margin = new Padding(0);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderForeColor = Color.FromArgb(155, 160, 175);
            this.txtName.PlaceholderText = "Enter your full name";
            this.txtName.Size = new Size(440, 42);
            this.txtName.TabIndex = 0;

            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = Color.Transparent;
            this.lblEmail.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblEmail.ForeColor = Color.White;
            this.lblEmail.Location = new Point(62, 204);
            this.lblEmail.Margin = new Padding(2, 12, 0, 4);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email Address";

            this.txtEmail.BorderColor = Color.FromArgb(42, 45, 60);
            this.txtEmail.BorderRadius = 9;
            this.txtEmail.BorderThickness = 1;
            this.txtEmail.Cursor = Cursors.IBeam;
            this.txtEmail.FillColor = InputColor;
            this.txtEmail.Font = new Font("Segoe UI", 10);
            this.txtEmail.ForeColor = Color.White;
            this.txtEmail.HoverState.BorderColor = Green;
            this.txtEmail.Location = new Point(60, 231);
            this.txtEmail.Margin = new Padding(0);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderForeColor = Color.FromArgb(155, 160, 175);
            this.txtEmail.PlaceholderText = "Enter your email address";
            this.txtEmail.Size = new Size(440, 42);
            this.txtEmail.TabIndex = 1;

            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = Color.Transparent;
            this.lblPhone.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblPhone.ForeColor = Color.White;
            this.lblPhone.Location = new Point(62, 285);
            this.lblPhone.Margin = new Padding(2, 12, 0, 4);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone Number (optional)";

            this.txtPhone.BorderColor = Color.FromArgb(42, 45, 60);
            this.txtPhone.BorderRadius = 9;
            this.txtPhone.BorderThickness = 1;
            this.txtPhone.Cursor = Cursors.IBeam;
            this.txtPhone.FillColor = InputColor;
            this.txtPhone.Font = new Font("Segoe UI", 10);
            this.txtPhone.ForeColor = Color.White;
            this.txtPhone.HoverState.BorderColor = Green;
            this.txtPhone.Location = new Point(60, 312);
            this.txtPhone.Margin = new Padding(0);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderForeColor = Color.FromArgb(155, 160, 175);
            this.txtPhone.PlaceholderText = "Example: 01712345678";
            this.txtPhone.Size = new Size(440, 42);
            this.txtPhone.TabIndex = 2;

            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = Color.Transparent;
            this.lblPassword.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.White;
            this.lblPassword.Location = new Point(62, 366);
            this.lblPassword.Margin = new Padding(2, 12, 0, 4);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Password";

            this.passwordRow.BackColor = Color.Transparent;
            this.passwordRow.ColumnCount = 2;
            this.passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            this.passwordRow.Location = new Point(60, 393);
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
            this.txtPassword.PlaceholderText = "At least 8 characters";
            this.txtPassword.Size = new Size(342, 52);
            this.txtPassword.TabIndex = 3;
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

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = Color.Transparent;
            this.lblConfirmPassword.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = Color.White;
            this.lblConfirmPassword.Location = new Point(62, 457);
            this.lblConfirmPassword.Margin = new Padding(2, 12, 0, 4);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Text = "Confirm Password";

            this.txtConfirmPassword.BorderColor = Color.FromArgb(42, 45, 60);
            this.txtConfirmPassword.BorderRadius = 9;
            this.txtConfirmPassword.BorderThickness = 1;
            this.txtConfirmPassword.Cursor = Cursors.IBeam;
            this.txtConfirmPassword.FillColor = InputColor;
            this.txtConfirmPassword.Font = new Font("Segoe UI", 10);
            this.txtConfirmPassword.ForeColor = Color.White;
            this.txtConfirmPassword.HoverState.BorderColor = Green;
            this.txtConfirmPassword.Location = new Point(60, 484);
            this.txtConfirmPassword.Margin = new Padding(0);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PlaceholderForeColor = Color.FromArgb(155, 160, 175);
            this.txtConfirmPassword.PlaceholderText = "Type the password again";
            this.txtConfirmPassword.Size = new Size(440, 42);
            this.txtConfirmPassword.TabIndex = 4;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.lblStatus.BackColor = Color.Transparent;
            this.lblStatus.Font = new Font("Segoe UI", 8);
            this.lblStatus.ForeColor = Color.Silver;
            this.lblStatus.Location = new Point(60, 538);
            this.lblStatus.Margin = new Padding(0, 8, 0, 4);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(440, 26);
            this.lblStatus.Text = "Your administrator credentials will be securely stored.";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            this.btnCreate.BorderRadius = 10;
            this.btnCreate.Cursor = Cursors.Hand;
            this.btnCreate.FillColor = Color.FromArgb(20, 170, 90);
            this.btnCreate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnCreate.ForeColor = Color.White;
            this.btnCreate.HoverState.FillColor = Color.FromArgb(35, 200, 110);
            this.btnCreate.Location = new Point(60, 576);
            this.btnCreate.Margin = new Padding(0, 0, 0, 6);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new Size(440, 50);
            this.btnCreate.TabIndex = 5;
            this.btnCreate.Text = "CREATE ADMIN ACCOUNT";
            this.btnCreate.Click += new System.EventHandler(this.BtnCreate_Click);

            this.lblBottom.BackColor = Color.Transparent;
            this.lblBottom.Font = new Font("Segoe UI", 8);
            this.lblBottom.ForeColor = Color.Gray;
            this.lblBottom.Location = new Point(60, 632);
            this.lblBottom.Margin = new Padding(0);
            this.lblBottom.Name = "lblBottom";
            this.lblBottom.Size = new Size(440, 24);
            this.lblBottom.Text = "Already configured? Contact your system administrator.";
            this.lblBottom.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // AdminSetupForm
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Dark;
            this.ClientSize = new Size(1000, 700);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.leftPanel);
            this.DoubleBuffered = true;
            this.Font = new Font("Segoe UI", 10);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "AdminSetupForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SportsHub | Create Administrator Account";
            this.KeyDown += new KeyEventHandler(this.AdminSetupForm_KeyDown);

            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.logoRow.ResumeLayout(false);
            this.logoRow.PerformLayout();
            this.card1.ResumeLayout(false);
            this.circle1.ResumeLayout(false);
            this.card2.ResumeLayout(false);
            this.circle2.ResumeLayout(false);
            this.card3.ResumeLayout(false);
            this.circle3.ResumeLayout(false);
            this.passwordRow.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.flow.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Guna2Panel leftPanel;
        private FlowLayoutPanel logoRow;
        private Label lblLogo;
        private Label lblLogoHub;
        private Label lblTagline;
        private Label lblHeadingBrand;
        private Label lblIntro;
        private Panel progressLine;
        private Guna2Panel card1;
        private Label lblStep1Title;
        private Label lblStep1Desc;
        private Guna2Panel circle1;
        private Label lblStep1Num;
        private Guna2Panel card2;
        private Label lblStep2Title;
        private Label lblStep2Desc;
        private Guna2Panel circle2;
        private Label lblStep2Num;
        private Guna2Panel card3;
        private Label lblStep3Title;
        private Label lblStep3Desc;
        private Guna2Panel circle3;
        private Label lblStep3Num;
        private Label lblFooter;
        private FlowLayoutPanel flow;
        private Label lblHeading;
        private Label lblSubtitle;
        private Label lblName;
        private Guna2TextBox txtName;
        private Label lblEmail;
        private Guna2TextBox txtEmail;
        private Label lblPhone;
        private Guna2TextBox txtPhone;
        private Label lblPassword;
        private TableLayoutPanel passwordRow;
        private Guna2TextBox txtPassword;
        private Guna2Button btnShowPassword;
        private Label lblConfirmPassword;
        private Guna2TextBox txtConfirmPassword;
        private Label lblStatus;
        private Guna2Button btnCreate;
        private Label lblBottom;
    }
}
