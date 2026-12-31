using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace SportsHub.Forms.Auth
{
    partial class SignUpForm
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
            this.leftPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.logoRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblLogoHub = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblHeadingBrand = new System.Windows.Forms.Label();
            this.lblIntro = new System.Windows.Forms.Label();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.shopPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblShopName = new System.Windows.Forms.Label();
            this.txtShopName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblShopAddress = new System.Windows.Forms.Label();
            this.txtShopAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.passwordRow = new System.Windows.Forms.TableLayoutPanel();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnShowPassword = new Guna.UI2.WinForms.Guna2Button();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnCreate = new Guna.UI2.WinForms.Guna2Button();
            this.btnBack = new Guna.UI2.WinForms.Guna2Button();
            this.leftPanel.SuspendLayout();
            this.logoRow.SuspendLayout();
            this.flow.SuspendLayout();
            this.shopPanel.SuspendLayout();
            this.passwordRow.SuspendLayout();
            this.SuspendLayout();
            // 
            // leftPanel
            // 
            this.leftPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.leftPanel.Controls.Add(this.logoRow);
            this.leftPanel.Controls.Add(this.lblTagline);
            this.leftPanel.Controls.Add(this.lblHeadingBrand);
            this.leftPanel.Controls.Add(this.lblIntro);
            this.leftPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(140)))), ((int)(((byte)(82)))));
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new System.Drawing.Size(340, 720);
            this.leftPanel.TabIndex = 1;
            // 
            // logoRow
            // 
            this.logoRow.BackColor = System.Drawing.Color.Transparent;
            this.logoRow.Controls.Add(this.lblLogo);
            this.logoRow.Controls.Add(this.lblLogoHub);
            this.logoRow.Location = new System.Drawing.Point(30, 60);
            this.logoRow.Margin = new System.Windows.Forms.Padding(0);
            this.logoRow.Name = "logoRow";
            this.logoRow.Size = new System.Drawing.Size(300, 70);
            this.logoRow.TabIndex = 0;
            this.logoRow.WrapContents = false;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Margin = new System.Windows.Forms.Padding(0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(215, 67);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "SPORTS";
            // 
            // lblLogoHub
            // 
            this.lblLogoHub.AutoSize = true;
            this.lblLogoHub.BackColor = System.Drawing.Color.Transparent;
            this.lblLogoHub.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblLogoHub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(35)))));
            this.lblLogoHub.Location = new System.Drawing.Point(215, 0);
            this.lblLogoHub.Margin = new System.Windows.Forms.Padding(0);
            this.lblLogoHub.Name = "lblLogoHub";
            this.lblLogoHub.Size = new System.Drawing.Size(135, 67);
            this.lblLogoHub.TabIndex = 1;
            this.lblLogoHub.Text = "HUB";
            this.lblLogoHub.Click += new System.EventHandler(this.lblLogoHub_Click);
            // 
            // lblTagline
            // 
            this.lblTagline.AutoSize = true;
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(70)))), ((int)(((byte)(35)))));
            this.lblTagline.Location = new System.Drawing.Point(36, 125);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(250, 23);
            this.lblTagline.TabIndex = 1;
            this.lblTagline.Text = "YOUR SPORTS MARKETPLACE";
            // 
            // lblHeadingBrand
            // 
            this.lblHeadingBrand.AutoSize = true;
            this.lblHeadingBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblHeadingBrand.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeadingBrand.ForeColor = System.Drawing.Color.White;
            this.lblHeadingBrand.Location = new System.Drawing.Point(30, 240);
            this.lblHeadingBrand.Name = "lblHeadingBrand";
            this.lblHeadingBrand.Size = new System.Drawing.Size(275, 47);
            this.lblHeadingBrand.TabIndex = 2;
            this.lblHeadingBrand.Text = "Join SportsHub";
            // 
            // lblIntro
            // 
            this.lblIntro.AutoSize = true;
            this.lblIntro.BackColor = System.Drawing.Color.Transparent;
            this.lblIntro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIntro.ForeColor = System.Drawing.Color.White;
            this.lblIntro.Location = new System.Drawing.Point(34, 290);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new System.Drawing.Size(283, 69);
            this.lblIntro.TabIndex = 3;
            this.lblIntro.Text = "Customers can buy sports products.\nShop owners can sell their products\nafter admi" +
    "nistrator approval.";
            // 
            // flow
            // 
            this.flow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flow.AutoScroll = true;
            this.flow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(7)))), ((int)(((byte)(16)))));
            this.flow.Controls.Add(this.lblHeading);
            this.flow.Controls.Add(this.lblType);
            this.flow.Controls.Add(this.cmbType);
            this.flow.Controls.Add(this.lblName);
            this.flow.Controls.Add(this.txtName);
            this.flow.Controls.Add(this.lblEmail);
            this.flow.Controls.Add(this.txtEmail);
            this.flow.Controls.Add(this.lblPhone);
            this.flow.Controls.Add(this.txtPhone);
            this.flow.Controls.Add(this.shopPanel);
            this.flow.Controls.Add(this.lblPassword);
            this.flow.Controls.Add(this.passwordRow);
            this.flow.Controls.Add(this.lblConfirmPassword);
            this.flow.Controls.Add(this.txtConfirmPassword);
            this.flow.Controls.Add(this.lblStatus);
            this.flow.Controls.Add(this.btnCreate);
            this.flow.Controls.Add(this.btnBack);
            this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flow.Location = new System.Drawing.Point(340, 0);
            this.flow.Name = "flow";
            this.flow.Padding = new System.Windows.Forms.Padding(60, 24, 0, 10);
            this.flow.Size = new System.Drawing.Size(600, 720);
            this.flow.TabIndex = 0;
            this.flow.WrapContents = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(60, 24);
            this.lblHeading.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(273, 47);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Create Account";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.BackColor = System.Drawing.Color.Transparent;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblType.ForeColor = System.Drawing.Color.White;
            this.lblType.Location = new System.Drawing.Point(62, 82);
            this.lblType.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(104, 20);
            this.lblType.TabIndex = 1;
            this.lblType.Text = "Account Type";
            this.lblType.Click += new System.EventHandler(this.lblType_Click);
            // 
            // cmbType
            // 
            this.cmbType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbType.ForeColor = System.Drawing.Color.White;
            this.cmbType.Items.AddRange(new object[] {
            "Customer",
            "Shop Owner"});
            this.cmbType.Location = new System.Drawing.Point(60, 105);
            this.cmbType.Margin = new System.Windows.Forms.Padding(0);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(440, 31);
            this.cmbType.TabIndex = 2;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(62, 145);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(80, 20);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Full Name";
            // 
            // txtName
            // 
            this.txtName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtName.BorderRadius = 9;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.DefaultText = "";
            this.txtName.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.ForeColor = System.Drawing.Color.White;
            this.txtName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtName.Location = new System.Drawing.Point(60, 168);
            this.txtName.Margin = new System.Windows.Forms.Padding(0);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtName.PlaceholderText = "Enter your full name";
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(440, 40);
            this.txtName.TabIndex = 4;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Location = new System.Drawing.Point(62, 217);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(158, 20);
            this.lblEmail.TabIndex = 5;
            this.lblEmail.Text = "Email (your Login ID)";
            this.lblEmail.Click += new System.EventHandler(this.lblEmail_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtEmail.BorderRadius = 9;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtEmail.Location = new System.Drawing.Point(60, 240);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(0);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtEmail.PlaceholderText = "Enter your email address";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(440, 40);
            this.txtEmail.TabIndex = 6;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.White;
            this.lblPhone.Location = new System.Drawing.Point(62, 289);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(115, 20);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "Phone Number";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtPhone.BorderRadius = 9;
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.DefaultText = "";
            this.txtPhone.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.ForeColor = System.Drawing.Color.White;
            this.txtPhone.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtPhone.Location = new System.Drawing.Point(60, 312);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(0);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtPhone.PlaceholderText = "Example: 01712345678";
            this.txtPhone.SelectedText = "";
            this.txtPhone.Size = new System.Drawing.Size(440, 40);
            this.txtPhone.TabIndex = 8;
            // 
            // shopPanel
            // 
            this.shopPanel.AutoSize = true;
            this.shopPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.shopPanel.BackColor = System.Drawing.Color.Transparent;
            this.shopPanel.Controls.Add(this.lblShopName);
            this.shopPanel.Controls.Add(this.txtShopName);
            this.shopPanel.Controls.Add(this.lblShopAddress);
            this.shopPanel.Controls.Add(this.txtShopAddress);
            this.shopPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.shopPanel.Location = new System.Drawing.Point(60, 352);
            this.shopPanel.Margin = new System.Windows.Forms.Padding(0);
            this.shopPanel.Name = "shopPanel";
            this.shopPanel.Size = new System.Drawing.Size(440, 144);
            this.shopPanel.TabIndex = 9;
            this.shopPanel.Visible = false;
            this.shopPanel.WrapContents = false;
            // 
            // lblShopName
            // 
            this.lblShopName.AutoSize = true;
            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(2, 9);
            this.lblShopName.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(90, 20);
            this.lblShopName.TabIndex = 0;
            this.lblShopName.Text = "Shop Name";
            // 
            // txtShopName
            // 
            this.txtShopName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtShopName.BorderRadius = 9;
            this.txtShopName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtShopName.DefaultText = "";
            this.txtShopName.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtShopName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtShopName.ForeColor = System.Drawing.Color.White;
            this.txtShopName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtShopName.Location = new System.Drawing.Point(0, 32);
            this.txtShopName.Margin = new System.Windows.Forms.Padding(0);
            this.txtShopName.Name = "txtShopName";
            this.txtShopName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtShopName.PlaceholderText = "Enter your shop name";
            this.txtShopName.SelectedText = "";
            this.txtShopName.Size = new System.Drawing.Size(440, 40);
            this.txtShopName.TabIndex = 1;
            // 
            // lblShopAddress
            // 
            this.lblShopAddress.AutoSize = true;
            this.lblShopAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblShopAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblShopAddress.ForeColor = System.Drawing.Color.White;
            this.lblShopAddress.Location = new System.Drawing.Point(2, 81);
            this.lblShopAddress.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblShopAddress.Name = "lblShopAddress";
            this.lblShopAddress.Size = new System.Drawing.Size(105, 20);
            this.lblShopAddress.TabIndex = 2;
            this.lblShopAddress.Text = "Shop Address";
            // 
            // txtShopAddress
            // 
            this.txtShopAddress.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtShopAddress.BorderRadius = 9;
            this.txtShopAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtShopAddress.DefaultText = "";
            this.txtShopAddress.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtShopAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtShopAddress.ForeColor = System.Drawing.Color.White;
            this.txtShopAddress.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtShopAddress.Location = new System.Drawing.Point(0, 104);
            this.txtShopAddress.Margin = new System.Windows.Forms.Padding(0);
            this.txtShopAddress.Name = "txtShopAddress";
            this.txtShopAddress.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtShopAddress.PlaceholderText = "Example: Mirpur, Dhaka";
            this.txtShopAddress.SelectedText = "";
            this.txtShopAddress.Size = new System.Drawing.Size(440, 40);
            this.txtShopAddress.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.White;
            this.lblPassword.Location = new System.Drawing.Point(62, 505);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(76, 20);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Password";
            // 
            // passwordRow
            // 
            this.passwordRow.BackColor = System.Drawing.Color.Transparent;
            this.passwordRow.ColumnCount = 2;
            this.passwordRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.passwordRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.passwordRow.Controls.Add(this.txtPassword, 0, 0);
            this.passwordRow.Controls.Add(this.btnShowPassword, 1, 0);
            this.passwordRow.Location = new System.Drawing.Point(60, 528);
            this.passwordRow.Margin = new System.Windows.Forms.Padding(0);
            this.passwordRow.Name = "passwordRow";
            this.passwordRow.RowCount = 1;
            this.passwordRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.passwordRow.Size = new System.Drawing.Size(440, 50);
            this.passwordRow.TabIndex = 11;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtPassword.BorderRadius = 9;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtPassword.Location = new System.Drawing.Point(0, 0);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtPassword.PlaceholderText = "At least 8 characters";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(342, 50);
            this.txtPassword.TabIndex = 0;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // btnShowPassword
            // 
            this.btnShowPassword.BorderRadius = 8;
            this.btnShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShowPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(34)))), ((int)(((byte)(48)))));
            this.btnShowPassword.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.btnShowPassword.Location = new System.Drawing.Point(350, 0);
            this.btnShowPassword.Margin = new System.Windows.Forms.Padding(0);
            this.btnShowPassword.Name = "btnShowPassword";
            this.btnShowPassword.Size = new System.Drawing.Size(90, 50);
            this.btnShowPassword.TabIndex = 1;
            this.btnShowPassword.TabStop = false;
            this.btnShowPassword.Text = "SHOW";
            this.btnShowPassword.Click += new System.EventHandler(this.btnShowPassword_Click);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.White;
            this.lblConfirmPassword.Location = new System.Drawing.Point(62, 587);
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(2, 9, 0, 3);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(137, 20);
            this.lblConfirmPassword.TabIndex = 12;
            this.lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.txtConfirmPassword.BorderRadius = 9;
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(24)))), ((int)(((byte)(37)))));
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(60, 610);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(0);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(160)))), ((int)(((byte)(175)))));
            this.txtConfirmPassword.PlaceholderText = "Type the password again";
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Size = new System.Drawing.Size(440, 40);
            this.txtConfirmPassword.TabIndex = 13;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.Silver;
            this.lblStatus.Location = new System.Drawing.Point(60, 656);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(440, 40);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCreate
            // 
            this.btnCreate.BorderRadius = 10;
            this.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(170)))), ((int)(((byte)(90)))));
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(200)))), ((int)(((byte)(110)))));
            this.btnCreate.Location = new System.Drawing.Point(60, 698);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(0);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(440, 48);
            this.btnCreate.TabIndex = 15;
            this.btnCreate.Text = "CREATE ACCOUNT";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnBack
            // 
            this.btnBack.BorderRadius = 10;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(34)))), ((int)(((byte)(48)))));
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.btnBack.Location = new System.Drawing.Point(60, 754);
            this.btnBack.Margin = new System.Windows.Forms.Padding(0, 8, 0, 10);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(440, 40);
            this.btnBack.TabIndex = 16;
            this.btnBack.Text = "BACK TO LOGIN";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // SignUpForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(7)))), ((int)(((byte)(16)))));
            this.ClientSize = new System.Drawing.Size(940, 720);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.leftPanel);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SignUpForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SportsHub | Sign Up";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SignUpForm_KeyDown);
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.logoRow.ResumeLayout(false);
            this.logoRow.PerformLayout();
            this.flow.ResumeLayout(false);
            this.flow.PerformLayout();
            this.shopPanel.ResumeLayout(false);
            this.shopPanel.PerformLayout();
            this.passwordRow.ResumeLayout(false);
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
        private FlowLayoutPanel flow;
        private Label lblHeading;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblName;
        private Guna2TextBox txtName;
        private Label lblEmail;
        private Guna2TextBox txtEmail;
        private Label lblPhone;
        private Guna2TextBox txtPhone;
        private FlowLayoutPanel shopPanel;
        private Label lblShopName;
        private Guna2TextBox txtShopName;
        private Label lblShopAddress;
        private Guna2TextBox txtShopAddress;
        private Label lblPassword;
        private TableLayoutPanel passwordRow;
        private Guna2TextBox txtPassword;
        private Guna2Button btnShowPassword;
        private Label lblConfirmPassword;
        private Guna2TextBox txtConfirmPassword;
        private Label lblStatus;
        private Guna2Button btnCreate;
        private Guna2Button btnBack;
    }
}
