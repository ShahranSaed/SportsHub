using System.Drawing;
using System.Windows.Forms;

namespace SportsHub.Forms.ShopOwner
{
    partial class ShopOwnerDashboardForm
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            this.topBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblShop = new System.Windows.Forms.Label();
            this.cmbShop = new System.Windows.Forms.ComboBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnNewShop = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabProducts = new System.Windows.Forms.TabPage();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.formPanel = new System.Windows.Forms.Panel();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblStock = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.tabOrders = new System.Windows.Forms.TabPage();
            this.orderSplit = new System.Windows.Forms.SplitContainer();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.itemsPanel = new System.Windows.Forms.Panel();
            this.dgvOrderItems = new System.Windows.Forms.DataGridView();
            this.lblItems = new System.Windows.Forms.Label();
            this.orderBar = new System.Windows.Forms.Panel();
            this.lblSetStatus = new System.Windows.Forms.Label();
            this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnRefreshOrders = new System.Windows.Forms.Button();
            this.tabStock = new System.Windows.Forms.TabPage();
            this.dgvStock = new System.Windows.Forms.DataGridView();
            this.stockBar = new System.Windows.Forms.Panel();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.lblLowStockAlert = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.btnRefreshStock = new System.Windows.Forms.Button();
            this.tabEarnings = new System.Windows.Forms.TabPage();
            this.dgvEarnings = new System.Windows.Forms.DataGridView();
            this.summary = new System.Windows.Forms.Panel();
            this.lblTotalEarnings = new System.Windows.Forms.Label();
            this.lblTotalCommission = new System.Windows.Forms.Label();
            this.chartPanel = new System.Windows.Forms.Panel();
            this.tabOffers = new System.Windows.Forms.TabPage();
            this.dgvOffers = new System.Windows.Forms.DataGridView();
            this.offerBar = new System.Windows.Forms.Panel();
            this.lblOfferProduct = new System.Windows.Forms.Label();
            this.cmbOfferProduct = new System.Windows.Forms.ComboBox();
            this.lblOfferTitle = new System.Windows.Forms.Label();
            this.txtOfferTitle = new System.Windows.Forms.TextBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.numDiscount = new System.Windows.Forms.NumericUpDown();
            this.btnCreateOffer = new System.Windows.Forms.Button();
            this.tabReviews = new System.Windows.Forms.TabPage();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.reviewsBar = new System.Windows.Forms.Panel();
            this.lblReviewSummary = new System.Windows.Forms.Label();
            this.btnRefreshReviews = new System.Windows.Forms.Button();
            this.topBar.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.formPanel.SuspendLayout();
            this.tabOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderSplit)).BeginInit();
            this.orderSplit.Panel1.SuspendLayout();
            this.orderSplit.Panel2.SuspendLayout();
            this.orderSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.itemsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).BeginInit();
            this.orderBar.SuspendLayout();
            this.tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            this.stockBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            this.tabEarnings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEarnings)).BeginInit();
            this.summary.SuspendLayout();
            this.tabOffers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).BeginInit();
            this.offerBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscount)).BeginInit();
            this.tabReviews.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.reviewsBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(140)))), ((int)(((byte)(82)))));
            this.topBar.Controls.Add(this.lblTitle);
            this.topBar.Controls.Add(this.lblShop);
            this.topBar.Controls.Add(this.cmbShop);
            this.topBar.Controls.Add(this.btnLogout);
            this.topBar.Controls.Add(this.btnNewShop);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.topBar.Size = new System.Drawing.Size(1180, 62);
            this.topBar.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(259, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Shop Owner Dashboard";
            // 
            // lblShop
            // 
            this.lblShop.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblShop.AutoSize = true;
            this.lblShop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShop.ForeColor = System.Drawing.Color.White;
            this.lblShop.Location = new System.Drawing.Point(660, 20);
            this.lblShop.Name = "lblShop";
            this.lblShop.Size = new System.Drawing.Size(56, 23);
            this.lblShop.TabIndex = 1;
            this.lblShop.Text = "Shop:";
            this.lblShop.Click += new System.EventHandler(this.lblShop_Click);
            // 
            // cmbShop
            // 
            this.cmbShop.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShop.Location = new System.Drawing.Point(710, 17);
            this.cmbShop.Name = "cmbShop";
            this.cmbShop.Size = new System.Drawing.Size(240, 29);
            this.cmbShop.TabIndex = 2;
            this.cmbShop.SelectedIndexChanged += new System.EventHandler(this.cmbShop_SelectedIndexChanged);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(45)))), ((int)(((byte)(28)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1055, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(95, 32);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnNewShop
            // 
            this.btnNewShop.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnNewShop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(98)))));
            this.btnNewShop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewShop.ForeColor = System.Drawing.Color.White;
            this.btnNewShop.Location = new System.Drawing.Point(960, 15);
            this.btnNewShop.Name = "btnNewShop";
            this.btnNewShop.Size = new System.Drawing.Size(88, 32);
            this.btnNewShop.TabIndex = 4;
            this.btnNewShop.Text = "+ Shop";
            this.btnNewShop.UseVisualStyleBackColor = false;
            this.btnNewShop.Click += new System.EventHandler(this.btnNewShop_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabProducts);
            this.tabControl.Controls.Add(this.tabOrders);
            this.tabControl.Controls.Add(this.tabStock);
            this.tabControl.Controls.Add(this.tabEarnings);
            this.tabControl.Controls.Add(this.tabOffers);
            this.tabControl.Controls.Add(this.tabReviews);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 62);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1180, 678);
            this.tabControl.TabIndex = 0;
            // 
            // tabProducts
            // 
            this.tabProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabProducts.Controls.Add(this.dgvProducts);
            this.tabProducts.Controls.Add(this.formPanel);
            this.tabProducts.Location = new System.Drawing.Point(4, 30);
            this.tabProducts.Name = "tabProducts";
            this.tabProducts.Size = new System.Drawing.Size(1172, 644);
            this.tabProducts.TabIndex = 0;
            this.tabProducts.Text = "Products CRUD";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvProducts.ColumnHeadersHeight = 30;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvProducts.Location = new System.Drawing.Point(0, 144);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 28;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1172, 500);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            this.dgvProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellContentClick);
            // 
            // formPanel
            // 
            this.formPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.formPanel.Controls.Add(this.lblProductName);
            this.formPanel.Controls.Add(this.txtProductName);
            this.formPanel.Controls.Add(this.lblCategory);
            this.formPanel.Controls.Add(this.cmbCategory);
            this.formPanel.Controls.Add(this.lblPrice);
            this.formPanel.Controls.Add(this.txtPrice);
            this.formPanel.Controls.Add(this.lblStock);
            this.formPanel.Controls.Add(this.txtStock);
            this.formPanel.Controls.Add(this.lblDescription);
            this.formPanel.Controls.Add(this.txtDescription);
            this.formPanel.Controls.Add(this.btnAdd);
            this.formPanel.Controls.Add(this.btnUpdate);
            this.formPanel.Controls.Add(this.btnDelete);
            this.formPanel.Controls.Add(this.btnClear);
            this.formPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.formPanel.Location = new System.Drawing.Point(0, 0);
            this.formPanel.Name = "formPanel";
            this.formPanel.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.formPanel.Size = new System.Drawing.Size(1172, 144);
            this.formPanel.TabIndex = 1;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProductName.ForeColor = System.Drawing.Color.Silver;
            this.lblProductName.Location = new System.Drawing.Point(14, 6);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(51, 20);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Name";
            // 
            // txtProductName
            // 
            this.txtProductName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductName.ForeColor = System.Drawing.Color.White;
            this.txtProductName.Location = new System.Drawing.Point(14, 28);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(200, 29);
            this.txtProductName.TabIndex = 1;
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.Silver;
            this.lblCategory.Location = new System.Drawing.Point(228, 6);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(73, 20);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Category";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(228, 28);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(170, 29);
            this.cmbCategory.TabIndex = 3;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.Silver;
            this.lblPrice.Location = new System.Drawing.Point(412, 6);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(43, 20);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Price";
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrice.ForeColor = System.Drawing.Color.White;
            this.txtPrice.Location = new System.Drawing.Point(412, 28);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(105, 29);
            this.txtPrice.TabIndex = 5;
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStock.ForeColor = System.Drawing.Color.Silver;
            this.lblStock.Location = new System.Drawing.Point(531, 6);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(47, 20);
            this.lblStock.TabIndex = 6;
            this.lblStock.Text = "Stock";
            // 
            // txtStock
            // 
            this.txtStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStock.ForeColor = System.Drawing.Color.White;
            this.txtStock.Location = new System.Drawing.Point(531, 28);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(95, 29);
            this.txtStock.TabIndex = 7;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.Silver;
            this.lblDescription.Location = new System.Drawing.Point(14, 70);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(89, 20);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.ForeColor = System.Drawing.Color.White;
            this.txtDescription.Location = new System.Drawing.Point(14, 92);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(906, 42);
            this.txtDescription.TabIndex = 9;
            this.txtDescription.TextChanged += new System.EventHandler(this.txtDescription_TextChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(940, 20);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(105, 30);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(123)))), ((int)(((byte)(160)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(1055, 20);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(105, 30);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(55)))), ((int)(((byte)(65)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(940, 76);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(105, 30);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(98)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(1055, 76);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(105, 30);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // tabOrders
            // 
            this.tabOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabOrders.Controls.Add(this.orderSplit);
            this.tabOrders.Controls.Add(this.orderBar);
            this.tabOrders.Location = new System.Drawing.Point(4, 25);
            this.tabOrders.Name = "tabOrders";
            this.tabOrders.Size = new System.Drawing.Size(1172, 649);
            this.tabOrders.TabIndex = 1;
            this.tabOrders.Text = "Orders";
            // 
            // orderSplit
            // 
            this.orderSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderSplit.Location = new System.Drawing.Point(0, 58);
            this.orderSplit.Name = "orderSplit";
            this.orderSplit.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // orderSplit.Panel1
            // 
            this.orderSplit.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.orderSplit.Panel1.Controls.Add(this.dgvOrders);
            // 
            // orderSplit.Panel2
            // 
            this.orderSplit.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.orderSplit.Panel2.Controls.Add(this.itemsPanel);
            this.orderSplit.Size = new System.Drawing.Size(1172, 591);
            this.orderSplit.SplitterDistance = 419;
            this.orderSplit.TabIndex = 0;
            // 
            // dgvOrders
            // 
            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.AllowUserToResizeRows = false;
            this.dgvOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvOrders.ColumnHeadersHeight = 30;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowHeadersWidth = 51;
            this.dgvOrders.RowTemplate.Height = 28;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(1172, 419);
            this.dgvOrders.TabIndex = 0;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);
            // 
            // itemsPanel
            // 
            this.itemsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.itemsPanel.Controls.Add(this.dgvOrderItems);
            this.itemsPanel.Controls.Add(this.lblItems);
            this.itemsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.itemsPanel.Location = new System.Drawing.Point(0, 0);
            this.itemsPanel.Name = "itemsPanel";
            this.itemsPanel.Padding = new System.Windows.Forms.Padding(8);
            this.itemsPanel.Size = new System.Drawing.Size(1172, 168);
            this.itemsPanel.TabIndex = 0;
            // 
            // dgvOrderItems
            // 
            this.dgvOrderItems.AllowUserToAddRows = false;
            this.dgvOrderItems.AllowUserToDeleteRows = false;
            this.dgvOrderItems.AllowUserToResizeRows = false;
            this.dgvOrderItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderItems.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvOrderItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            this.dgvOrderItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvOrderItems.ColumnHeadersHeight = 30;
            this.dgvOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderItems.EnableHeadersVisualStyles = false;
            this.dgvOrderItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvOrderItems.Location = new System.Drawing.Point(8, 38);
            this.dgvOrderItems.Name = "dgvOrderItems";
            this.dgvOrderItems.ReadOnly = true;
            this.dgvOrderItems.RowHeadersVisible = false;
            this.dgvOrderItems.RowHeadersWidth = 51;
            this.dgvOrderItems.RowTemplate.Height = 28;
            this.dgvOrderItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderItems.Size = new System.Drawing.Size(1156, 122);
            this.dgvOrderItems.TabIndex = 0;
            // 
            // lblItems
            // 
            this.lblItems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.lblItems.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblItems.Location = new System.Drawing.Point(8, 8);
            this.lblItems.Name = "lblItems";
            this.lblItems.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblItems.Size = new System.Drawing.Size(1156, 30);
            this.lblItems.TabIndex = 1;
            this.lblItems.Text = "Order Items (Click an order above)";
            this.lblItems.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // orderBar
            // 
            this.orderBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.orderBar.Controls.Add(this.lblSetStatus);
            this.orderBar.Controls.Add(this.cmbOrderStatus);
            this.orderBar.Controls.Add(this.btnUpdateStatus);
            this.orderBar.Controls.Add(this.btnRefreshOrders);
            this.orderBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.orderBar.Location = new System.Drawing.Point(0, 0);
            this.orderBar.Name = "orderBar";
            this.orderBar.Size = new System.Drawing.Size(1172, 58);
            this.orderBar.TabIndex = 1;
            // 
            // lblSetStatus
            // 
            this.lblSetStatus.AutoSize = true;
            this.lblSetStatus.ForeColor = System.Drawing.Color.White;
            this.lblSetStatus.Location = new System.Drawing.Point(16, 20);
            this.lblSetStatus.Name = "lblSetStatus";
            this.lblSetStatus.Size = new System.Drawing.Size(81, 21);
            this.lblSetStatus.TabIndex = 0;
            this.lblSetStatus.Text = "Set Status:";
            // 
            // cmbOrderStatus
            // 
            this.cmbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderStatus.Items.AddRange(new object[] {
            "Confirmed",
            "Processing",
            "Shipped",
            "ReadyForPickup",
            "Delivered",
            "PickedUp",
            "Cancelled"});
            this.cmbOrderStatus.Location = new System.Drawing.Point(95, 16);
            this.cmbOrderStatus.Name = "cmbOrderStatus";
            this.cmbOrderStatus.Size = new System.Drawing.Size(170, 29);
            this.cmbOrderStatus.TabIndex = 1;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.Black;
            this.btnUpdateStatus.Location = new System.Drawing.Point(280, 14);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(120, 30);
            this.btnUpdateStatus.TabIndex = 2;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnRefreshOrders
            // 
            this.btnRefreshOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(98)))));
            this.btnRefreshOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshOrders.ForeColor = System.Drawing.Color.White;
            this.btnRefreshOrders.Location = new System.Drawing.Point(410, 14);
            this.btnRefreshOrders.Name = "btnRefreshOrders";
            this.btnRefreshOrders.Size = new System.Drawing.Size(105, 30);
            this.btnRefreshOrders.TabIndex = 3;
            this.btnRefreshOrders.Text = "Refresh";
            this.btnRefreshOrders.UseVisualStyleBackColor = false;
            this.btnRefreshOrders.Click += new System.EventHandler(this.btnRefreshOrders_Click);
            // 
            // tabStock
            // 
            this.tabStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabStock.Controls.Add(this.dgvStock);
            this.tabStock.Controls.Add(this.stockBar);
            this.tabStock.Location = new System.Drawing.Point(4, 25);
            this.tabStock.Name = "tabStock";
            this.tabStock.Size = new System.Drawing.Size(1172, 649);
            this.tabStock.TabIndex = 2;
            this.tabStock.Text = "Stock & Low-Stock Alert";
            // 
            // dgvStock
            // 
            this.dgvStock.AllowUserToAddRows = false;
            this.dgvStock.AllowUserToDeleteRows = false;
            this.dgvStock.AllowUserToResizeRows = false;
            this.dgvStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStock.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            this.dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvStock.ColumnHeadersHeight = 30;
            this.dgvStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStock.EnableHeadersVisualStyles = false;
            this.dgvStock.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvStock.Location = new System.Drawing.Point(0, 54);
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.ReadOnly = true;
            this.dgvStock.RowHeadersVisible = false;
            this.dgvStock.RowHeadersWidth = 51;
            this.dgvStock.RowTemplate.Height = 28;
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStock.Size = new System.Drawing.Size(1172, 595);
            this.dgvStock.TabIndex = 0;
            // 
            // stockBar
            // 
            this.stockBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.stockBar.Controls.Add(this.lblThreshold);
            this.stockBar.Controls.Add(this.numThreshold);
            this.stockBar.Controls.Add(this.btnRefreshStock);
            this.stockBar.Controls.Add(this.lblLowStockAlert);
            this.stockBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stockBar.Location = new System.Drawing.Point(0, 0);
            this.stockBar.Name = "stockBar";
            this.stockBar.Size = new System.Drawing.Size(1172, 84);
            this.stockBar.TabIndex = 1;
            // 
            // lblThreshold
            // 
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.ForeColor = System.Drawing.Color.White;
            this.lblThreshold.Location = new System.Drawing.Point(16, 17);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(158, 21);
            this.lblThreshold.TabIndex = 0;
            this.lblThreshold.Text = "Low-Stock Threshold:";
            // 
            // numThreshold
            // 
            this.numThreshold.Location = new System.Drawing.Point(165, 14);
            this.numThreshold.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numThreshold.Name = "numThreshold";
            this.numThreshold.Size = new System.Drawing.Size(80, 29);
            this.numThreshold.TabIndex = 1;
            this.numThreshold.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnRefreshStock
            // 
            this.btnRefreshStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnRefreshStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshStock.ForeColor = System.Drawing.Color.Black;
            this.btnRefreshStock.Location = new System.Drawing.Point(260, 12);
            this.btnRefreshStock.Name = "btnRefreshStock";
            this.btnRefreshStock.Size = new System.Drawing.Size(105, 30);
            this.btnRefreshStock.TabIndex = 2;
            this.btnRefreshStock.Text = "Check Stock";
            this.btnRefreshStock.UseVisualStyleBackColor = false;
            this.btnRefreshStock.Click += new System.EventHandler(this.btnRefreshStock_Click);
            // 
            // lblLowStockAlert
            // 
            this.lblLowStockAlert.AutoSize = true;
            this.lblLowStockAlert.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLowStockAlert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(60)))));
            this.lblLowStockAlert.Location = new System.Drawing.Point(16, 56);
            this.lblLowStockAlert.Name = "lblLowStockAlert";
            this.lblLowStockAlert.Size = new System.Drawing.Size(0, 23);
            this.lblLowStockAlert.TabIndex = 3;
            this.lblLowStockAlert.Text = "";
            // 
            // tabEarnings
            // 
            this.tabEarnings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabEarnings.Controls.Add(this.dgvEarnings);
            this.tabEarnings.Controls.Add(this.summary);
            this.tabEarnings.Controls.Add(this.chartPanel);
            this.tabEarnings.Location = new System.Drawing.Point(4, 25);
            this.tabEarnings.Name = "tabEarnings";
            this.tabEarnings.Size = new System.Drawing.Size(1172, 649);
            this.tabEarnings.TabIndex = 3;
            this.tabEarnings.Text = "Earnings Report";
            // 
            // dgvEarnings
            // 
            this.dgvEarnings.AllowUserToAddRows = false;
            this.dgvEarnings.AllowUserToDeleteRows = false;
            this.dgvEarnings.AllowUserToResizeRows = false;
            this.dgvEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEarnings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvEarnings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            this.dgvEarnings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvEarnings.ColumnHeadersHeight = 30;
            this.dgvEarnings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEarnings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEarnings.EnableHeadersVisualStyles = false;
            this.dgvEarnings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvEarnings.Location = new System.Drawing.Point(0, 56);
            this.dgvEarnings.Name = "dgvEarnings";
            this.dgvEarnings.ReadOnly = true;
            this.dgvEarnings.RowHeadersVisible = false;
            this.dgvEarnings.RowHeadersWidth = 51;
            this.dgvEarnings.RowTemplate.Height = 28;
            this.dgvEarnings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEarnings.Size = new System.Drawing.Size(1172, 423);
            this.dgvEarnings.TabIndex = 0;
            // 
            // summary
            // 
            this.summary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.summary.Controls.Add(this.lblTotalEarnings);
            this.summary.Controls.Add(this.lblTotalCommission);
            this.summary.Dock = System.Windows.Forms.DockStyle.Top;
            this.summary.Location = new System.Drawing.Point(0, 0);
            this.summary.Name = "summary";
            this.summary.Size = new System.Drawing.Size(1172, 56);
            this.summary.TabIndex = 1;
            // 
            // lblTotalEarnings
            // 
            this.lblTotalEarnings.AutoSize = true;
            this.lblTotalEarnings.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalEarnings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblTotalEarnings.Location = new System.Drawing.Point(16, 16);
            this.lblTotalEarnings.Name = "lblTotalEarnings";
            this.lblTotalEarnings.Size = new System.Drawing.Size(215, 25);
            this.lblTotalEarnings.TabIndex = 0;
            this.lblTotalEarnings.Text = "Net Earnings: 0.00 BDT";
            // 
            // lblTotalCommission
            // 
            this.lblTotalCommission.AutoSize = true;
            this.lblTotalCommission.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCommission.ForeColor = System.Drawing.Color.Orange;
            this.lblTotalCommission.Location = new System.Drawing.Point(320, 16);
            this.lblTotalCommission.Name = "lblTotalCommission";
            this.lblTotalCommission.Size = new System.Drawing.Size(209, 25);
            this.lblTotalCommission.TabIndex = 1;
            this.lblTotalCommission.Text = "Commission: 0.00 BDT";
            // 
            // chartPanel
            // 
            this.chartPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.chartPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.chartPanel.Location = new System.Drawing.Point(0, 479);
            this.chartPanel.Name = "chartPanel";
            this.chartPanel.Size = new System.Drawing.Size(1172, 170);
            this.chartPanel.TabIndex = 2;
            this.chartPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.chartPanel_Paint);
            // 
            // tabOffers
            // 
            this.tabOffers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabOffers.Controls.Add(this.dgvOffers);
            this.tabOffers.Controls.Add(this.offerBar);
            this.tabOffers.Location = new System.Drawing.Point(4, 25);
            this.tabOffers.Name = "tabOffers";
            this.tabOffers.Size = new System.Drawing.Size(1172, 649);
            this.tabOffers.TabIndex = 4;
            this.tabOffers.Text = "Discount Offers";
            // 
            // dgvOffers
            // 
            this.dgvOffers.AllowUserToAddRows = false;
            this.dgvOffers.AllowUserToDeleteRows = false;
            this.dgvOffers.AllowUserToResizeRows = false;
            this.dgvOffers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvOffers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.White;
            this.dgvOffers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgvOffers.ColumnHeadersHeight = 30;
            this.dgvOffers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOffers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOffers.EnableHeadersVisualStyles = false;
            this.dgvOffers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvOffers.Location = new System.Drawing.Point(0, 76);
            this.dgvOffers.Name = "dgvOffers";
            this.dgvOffers.ReadOnly = true;
            this.dgvOffers.RowHeadersVisible = false;
            this.dgvOffers.RowHeadersWidth = 51;
            this.dgvOffers.RowTemplate.Height = 28;
            this.dgvOffers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffers.Size = new System.Drawing.Size(1172, 573);
            this.dgvOffers.TabIndex = 0;
            // 
            // offerBar
            // 
            this.offerBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.offerBar.Controls.Add(this.lblOfferProduct);
            this.offerBar.Controls.Add(this.cmbOfferProduct);
            this.offerBar.Controls.Add(this.lblOfferTitle);
            this.offerBar.Controls.Add(this.txtOfferTitle);
            this.offerBar.Controls.Add(this.lblDiscount);
            this.offerBar.Controls.Add(this.numDiscount);
            this.offerBar.Controls.Add(this.btnCreateOffer);
            this.offerBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.offerBar.Location = new System.Drawing.Point(0, 0);
            this.offerBar.Name = "offerBar";
            this.offerBar.Size = new System.Drawing.Size(1172, 76);
            this.offerBar.TabIndex = 1;
            // 
            // lblOfferProduct
            // 
            this.lblOfferProduct.AutoSize = true;
            this.lblOfferProduct.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOfferProduct.ForeColor = System.Drawing.Color.Silver;
            this.lblOfferProduct.Location = new System.Drawing.Point(14, 6);
            this.lblOfferProduct.Name = "lblOfferProduct";
            this.lblOfferProduct.Size = new System.Drawing.Size(64, 20);
            this.lblOfferProduct.TabIndex = 0;
            this.lblOfferProduct.Text = "Product";
            // 
            // cmbOfferProduct
            // 
            this.cmbOfferProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOfferProduct.Location = new System.Drawing.Point(14, 26);
            this.cmbOfferProduct.Name = "cmbOfferProduct";
            this.cmbOfferProduct.Size = new System.Drawing.Size(220, 29);
            this.cmbOfferProduct.TabIndex = 1;
            // 
            // lblOfferTitle
            // 
            this.lblOfferTitle.AutoSize = true;
            this.lblOfferTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOfferTitle.ForeColor = System.Drawing.Color.Silver;
            this.lblOfferTitle.Location = new System.Drawing.Point(246, 6);
            this.lblOfferTitle.Name = "lblOfferTitle";
            this.lblOfferTitle.Size = new System.Drawing.Size(81, 20);
            this.lblOfferTitle.TabIndex = 2;
            this.lblOfferTitle.Text = "Offer Title";
            // 
            // txtOfferTitle
            // 
            this.txtOfferTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(41)))), ((int)(((byte)(60)))));
            this.txtOfferTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOfferTitle.ForeColor = System.Drawing.Color.White;
            this.txtOfferTitle.Location = new System.Drawing.Point(246, 26);
            this.txtOfferTitle.Name = "txtOfferTitle";
            this.txtOfferTitle.Size = new System.Drawing.Size(220, 29);
            this.txtOfferTitle.TabIndex = 3;
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDiscount.ForeColor = System.Drawing.Color.Silver;
            this.lblDiscount.Location = new System.Drawing.Point(478, 6);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(88, 20);
            this.lblDiscount.TabIndex = 4;
            this.lblDiscount.Text = "Discount %";
            // 
            // numDiscount
            // 
            this.numDiscount.Location = new System.Drawing.Point(478, 26);
            this.numDiscount.Maximum = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.numDiscount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDiscount.Name = "numDiscount";
            this.numDiscount.Size = new System.Drawing.Size(80, 29);
            this.numDiscount.TabIndex = 5;
            this.numDiscount.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnCreateOffer
            // 
            this.btnCreateOffer.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCreateOffer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(210)))), ((int)(((byte)(112)))));
            this.btnCreateOffer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateOffer.ForeColor = System.Drawing.Color.Black;
            this.btnCreateOffer.Location = new System.Drawing.Point(1055, 24);
            this.btnCreateOffer.Name = "btnCreateOffer";
            this.btnCreateOffer.Size = new System.Drawing.Size(105, 30);
            this.btnCreateOffer.TabIndex = 6;
            this.btnCreateOffer.Text = "Activate Offer";
            this.btnCreateOffer.UseVisualStyleBackColor = false;
            this.btnCreateOffer.Click += new System.EventHandler(this.btnCreateOffer_Click);
            // 
            // tabReviews
            // 
            this.tabReviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.tabReviews.Controls.Add(this.dgvReviews);
            this.tabReviews.Controls.Add(this.reviewsBar);
            this.tabReviews.Location = new System.Drawing.Point(4, 25);
            this.tabReviews.Name = "tabReviews";
            this.tabReviews.Padding = new System.Windows.Forms.Padding(8);
            this.tabReviews.Size = new System.Drawing.Size(1172, 649);
            this.tabReviews.TabIndex = 5;
            this.tabReviews.Text = "Customer Reviews";
            // 
            // dgvReviews
            // 
            this.dgvReviews.AllowUserToAddRows = false;
            this.dgvReviews.AllowUserToDeleteRows = false;
            this.dgvReviews.AllowUserToResizeRows = false;
            this.dgvReviews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReviews.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
            this.dgvReviews.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(43)))), ((int)(((byte)(64)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.White;
            this.dgvReviews.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgvReviews.ColumnHeadersHeight = 30;
            this.dgvReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReviews.EnableHeadersVisualStyles = false;
            this.dgvReviews.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(54)))), ((int)(((byte)(77)))));
            this.dgvReviews.Location = new System.Drawing.Point(8, 56);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.ReadOnly = true;
            this.dgvReviews.RowHeadersVisible = false;
            this.dgvReviews.RowHeadersWidth = 51;
            this.dgvReviews.RowTemplate.Height = 28;
            this.dgvReviews.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReviews.Size = new System.Drawing.Size(1156, 585);
            this.dgvReviews.TabIndex = 0;
            // 
            // reviewsBar
            // 
            this.reviewsBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(40)))));
            this.reviewsBar.Controls.Add(this.lblReviewSummary);
            this.reviewsBar.Controls.Add(this.btnRefreshReviews);
            this.reviewsBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.reviewsBar.Location = new System.Drawing.Point(8, 8);
            this.reviewsBar.Name = "reviewsBar";
            this.reviewsBar.Size = new System.Drawing.Size(1156, 48);
            this.reviewsBar.TabIndex = 1;
            // 
            // lblReviewSummary
            // 
            this.lblReviewSummary.AutoSize = true;
            this.lblReviewSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReviewSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(255)))), ((int)(((byte)(190)))));
            this.lblReviewSummary.Location = new System.Drawing.Point(16, 13);
            this.lblReviewSummary.Name = "lblReviewSummary";
            this.lblReviewSummary.Size = new System.Drawing.Size(276, 23);
            this.lblReviewSummary.TabIndex = 0;
            this.lblReviewSummary.Text = "Average Rating: 0.00  (0 reviews)";
            // 
            // btnRefreshReviews
            // 
            this.btnRefreshReviews.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefreshReviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(78)))), ((int)(((byte)(98)))));
            this.btnRefreshReviews.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshReviews.ForeColor = System.Drawing.Color.White;
            this.btnRefreshReviews.Location = new System.Drawing.Point(1035, 9);
            this.btnRefreshReviews.Name = "btnRefreshReviews";
            this.btnRefreshReviews.Size = new System.Drawing.Size(105, 30);
            this.btnRefreshReviews.TabIndex = 1;
            this.btnRefreshReviews.Text = "Refresh Reviews";
            this.btnRefreshReviews.UseVisualStyleBackColor = false;
            this.btnRefreshReviews.Click += new System.EventHandler(this.btnRefreshReviews_Click);
            // 
            // ShopOwnerDashboardForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.ClientSize = new System.Drawing.Size(1180, 740);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.topBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1100, 640);
            this.Name = "ShopOwnerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SportsHub | Shop Owner Dashboard";
            this.Load += new System.EventHandler(this.ShopOwnerDashboardForm_Load);
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.formPanel.ResumeLayout(false);
            this.formPanel.PerformLayout();
            this.tabOrders.ResumeLayout(false);
            this.orderSplit.Panel1.ResumeLayout(false);
            this.orderSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.orderSplit)).EndInit();
            this.orderSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.itemsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).EndInit();
            this.orderBar.ResumeLayout(false);
            this.orderBar.PerformLayout();
            this.tabStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            this.stockBar.ResumeLayout(false);
            this.stockBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            this.tabEarnings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEarnings)).EndInit();
            this.summary.ResumeLayout(false);
            this.summary.PerformLayout();
            this.tabOffers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffers)).EndInit();
            this.offerBar.ResumeLayout(false);
            this.offerBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscount)).EndInit();
            this.tabReviews.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.reviewsBar.ResumeLayout(false);
            this.reviewsBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel topBar;
        private Label lblTitle;
        private Label lblShop;
        private ComboBox cmbShop;
        private Button btnLogout;
        private Button btnNewShop;
        private TabControl tabControl;
        private TabPage tabProducts;
        private Panel formPanel;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblStock;
        private TextBox txtStock;
        private Label lblDescription;
        private TextBox txtDescription;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvProducts;
        private TabPage tabOrders;
        private Panel orderBar;
        private Label lblSetStatus;
        private ComboBox cmbOrderStatus;
        private Button btnUpdateStatus;
        private Button btnRefreshOrders;
        private SplitContainer orderSplit;
        private DataGridView dgvOrders;
        private Panel itemsPanel;
        private Label lblItems;
        private DataGridView dgvOrderItems;
        private TabPage tabStock;
        private Panel stockBar;
        private Label lblThreshold;
        private NumericUpDown numThreshold;
        private Button btnRefreshStock;
        private Label lblLowStockAlert;
        private DataGridView dgvStock;
        private TabPage tabEarnings;
        private Panel summary;
        private Panel chartPanel;
        private Label lblTotalEarnings;
        private Label lblTotalCommission;
        private DataGridView dgvEarnings;
        private TabPage tabOffers;
        private Panel offerBar;
        private Label lblOfferProduct;
        private ComboBox cmbOfferProduct;
        private Label lblOfferTitle;
        private TextBox txtOfferTitle;
        private Label lblDiscount;
        private NumericUpDown numDiscount;
        private Button btnCreateOffer;
        private DataGridView dgvOffers;
        private TabPage tabReviews;
        private Panel reviewsBar;
        private Label lblReviewSummary;
        private Button btnRefreshReviews;
        private DataGridView dgvReviews;
    }
}
