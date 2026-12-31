using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SportsHub.Forms.Customer
{
    partial class CustomerHomeForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnPrintInvoice = new System.Windows.Forms.Button();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblCategoryFilter = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblMinPrice = new System.Windows.Forms.Label();
            this.cmbMinPrice = new System.Windows.Forms.ComboBox();
            this.lblMaxPrice = new System.Windows.Forms.Label();
            this.cmbMaxPrice = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblSort = new System.Windows.Forms.Label();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.chkDiscountOnly = new System.Windows.Forms.CheckBox();
            this.split = new System.Windows.Forms.SplitContainer();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblProducts = new System.Windows.Forms.Label();
            this.cartTabs = new System.Windows.Forms.TabControl();
            this.tabCart = new System.Windows.Forms.TabPage();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.lblCart = new System.Windows.Forms.Label();
            this.cartFooter = new System.Windows.Forms.Panel();
            this.lblCartTotal = new System.Windows.Forms.Label();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.cmbDeliveryMethod = new System.Windows.Forms.ComboBox();
            this.txtDeliveryAddress = new System.Windows.Forms.TextBox();
            this.btnQtyMinus = new System.Windows.Forms.Button();
            this.btnQtyPlus = new System.Windows.Forms.Button();
            this.btnRemoveFromCart = new System.Windows.Forms.Button();
            this.tabMyOrders = new System.Windows.Forms.TabPage();
            this.dgvMyOrders = new System.Windows.Forms.DataGridView();
            this.lblMyOrders = new System.Windows.Forms.Label();
            this.tabReviews = new System.Windows.Forms.TabPage();
            this.tabRecommended = new System.Windows.Forms.TabPage();
            this.dgvRecommended = new System.Windows.Forms.DataGridView();
            this.lblRecommended = new System.Windows.Forms.Label();
            this.recPanel = new System.Windows.Forms.Panel();
            this.btnAddRecommended = new System.Windows.Forms.Button();
            this.dgvMyReviews = new System.Windows.Forms.DataGridView();
            this.reviewBar = new System.Windows.Forms.Panel();
            this.lblReviewProduct = new System.Windows.Forms.Label();
            this.cmbReviewProduct = new System.Windows.Forms.ComboBox();
            this.lblRating = new System.Windows.Forms.Label();
            this.numRating = new System.Windows.Forms.NumericUpDown();
            this.lblReviewComment = new System.Windows.Forms.Label();
            this.txtReviewComment = new System.Windows.Forms.TextBox();
            this.btnSubmitReview = new System.Windows.Forms.Button();
            this.topBar.SuspendLayout();
            this.filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.cartTabs.SuspendLayout();
            this.tabCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.cartFooter.SuspendLayout();
            this.tabMyOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOrders)).BeginInit();
            this.tabReviews.SuspendLayout();
            this.tabRecommended.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommended)).BeginInit();
            this.recPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyReviews)).BeginInit();
            this.reviewBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRating)).BeginInit();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(140)))), ((int)(((byte)(82)))));
            this.topBar.Controls.Add(this.lblUser);
            this.topBar.Controls.Add(this.btnLogout);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.topBar.Size = new System.Drawing.Size(1120, 60);
            this.topBar.TabIndex = 2;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(16, 17);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(220, 30);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "Welcome, Customer";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(45)))), ((int)(((byte)(28)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1005, 14);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(95, 32);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // filterPanel
            // 
            this.filterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.filterPanel.Controls.Add(this.lblSearch);
            this.filterPanel.Controls.Add(this.txtSearch);
            this.filterPanel.Controls.Add(this.lblCategoryFilter);
            this.filterPanel.Controls.Add(this.cmbCategory);
            this.filterPanel.Controls.Add(this.lblMinPrice);
            this.filterPanel.Controls.Add(this.cmbMinPrice);
            this.filterPanel.Controls.Add(this.lblMaxPrice);
            this.filterPanel.Controls.Add(this.cmbMaxPrice);
            this.filterPanel.Controls.Add(this.btnSearch);
            this.filterPanel.Controls.Add(this.lblSort);
            this.filterPanel.Controls.Add(this.cmbSort);
            this.filterPanel.Controls.Add(this.chkDiscountOnly);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterPanel.Location = new System.Drawing.Point(0, 60);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Padding = new System.Windows.Forms.Padding(12);
            this.filterPanel.Size = new System.Drawing.Size(1120, 88);
            this.filterPanel.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.ForeColor = System.Drawing.Color.Silver;
            this.lblSearch.Location = new System.Drawing.Point(14, 19);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(60, 21);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(68, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(210, 29);
            this.txtSearch.TabIndex = 1;
            // 
            // lblCategoryFilter
            // 
            this.lblCategoryFilter.AutoSize = true;
            this.lblCategoryFilter.ForeColor = System.Drawing.Color.Silver;
            this.lblCategoryFilter.Location = new System.Drawing.Point(292, 19);
            this.lblCategoryFilter.Name = "lblCategoryFilter";
            this.lblCategoryFilter.Size = new System.Drawing.Size(76, 21);
            this.lblCategoryFilter.TabIndex = 2;
            this.lblCategoryFilter.Text = "Category:";
            this.lblCategoryFilter.Click += new System.EventHandler(this.lblCategoryFilter_Click);
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(360, 15);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(170, 29);
            this.cmbCategory.TabIndex = 3;
            // 
            // lblMinPrice
            // 
            this.lblMinPrice.AutoSize = true;
            this.lblMinPrice.ForeColor = System.Drawing.Color.Silver;
            this.lblMinPrice.Location = new System.Drawing.Point(544, 19);
            this.lblMinPrice.Name = "lblMinPrice";
            this.lblMinPrice.Size = new System.Drawing.Size(40, 21);
            this.lblMinPrice.TabIndex = 4;
            this.lblMinPrice.Text = "Min:";
            // 
            // cmbMinPrice
            // 
            this.cmbMinPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMinPrice.Items.AddRange(new object[] {
            "Min Price",
            0,
            500,
            1000,
            2000});
            this.cmbMinPrice.Location = new System.Drawing.Point(580, 15);
            this.cmbMinPrice.Name = "cmbMinPrice";
            this.cmbMinPrice.Size = new System.Drawing.Size(110, 29);
            this.cmbMinPrice.TabIndex = 5;
            // 
            // lblMaxPrice
            // 
            this.lblMaxPrice.AutoSize = true;
            this.lblMaxPrice.ForeColor = System.Drawing.Color.Silver;
            this.lblMaxPrice.Location = new System.Drawing.Point(704, 19);
            this.lblMaxPrice.Name = "lblMaxPrice";
            this.lblMaxPrice.Size = new System.Drawing.Size(42, 21);
            this.lblMaxPrice.TabIndex = 6;
            this.lblMaxPrice.Text = "Max:";
            // 
            // cmbMaxPrice
            // 
            this.cmbMaxPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaxPrice.Items.AddRange(new object[] {
            "Max Price",
            1000,
            2000,
            3500,
            10000});
            this.cmbMaxPrice.Location = new System.Drawing.Point(740, 15);
            this.cmbMaxPrice.Name = "cmbMaxPrice";
            this.cmbMaxPrice.Size = new System.Drawing.Size(110, 29);
            this.cmbMaxPrice.TabIndex = 7;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.Black;
            this.btnSearch.Location = new System.Drawing.Point(970, 14);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(130, 28);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search / Filter";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.ForeColor = System.Drawing.Color.Silver;
            this.lblSort.Location = new System.Drawing.Point(14, 60);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(40, 21);
            this.lblSort.TabIndex = 9;
            this.lblSort.Text = "Sort:";
            // 
            // cmbSort
            // 
            this.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSort.FormattingEnabled = true;
            this.cmbSort.Items.AddRange(new object[] {
            "Featured",
            "Price: Low to High",
            "Price: High to Low",
            "Name A-Z",
            "Biggest Discount",
            "Top Rated"});
            this.cmbSort.Location = new System.Drawing.Point(58, 56);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.SelectedIndex = 0;
            this.cmbSort.Size = new System.Drawing.Size(200, 29);
            this.cmbSort.TabIndex = 10;
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.cmbSort_SelectedIndexChanged);
            // 
            // chkDiscountOnly
            // 
            this.chkDiscountOnly.AutoSize = true;
            this.chkDiscountOnly.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkDiscountOnly.ForeColor = System.Drawing.Color.White;
            this.chkDiscountOnly.Location = new System.Drawing.Point(274, 59);
            this.chkDiscountOnly.Name = "chkDiscountOnly";
            this.chkDiscountOnly.Size = new System.Drawing.Size(118, 25);
            this.chkDiscountOnly.TabIndex = 11;
            this.chkDiscountOnly.Text = "Discount only";
            this.chkDiscountOnly.UseVisualStyleBackColor = true;
            this.chkDiscountOnly.CheckedChanged += new System.EventHandler(this.chkDiscountOnly_CheckedChanged);
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 116);
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            this.split.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.split.Panel1.Controls.Add(this.dgvProducts);
            this.split.Panel1.Controls.Add(this.lblProducts);
            // 
            // split.Panel2
            // 
            this.split.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.split.Panel2.Controls.Add(this.cartTabs);
            this.split.Size = new System.Drawing.Size(1120, 604);
            this.split.SplitterDistance = 340;
            this.split.TabIndex = 0;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProducts.ColumnHeadersHeight = 30;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvProducts.Location = new System.Drawing.Point(0, 30);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 28;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1120, 310);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            // 
            // lblProducts
            // 
            this.lblProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.lblProducts.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProducts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblProducts.Location = new System.Drawing.Point(0, 0);
            this.lblProducts.Name = "lblProducts";
            this.lblProducts.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblProducts.Size = new System.Drawing.Size(1120, 30);
            this.lblProducts.TabIndex = 1;
            this.lblProducts.Text = "Available Products";
            this.lblProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cartTabs
            // 
            this.cartTabs.Controls.Add(this.tabCart);
            this.cartTabs.Controls.Add(this.tabMyOrders);
            this.cartTabs.Controls.Add(this.tabReviews);
            this.cartTabs.Controls.Add(this.tabRecommended);
            this.cartTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cartTabs.Location = new System.Drawing.Point(0, 0);
            this.cartTabs.Name = "cartTabs";
            this.cartTabs.SelectedIndex = 0;
            this.cartTabs.Size = new System.Drawing.Size(1120, 260);
            this.cartTabs.TabIndex = 0;
            // 
            // tabCart
            // 
            this.tabCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabCart.Controls.Add(this.dgvCart);
            this.tabCart.Controls.Add(this.lblCart);
            this.tabCart.Controls.Add(this.cartFooter);
            this.tabCart.Location = new System.Drawing.Point(4, 30);
            this.tabCart.Name = "tabCart";
            this.tabCart.Padding = new System.Windows.Forms.Padding(8);
            this.tabCart.Size = new System.Drawing.Size(1112, 226);
            this.tabCart.TabIndex = 0;
            this.tabCart.Text = "Shopping Cart";
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.AllowUserToResizeRows = false;
            this.dgvCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCart.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            this.dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCart.ColumnHeadersHeight = 28;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvCart.Location = new System.Drawing.Point(8, 36);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.RowTemplate.Height = 26;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(1096, 136);
            this.dgvCart.TabIndex = 0;
            // 
            // lblCart
            // 
            this.lblCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.lblCart.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblCart.Location = new System.Drawing.Point(8, 8);
            this.lblCart.Name = "lblCart";
            this.lblCart.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblCart.Size = new System.Drawing.Size(1096, 28);
            this.lblCart.TabIndex = 1;
            this.lblCart.Text = "Items in Your Cart";
            this.lblCart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cartFooter
            // 
            this.cartFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.cartFooter.Controls.Add(this.lblCartTotal);
            this.cartFooter.Controls.Add(this.btnAddToCart);
            this.cartFooter.Controls.Add(this.btnCheckout);
            this.cartFooter.Controls.Add(this.lblDelivery);
            this.cartFooter.Controls.Add(this.cmbDeliveryMethod);
            this.cartFooter.Controls.Add(this.txtDeliveryAddress);
            this.cartFooter.Controls.Add(this.btnQtyMinus);
            this.cartFooter.Controls.Add(this.btnQtyPlus);
            this.cartFooter.Controls.Add(this.btnRemoveFromCart);
            this.cartFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cartFooter.Location = new System.Drawing.Point(8, 172);
            this.cartFooter.Name = "cartFooter";
            this.cartFooter.Size = new System.Drawing.Size(1096, 46);
            this.cartFooter.TabIndex = 2;
            // 
            // lblCartTotal
            // 
            this.lblCartTotal.AutoSize = true;
            this.lblCartTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCartTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblCartTotal.Location = new System.Drawing.Point(14, 12);
            this.lblCartTotal.Name = "lblCartTotal";
            this.lblCartTotal.Size = new System.Drawing.Size(144, 25);
            this.lblCartTotal.TabIndex = 0;
            this.lblCartTotal.Text = "Total: 0.00 BDT";
            // 
            // lblDelivery
            // 
            this.lblDelivery.AutoSize = true;
            this.lblDelivery.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDelivery.ForeColor = System.Drawing.Color.White;
            this.lblDelivery.Location = new System.Drawing.Point(166, 15);
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.Size = new System.Drawing.Size(62, 17);
            this.lblDelivery.TabIndex = 3;
            this.lblDelivery.Text = "Delivery:";
            // 
            // cmbDeliveryMethod
            // 
            this.cmbDeliveryMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeliveryMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDeliveryMethod.FormattingEnabled = true;
            this.cmbDeliveryMethod.Items.AddRange(new object[] {
            "HomeDelivery",
            "Pickup"});
            this.cmbDeliveryMethod.Location = new System.Drawing.Point(232, 11);
            this.cmbDeliveryMethod.Name = "cmbDeliveryMethod";
            this.cmbDeliveryMethod.SelectedIndex = 0;
            this.cmbDeliveryMethod.Size = new System.Drawing.Size(130, 29);
            this.cmbDeliveryMethod.TabIndex = 4;
            // 
            // txtDeliveryAddress
            // 
            this.txtDeliveryAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtDeliveryAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeliveryAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDeliveryAddress.ForeColor = System.Drawing.Color.White;
            this.txtDeliveryAddress.Location = new System.Drawing.Point(370, 11);
            this.txtDeliveryAddress.Name = "txtDeliveryAddress";
            this.txtDeliveryAddress.Size = new System.Drawing.Size(190, 29);
            this.txtDeliveryAddress.TabIndex = 5;
            // 
            // btnQtyMinus
            // 
            this.btnQtyMinus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(98)))));
            this.btnQtyMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQtyMinus.ForeColor = System.Drawing.Color.White;
            this.btnQtyMinus.Location = new System.Drawing.Point(568, 7);
            this.btnQtyMinus.Name = "btnQtyMinus";
            this.btnQtyMinus.Size = new System.Drawing.Size(38, 32);
            this.btnQtyMinus.TabIndex = 6;
            this.btnQtyMinus.Text = "-";
            this.btnQtyMinus.UseVisualStyleBackColor = false;
            this.btnQtyMinus.Click += new System.EventHandler(this.btnQtyMinus_Click);
            // 
            // btnQtyPlus
            // 
            this.btnQtyPlus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnQtyPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQtyPlus.ForeColor = System.Drawing.Color.Black;
            this.btnQtyPlus.Location = new System.Drawing.Point(614, 7);
            this.btnQtyPlus.Name = "btnQtyPlus";
            this.btnQtyPlus.Size = new System.Drawing.Size(38, 32);
            this.btnQtyPlus.TabIndex = 7;
            this.btnQtyPlus.Text = "+";
            this.btnQtyPlus.UseVisualStyleBackColor = false;
            this.btnQtyPlus.Click += new System.EventHandler(this.btnQtyPlus_Click);
            // 
            // btnRemoveFromCart
            // 
            this.btnRemoveFromCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.btnRemoveFromCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveFromCart.ForeColor = System.Drawing.Color.White;
            this.btnRemoveFromCart.Location = new System.Drawing.Point(660, 7);
            this.btnRemoveFromCart.Name = "btnRemoveFromCart";
            this.btnRemoveFromCart.Size = new System.Drawing.Size(110, 32);
            this.btnRemoveFromCart.TabIndex = 8;
            this.btnRemoveFromCart.Text = "Remove";
            this.btnRemoveFromCart.UseVisualStyleBackColor = false;
            this.btnRemoveFromCart.Click += new System.EventHandler(this.btnRemoveFromCart_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(123)))), ((int)(((byte)(160)))));
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(773, 7);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(165, 32);
            this.btnAddToCart.TabIndex = 1;
            this.btnAddToCart.Text = "Add Selected to Cart";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.ForeColor = System.Drawing.Color.Black;
            this.btnCheckout.Location = new System.Drawing.Point(946, 7);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(130, 32);
            this.btnCheckout.TabIndex = 2;
            this.btnCheckout.Text = "Checkout";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // tabMyOrders
            // 
            this.tabMyOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabMyOrders.Controls.Add(this.dgvMyOrders);
            this.tabMyOrders.Controls.Add(this.lblMyOrders);
            this.tabMyOrders.Location = new System.Drawing.Point(4, 25);
            this.tabMyOrders.Name = "tabMyOrders";
            this.tabMyOrders.Padding = new System.Windows.Forms.Padding(8);
            this.tabMyOrders.Size = new System.Drawing.Size(1112, 231);
            this.tabMyOrders.TabIndex = 1;
            this.tabMyOrders.Text = "My Orders";
            // 
            // dgvMyOrders
            // 
            this.dgvMyOrders.AllowUserToAddRows = false;
            this.dgvMyOrders.AllowUserToDeleteRows = false;
            this.dgvMyOrders.AllowUserToResizeRows = false;
            this.dgvMyOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvMyOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            this.dgvMyOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMyOrders.ColumnHeadersHeight = 28;
            this.dgvMyOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMyOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMyOrders.EnableHeadersVisualStyles = false;
            this.dgvMyOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvMyOrders.Location = new System.Drawing.Point(8, 36);
            this.dgvMyOrders.Name = "dgvMyOrders";
            this.dgvMyOrders.ReadOnly = true;
            this.dgvMyOrders.RowHeadersVisible = false;
            this.dgvMyOrders.RowHeadersWidth = 51;
            this.dgvMyOrders.RowTemplate.Height = 26;
            this.dgvMyOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyOrders.Size = new System.Drawing.Size(1096, 187);
            this.dgvMyOrders.TabIndex = 0;
            // 
            // lblMyOrders
            // 
            this.lblMyOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.lblMyOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMyOrders.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMyOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblMyOrders.Location = new System.Drawing.Point(8, 8);
            this.lblMyOrders.Name = "lblMyOrders";
            this.lblMyOrders.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblMyOrders.Size = new System.Drawing.Size(1096, 28);
            this.lblMyOrders.TabIndex = 1;
            this.lblMyOrders.Text = "Order History (including per-shop delivery status)";
            this.lblMyOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabReviews
            // 
            this.tabReviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabReviews.Controls.Add(this.dgvMyReviews);
            this.tabReviews.Controls.Add(this.reviewBar);
            this.tabReviews.Location = new System.Drawing.Point(4, 25);
            this.tabReviews.Name = "tabReviews";
            this.tabReviews.Padding = new System.Windows.Forms.Padding(8);
            this.tabReviews.Size = new System.Drawing.Size(1112, 231);
            this.tabReviews.TabIndex = 2;
            this.tabReviews.Text = "My Reviews";
            // 
            // dgvMyReviews
            // 
            this.dgvMyReviews.AllowUserToAddRows = false;
            this.dgvMyReviews.AllowUserToDeleteRows = false;
            this.dgvMyReviews.AllowUserToResizeRows = false;
            this.dgvMyReviews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyReviews.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvMyReviews.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            this.dgvMyReviews.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvMyReviews.ColumnHeadersHeight = 28;
            this.dgvMyReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMyReviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMyReviews.EnableHeadersVisualStyles = false;
            this.dgvMyReviews.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvMyReviews.Location = new System.Drawing.Point(8, 70);
            this.dgvMyReviews.Name = "dgvMyReviews";
            this.dgvMyReviews.ReadOnly = true;
            this.dgvMyReviews.RowHeadersVisible = false;
            this.dgvMyReviews.RowHeadersWidth = 51;
            this.dgvMyReviews.RowTemplate.Height = 26;
            this.dgvMyReviews.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyReviews.Size = new System.Drawing.Size(1096, 153);
            this.dgvMyReviews.TabIndex = 0;
            // 
            // tabRecommended
            // 
            this.tabRecommended.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabRecommended.Controls.Add(this.dgvRecommended);
            this.tabRecommended.Controls.Add(this.recPanel);
            this.tabRecommended.Controls.Add(this.lblRecommended);
            this.tabRecommended.Location = new System.Drawing.Point(4, 25);
            this.tabRecommended.Name = "tabRecommended";
            this.tabRecommended.Padding = new System.Windows.Forms.Padding(8);
            this.tabRecommended.Size = new System.Drawing.Size(1112, 231);
            this.tabRecommended.TabIndex = 3;
            this.tabRecommended.Text = "Recommended";
            // 
            // dgvRecommended
            // 
            this.dgvRecommended.AllowUserToAddRows = false;
            this.dgvRecommended.AllowUserToDeleteRows = false;
            this.dgvRecommended.AllowUserToResizeRows = false;
            this.dgvRecommended.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecommended.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvRecommended.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecommended.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvRecommended.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            this.dgvRecommended.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvRecommended.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRecommended.ColumnHeadersHeight = 28;
            this.dgvRecommended.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecommended.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecommended.EnableHeadersVisualStyles = false;
            this.dgvRecommended.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvRecommended.Location = new System.Drawing.Point(8, 36);
            this.dgvRecommended.Name = "dgvRecommended";
            this.dgvRecommended.ReadOnly = true;
            this.dgvRecommended.RowHeadersVisible = false;
            this.dgvRecommended.RowHeadersWidth = 51;
            this.dgvRecommended.RowTemplate.Height = 26;
            this.dgvRecommended.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecommended.Size = new System.Drawing.Size(1096, 143);
            this.dgvRecommended.TabIndex = 0;
            this.dgvRecommended.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecommended_CellClick);
            // 
            // lblRecommended
            // 
            this.lblRecommended.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.lblRecommended.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecommended.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecommended.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblRecommended.Location = new System.Drawing.Point(8, 8);
            this.lblRecommended.Name = "lblRecommended";
            this.lblRecommended.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblRecommended.Size = new System.Drawing.Size(1096, 28);
            this.lblRecommended.TabIndex = 1;
            this.lblRecommended.Text = "Picked for you - categories you bought, plus top deals";
            this.lblRecommended.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // recPanel
            // 
            this.recPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.recPanel.Controls.Add(this.btnAddRecommended);
            this.recPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.recPanel.Location = new System.Drawing.Point(8, 179);
            this.recPanel.Name = "recPanel";
            this.recPanel.Size = new System.Drawing.Size(1096, 44);
            this.recPanel.TabIndex = 2;
            // 
            // btnAddRecommended
            // 
            this.btnAddRecommended.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAddRecommended.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(123)))), ((int)(((byte)(160)))));
            this.btnAddRecommended.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddRecommended.ForeColor = System.Drawing.Color.White;
            this.btnAddRecommended.Location = new System.Drawing.Point(946, 6);
            this.btnAddRecommended.Name = "btnAddRecommended";
            this.btnAddRecommended.Size = new System.Drawing.Size(140, 32);
            this.btnAddRecommended.TabIndex = 0;
            this.btnAddRecommended.Text = "Add Selected to Cart";
            this.btnAddRecommended.UseVisualStyleBackColor = false;
            this.btnAddRecommended.Click += new System.EventHandler(this.btnAddRecommended_Click);
            // 
            // reviewBar
            // 
            this.reviewBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.reviewBar.Controls.Add(this.lblReviewProduct);
            this.reviewBar.Controls.Add(this.cmbReviewProduct);
            this.reviewBar.Controls.Add(this.lblRating);
            this.reviewBar.Controls.Add(this.numRating);
            this.reviewBar.Controls.Add(this.lblReviewComment);
            this.reviewBar.Controls.Add(this.txtReviewComment);
            this.reviewBar.Controls.Add(this.btnSubmitReview);
            this.reviewBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.reviewBar.Location = new System.Drawing.Point(8, 8);
            this.reviewBar.Name = "reviewBar";
            this.reviewBar.Size = new System.Drawing.Size(1096, 62);
            this.reviewBar.TabIndex = 1;
            // 
            // lblReviewProduct
            // 
            this.lblReviewProduct.AutoSize = true;
            this.lblReviewProduct.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReviewProduct.ForeColor = System.Drawing.Color.Silver;
            this.lblReviewProduct.Location = new System.Drawing.Point(14, 6);
            this.lblReviewProduct.Name = "lblReviewProduct";
            this.lblReviewProduct.Size = new System.Drawing.Size(64, 20);
            this.lblReviewProduct.TabIndex = 0;
            this.lblReviewProduct.Text = "Product";
            // 
            // cmbReviewProduct
            // 
            this.cmbReviewProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReviewProduct.Location = new System.Drawing.Point(14, 28);
            this.cmbReviewProduct.Name = "cmbReviewProduct";
            this.cmbReviewProduct.Size = new System.Drawing.Size(240, 29);
            this.cmbReviewProduct.TabIndex = 1;
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRating.ForeColor = System.Drawing.Color.Silver;
            this.lblRating.Location = new System.Drawing.Point(268, 6);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(95, 20);
            this.lblRating.TabIndex = 2;
            this.lblRating.Text = "Rating (1-5)";
            // 
            // numRating
            // 
            this.numRating.Location = new System.Drawing.Point(268, 26);
            this.numRating.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numRating.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRating.Name = "numRating";
            this.numRating.Size = new System.Drawing.Size(70, 29);
            this.numRating.TabIndex = 3;
            this.numRating.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblReviewComment
            // 
            this.lblReviewComment.AutoSize = true;
            this.lblReviewComment.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReviewComment.ForeColor = System.Drawing.Color.Silver;
            this.lblReviewComment.Location = new System.Drawing.Point(352, 6);
            this.lblReviewComment.Name = "lblReviewComment";
            this.lblReviewComment.Size = new System.Drawing.Size(78, 20);
            this.lblReviewComment.TabIndex = 4;
            this.lblReviewComment.Text = "Comment";
            // 
            // txtReviewComment
            // 
            this.txtReviewComment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtReviewComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReviewComment.ForeColor = System.Drawing.Color.White;
            this.txtReviewComment.Location = new System.Drawing.Point(352, 26);
            this.txtReviewComment.Name = "txtReviewComment";
            this.txtReviewComment.Size = new System.Drawing.Size(560, 29);
            this.txtReviewComment.TabIndex = 5;
            // 
            // btnSubmitReview
            // 
            this.btnSubmitReview.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSubmitReview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnSubmitReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitReview.ForeColor = System.Drawing.Color.Black;
            this.btnSubmitReview.Location = new System.Drawing.Point(946, 24);
            this.btnSubmitReview.Name = "btnSubmitReview";
            this.btnSubmitReview.Size = new System.Drawing.Size(130, 30);
            this.btnSubmitReview.TabIndex = 6;
            this.btnSubmitReview.Text = "Submit Review";
            this.btnSubmitReview.UseVisualStyleBackColor = false;
            this.btnSubmitReview.Click += new System.EventHandler(this.btnSubmitReview_Click);
            // 
            // CustomerHomeForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.Controls.Add(this.btnPrintInvoice);
            this.Controls.Add(this.split);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.topBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1020, 620);
            this.Name = "CustomerHomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SportsHub | Customer Home";
            this.Load += new System.EventHandler(this.CustomerHomeForm_Load);
            // 
            // btnPrintInvoice
            // 
            this.btnPrintInvoice.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPrintInvoice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(123)))), ((int)(((byte)(160)))));
            this.btnPrintInvoice.Enabled = false;
            this.btnPrintInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintInvoice.ForeColor = System.Drawing.Color.White;
            this.btnPrintInvoice.Location = new System.Drawing.Point(985, 652);
            this.btnPrintInvoice.Name = "btnPrintInvoice";
            this.btnPrintInvoice.Size = new System.Drawing.Size(120, 32);
            this.btnPrintInvoice.TabIndex = 99;
            this.btnPrintInvoice.Text = "Print Invoice";
            this.btnPrintInvoice.UseVisualStyleBackColor = false;
            this.btnPrintInvoice.Click += new System.EventHandler(this.btnPrintInvoice_Click);
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.cartTabs.ResumeLayout(false);
            this.tabCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.cartFooter.ResumeLayout(false);
            this.cartFooter.PerformLayout();
            this.tabMyOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyOrders)).EndInit();
            this.tabReviews.ResumeLayout(false);
            this.recPanel.ResumeLayout(false);
            this.tabRecommended.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecommended)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyReviews)).EndInit();
            this.reviewBar.ResumeLayout(false);
            this.reviewBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRating)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel topBar;
        private Label lblUser;
        private Button btnLogout;
        private Button btnPrintInvoice;
        private Panel filterPanel;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblCategoryFilter;
        private ComboBox cmbCategory;
        private Label lblMinPrice;
        private ComboBox cmbMinPrice;
        private Label lblMaxPrice;
        private ComboBox cmbMaxPrice;
        private Button btnSearch;
        private Label lblSort;
        private ComboBox cmbSort;
        private CheckBox chkDiscountOnly;
        private SplitContainer split;
        private Label lblProducts;
        private DataGridView dgvProducts;
        private TabControl cartTabs;
        private TabPage tabCart;
        private Label lblCart;
        private DataGridView dgvCart;
        private Panel cartFooter;
        private Label lblCartTotal;
        private Button btnAddToCart;
        private Button btnCheckout;
        private Label lblDelivery;
        private ComboBox cmbDeliveryMethod;
        private TextBox txtDeliveryAddress;
        private Button btnQtyMinus;
        private Button btnQtyPlus;
        private Button btnRemoveFromCart;
        private TabPage tabMyOrders;
        private Label lblMyOrders;
        private DataGridView dgvMyOrders;
        private TabPage tabReviews;
        private TabPage tabRecommended;
        private DataGridView dgvRecommended;
        private Label lblRecommended;
        private Panel recPanel;
        private Button btnAddRecommended;
        private Panel reviewBar;
        private Label lblReviewProduct;
        private ComboBox cmbReviewProduct;
        private Label lblRating;
        private NumericUpDown numRating;
        private Label lblReviewComment;
        private TextBox txtReviewComment;
        private Button btnSubmitReview;
        private DataGridView dgvMyReviews;
    }
}
