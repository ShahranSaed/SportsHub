using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace SportsHub.Forms.SuperAdmin
{
    partial class AdminDashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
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
            this.header = new Panel();
            this.lblTitle = new Label();
            this.lblWho = new Label();
            this.btnLogout = new Guna2Button();
            this.tabs = new TabControl();
            this.tabShops = new TabPage();
            this.btnApprove = new Guna2Button();
            this.btnReject = new Guna2Button();
            this.btnSuspend = new Guna2Button();
            this.btnActivate = new Guna2Button();
            this.btnRefreshShops = new Guna2Button();
            this.gridShops = new DataGridView();
            this.tabCommission = new TabPage();
            this.btnRefreshCommission = new Guna2Button();
            this.gridCommission = new DataGridView();
            this.tabTopProducts = new TabPage();
            this.btnRefreshTopProducts = new Guna2Button();
            this.gridTopProducts = new DataGridView();
            this.tabLowRated = new TabPage();
            this.btnRefreshLowRated = new Guna2Button();
            this.gridLowRated = new DataGridView();
            this.tabCategories = new TabPage();
            this.lblCategoryName = new Label();
            this.txtCategoryName = new TextBox();
            this.lblCategoryDesc = new Label();
            this.txtCategoryDesc = new TextBox();
            this.btnAddCategory = new Guna2Button();
            this.btnUpdateCategory = new Guna2Button();
            this.btnDeleteCategory = new Guna2Button();
            this.gridCategories = new DataGridView();
            this.tabReviews = new TabPage();
            this.btnDeleteReview = new Guna2Button();
            this.btnRefreshReviews = new Guna2Button();
            this.gridReviews = new DataGridView();

            this.header.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabShops.SuspendLayout();
            this.tabCommission.SuspendLayout();
            this.tabTopProducts.SuspendLayout();
            this.tabLowRated.SuspendLayout();
            this.tabCategories.SuspendLayout();
            this.tabReviews.SuspendLayout();
            this.SuspendLayout();

            // ---------- header ----------
            this.header.BackColor = Color.FromArgb(14, 18, 32);
            this.header.Dock = DockStyle.Top;
            this.header.Height = 76;
            this.header.Size = new Size(1100, 76);
            this.header.Name = "header";
            this.header.Controls.Add(this.lblTitle);
            this.header.Controls.Add(this.lblWho);
            this.header.Controls.Add(this.btnLogout);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(24, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Super Admin Dashboard";

            this.lblWho.AutoSize = true;
            this.lblWho.Font = new Font("Segoe UI", 9);
            this.lblWho.ForeColor = Color.FromArgb(125, 255, 190);
            this.lblWho.Location = new Point(26, 46);
            this.lblWho.Name = "lblWho";
            this.lblWho.Text = "Super Admin";

            this.btnLogout.Anchor = AnchorStyles.Top;
            this.btnLogout.BorderRadius = 8;
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.FillColor = Color.FromArgb(20, 170, 90);
            this.btnLogout.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.HoverState.FillColor = Color.FromArgb(35, 200, 110);
            this.btnLogout.Location = new Point(956, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(120, 40);
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            // ---------- tabs ----------
            this.tabs.Dock = DockStyle.Fill;
            this.tabs.Font = new Font("Segoe UI", 9.5f);
            this.tabs.Location = new Point(0, 76);
            this.tabs.Name = "tabs";
            this.tabs.Size = new Size(1100, 604);
            this.tabs.TabPages.Add(this.tabShops);
            this.tabs.TabPages.Add(this.tabCommission);
            this.tabs.TabPages.Add(this.tabTopProducts);
            this.tabs.TabPages.Add(this.tabLowRated);
            this.tabs.TabPages.Add(this.tabCategories);
            this.tabs.TabPages.Add(this.tabReviews);

            // Shops Approval
            this.tabShops.BackColor = Color.FromArgb(245, 247, 250);
            this.tabShops.Name = "tabShops";
            this.tabShops.Text = "Shops Approval";
            this.tabShops.Controls.Add(this.btnApprove);
            this.tabShops.Controls.Add(this.btnReject);
            this.tabShops.Controls.Add(this.btnSuspend);
            this.tabShops.Controls.Add(this.btnActivate);
            this.tabShops.Controls.Add(this.btnRefreshShops);
            this.tabShops.Controls.Add(this.gridShops);
            this.btnApprove.Text = "APPROVE";
            this.btnApprove.Location = new Point(16, 16);
            this.btnApprove.Size = new Size(128, 40);
            this.btnApprove.BorderRadius = 8;
            this.btnApprove.FillColor = Color.FromArgb(20, 170, 90);
            this.btnApprove.ForeColor = Color.White;
            this.btnApprove.Cursor = Cursors.Hand;
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Click += new System.EventHandler(this.BtnApprove_Click);
            this.btnReject.Text = "REJECT";
            this.btnReject.Location = new Point(156, 16);
            this.btnReject.Size = new Size(128, 40);
            this.btnReject.BorderRadius = 8;
            this.btnReject.FillColor = Color.FromArgb(190, 55, 65);
            this.btnReject.ForeColor = Color.White;
            this.btnReject.Cursor = Cursors.Hand;
            this.btnReject.Name = "btnReject";
            this.btnReject.Click += new System.EventHandler(this.BtnReject_Click);
            this.btnSuspend.Text = "SUSPEND";
            this.btnSuspend.Location = new Point(296, 16);
            this.btnSuspend.Size = new Size(128, 40);
            this.btnSuspend.BorderRadius = 8;
            this.btnSuspend.FillColor = Color.FromArgb(215, 130, 20);
            this.btnSuspend.ForeColor = Color.White;
            this.btnSuspend.Cursor = Cursors.Hand;
            this.btnSuspend.Name = "btnSuspend";
            this.btnSuspend.Click += new System.EventHandler(this.BtnSuspend_Click);
            this.btnActivate.Text = "ACTIVATE";
            this.btnActivate.Location = new Point(436, 16);
            this.btnActivate.Size = new Size(128, 40);
            this.btnActivate.BorderRadius = 8;
            this.btnActivate.FillColor = Color.FromArgb(36, 123, 160);
            this.btnActivate.ForeColor = Color.White;
            this.btnActivate.Cursor = Cursors.Hand;
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Click += new System.EventHandler(this.BtnActivate_Click);
            this.btnRefreshShops.Text = "REFRESH";
            this.btnRefreshShops.Location = new Point(576, 16);
            this.btnRefreshShops.Size = new Size(128, 40);
            this.btnRefreshShops.BorderRadius = 8;
            this.btnRefreshShops.FillColor = Color.FromArgb(70, 78, 98);
            this.btnRefreshShops.ForeColor = Color.White;
            this.btnRefreshShops.Cursor = Cursors.Hand;
            this.btnRefreshShops.Name = "btnRefreshShops";
            this.btnRefreshShops.Click += new System.EventHandler(this.BtnRefreshShops_Click);
            this.gridShops.Name = "gridShops";
            this.gridShops.Location = new Point(16, 72);
            this.gridShops.Size = new Size(1068, 470);
            this.gridShops.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.gridShops.ReadOnly = true;
            this.gridShops.AllowUserToAddRows = false;
            this.gridShops.AllowUserToDeleteRows = false;
            this.gridShops.MultiSelect = false;
            this.gridShops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridShops.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridShops.RowHeadersVisible = false;
            this.gridShops.BackgroundColor = Color.White;
            this.gridShops.RowTemplate.Height = 30;

            // Platform Commission
            this.tabCommission.BackColor = Color.FromArgb(245, 247, 250);
            this.tabCommission.Name = "tabCommission";
            this.tabCommission.Text = "Platform Commission";
            this.tabCommission.Controls.Add(this.btnRefreshCommission);
            this.tabCommission.Controls.Add(this.gridCommission);
            this.btnRefreshCommission.Text = "REFRESH";
            this.btnRefreshCommission.Location = new Point(16, 16);
            this.btnRefreshCommission.Size = new Size(128, 40);
            this.btnRefreshCommission.BorderRadius = 8;
            this.btnRefreshCommission.FillColor = Color.FromArgb(20, 170, 90);
            this.btnRefreshCommission.ForeColor = Color.White;
            this.btnRefreshCommission.Cursor = Cursors.Hand;
            this.btnRefreshCommission.Name = "btnRefreshCommission";
            this.btnRefreshCommission.Click += new System.EventHandler(this.BtnRefreshCommission_Click);
            this.gridCommission.Name = "gridCommission";
            this.gridCommission.Location = new Point(16, 72);
            this.gridCommission.Size = new Size(1068, 470);
            this.gridCommission.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.gridCommission.ReadOnly = true;
            this.gridCommission.AllowUserToAddRows = false;
            this.gridCommission.AllowUserToDeleteRows = false;
            this.gridCommission.MultiSelect = false;
            this.gridCommission.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridCommission.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCommission.RowHeadersVisible = false;
            this.gridCommission.BackgroundColor = Color.White;
            this.gridCommission.RowTemplate.Height = 30;

            // Top Products (best sellers by revenue)
            this.tabTopProducts.BackColor = Color.FromArgb(245, 247, 250);
            this.tabTopProducts.Name = "tabTopProducts";
            this.tabTopProducts.Text = "Top Products";
            this.tabTopProducts.Controls.Add(this.btnRefreshTopProducts);
            this.tabTopProducts.Controls.Add(this.gridTopProducts);
            this.btnRefreshTopProducts.Text = "REFRESH";
            this.btnRefreshTopProducts.Location = new Point(16, 16);
            this.btnRefreshTopProducts.Size = new Size(128, 40);
            this.btnRefreshTopProducts.BorderRadius = 8;
            this.btnRefreshTopProducts.FillColor = Color.FromArgb(20, 170, 90);
            this.btnRefreshTopProducts.ForeColor = Color.White;
            this.btnRefreshTopProducts.Cursor = Cursors.Hand;
            this.btnRefreshTopProducts.Name = "btnRefreshTopProducts";
            this.btnRefreshTopProducts.Click += new System.EventHandler(this.BtnRefreshTopProducts_Click);
            this.gridTopProducts.Name = "gridTopProducts";
            this.gridTopProducts.Location = new Point(16, 72);
            this.gridTopProducts.Size = new Size(1068, 470);
            this.gridTopProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.gridTopProducts.ReadOnly = true;
            this.gridTopProducts.AllowUserToAddRows = false;
            this.gridTopProducts.AllowUserToDeleteRows = false;
            this.gridTopProducts.MultiSelect = false;
            this.gridTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridTopProducts.RowHeadersVisible = false;
            this.gridTopProducts.BackgroundColor = Color.White;
            this.gridTopProducts.RowTemplate.Height = 30;

            // Low-Rated Shops
            this.tabLowRated.BackColor = Color.FromArgb(245, 247, 250);
            this.tabLowRated.Name = "tabLowRated";
            this.tabLowRated.Text = "Low-Rated Shops (< 2.5)";
            this.tabLowRated.Controls.Add(this.btnRefreshLowRated);
            this.tabLowRated.Controls.Add(this.gridLowRated);
            this.btnRefreshLowRated.Text = "REFRESH";
            this.btnRefreshLowRated.Location = new Point(16, 16);
            this.btnRefreshLowRated.Size = new Size(128, 40);
            this.btnRefreshLowRated.BorderRadius = 8;
            this.btnRefreshLowRated.FillColor = Color.FromArgb(20, 170, 90);
            this.btnRefreshLowRated.ForeColor = Color.White;
            this.btnRefreshLowRated.Cursor = Cursors.Hand;
            this.btnRefreshLowRated.Name = "btnRefreshLowRated";
            this.btnRefreshLowRated.Click += new System.EventHandler(this.BtnRefreshLowRated_Click);
            this.gridLowRated.Name = "gridLowRated";
            this.gridLowRated.Location = new Point(16, 72);
            this.gridLowRated.Size = new Size(1068, 470);
            this.gridLowRated.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.gridLowRated.ReadOnly = true;
            this.gridLowRated.AllowUserToAddRows = false;
            this.gridLowRated.AllowUserToDeleteRows = false;
            this.gridLowRated.MultiSelect = false;
            this.gridLowRated.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridLowRated.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridLowRated.RowHeadersVisible = false;
            this.gridLowRated.BackgroundColor = Color.White;
            this.gridLowRated.RowTemplate.Height = 30;

            // Categories
            this.tabCategories.BackColor = Color.FromArgb(245, 247, 250);
            this.tabCategories.Name = "tabCategories";
            this.tabCategories.Text = "Categories";
            this.tabCategories.Controls.Add(this.lblCategoryName);
            this.tabCategories.Controls.Add(this.txtCategoryName);
            this.tabCategories.Controls.Add(this.lblCategoryDesc);
            this.tabCategories.Controls.Add(this.txtCategoryDesc);
            this.tabCategories.Controls.Add(this.btnAddCategory);
            this.tabCategories.Controls.Add(this.btnUpdateCategory);
            this.tabCategories.Controls.Add(this.btnDeleteCategory);
            this.tabCategories.Controls.Add(this.gridCategories);
            this.lblCategoryName.AutoSize = true;
            this.lblCategoryName.Location = new Point(16, 22);
            this.lblCategoryName.Name = "lblCategoryName";
            this.lblCategoryName.Text = "Category Name:";
            this.txtCategoryName.Location = new Point(120, 18);
            this.txtCategoryName.Name = "txtCategoryName";
            this.txtCategoryName.Size = new Size(200, 25);
            this.lblCategoryDesc.AutoSize = true;
            this.lblCategoryDesc.Location = new Point(335, 22);
            this.lblCategoryDesc.Name = "lblCategoryDesc";
            this.lblCategoryDesc.Text = "Description:";
            this.txtCategoryDesc.Location = new Point(415, 18);
            this.txtCategoryDesc.Name = "txtCategoryDesc";
            this.txtCategoryDesc.Size = new Size(260, 25);
            this.btnAddCategory.Text = "ADD";
            this.btnAddCategory.Location = new Point(690, 14);
            this.btnAddCategory.Size = new Size(128, 40);
            this.btnAddCategory.BorderRadius = 8;
            this.btnAddCategory.FillColor = Color.FromArgb(20, 170, 90);
            this.btnAddCategory.ForeColor = Color.White;
            this.btnAddCategory.Cursor = Cursors.Hand;
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Click += new System.EventHandler(this.BtnAddCategory_Click);
            this.btnUpdateCategory.Text = "UPDATE";
            this.btnUpdateCategory.Location = new Point(825, 14);
            this.btnUpdateCategory.Size = new Size(128, 40);
            this.btnUpdateCategory.BorderRadius = 8;
            this.btnUpdateCategory.FillColor = Color.FromArgb(36, 123, 160);
            this.btnUpdateCategory.ForeColor = Color.White;
            this.btnUpdateCategory.Cursor = Cursors.Hand;
            this.btnUpdateCategory.Name = "btnUpdateCategory";
            this.btnUpdateCategory.Click += new System.EventHandler(this.BtnUpdateCategory_Click);
            this.btnDeleteCategory.Text = "DELETE";
            this.btnDeleteCategory.Location = new Point(958, 14);
            this.btnDeleteCategory.Size = new Size(128, 40);
            this.btnDeleteCategory.BorderRadius = 8;
            this.btnDeleteCategory.FillColor = Color.FromArgb(190, 55, 65);
            this.btnDeleteCategory.ForeColor = Color.White;
            this.btnDeleteCategory.Cursor = Cursors.Hand;
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Click += new System.EventHandler(this.BtnDeleteCategory_Click);
            this.gridCategories.Name = "gridCategories";
            this.gridCategories.Location = new Point(16, 72);
            this.gridCategories.Size = new Size(1068, 470);
            this.gridCategories.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.gridCategories.ReadOnly = true;
            this.gridCategories.AllowUserToAddRows = false;
            this.gridCategories.AllowUserToDeleteRows = false;
            this.gridCategories.MultiSelect = false;
            this.gridCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCategories.RowHeadersVisible = false;
            this.gridCategories.BackgroundColor = Color.White;
            this.gridCategories.RowTemplate.Height = 30;
            this.gridCategories.CellClick += new DataGridViewCellEventHandler(this.GridCategories_CellClick);

            // Review Moderation
            this.tabReviews.BackColor = Color.FromArgb(245, 247, 250);
            this.tabReviews.Name = "tabReviews";
            this.tabReviews.Text = "Review Moderation";
            this.tabReviews.Controls.Add(this.btnDeleteReview);
            this.tabReviews.Controls.Add(this.btnRefreshReviews);
            this.tabReviews.Controls.Add(this.gridReviews);
            this.btnDeleteReview.Text = "DELETE REVIEW";
            this.btnDeleteReview.Location = new Point(16, 16);
            this.btnDeleteReview.Size = new Size(128, 40);
            this.btnDeleteReview.BorderRadius = 8;
            this.btnDeleteReview.FillColor = Color.FromArgb(190, 55, 65);
            this.btnDeleteReview.ForeColor = Color.White;
            this.btnDeleteReview.Cursor = Cursors.Hand;
            this.btnDeleteReview.Name = "btnDeleteReview";
            this.btnDeleteReview.Click += new System.EventHandler(this.BtnDeleteReview_Click);
            this.btnRefreshReviews.Text = "REFRESH";
            this.btnRefreshReviews.Location = new Point(160, 16);
            this.btnRefreshReviews.Size = new Size(128, 40);
            this.btnRefreshReviews.BorderRadius = 8;
            this.btnRefreshReviews.FillColor = Color.FromArgb(70, 78, 98);
            this.btnRefreshReviews.ForeColor = Color.White;
            this.btnRefreshReviews.Cursor = Cursors.Hand;
            this.btnRefreshReviews.Name = "btnRefreshReviews";
            this.btnRefreshReviews.Click += new System.EventHandler(this.BtnRefreshReviews_Click);
            this.gridReviews.Name = "gridReviews";
            this.gridReviews.Location = new Point(16, 72);
            this.gridReviews.Size = new Size(1068, 470);
            this.gridReviews.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.gridReviews.ReadOnly = true;
            this.gridReviews.AllowUserToAddRows = false;
            this.gridReviews.AllowUserToDeleteRows = false;
            this.gridReviews.MultiSelect = false;
            this.gridReviews.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.gridReviews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridReviews.RowHeadersVisible = false;
            this.gridReviews.BackgroundColor = Color.White;
            this.gridReviews.RowTemplate.Height = 30;

            // 
            // AdminDashboardForm
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(5, 7, 16);
            this.ClientSize = new Size(1100, 680);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.header);
            this.DoubleBuffered = true;
            this.Font = new Font("Segoe UI", 10);
            this.Name = "AdminDashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SportsHub | Super Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);

            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.tabShops.ResumeLayout(false);
            this.tabCommission.ResumeLayout(false);
            this.tabTopProducts.ResumeLayout(false);
            this.tabLowRated.ResumeLayout(false);
            this.tabCategories.ResumeLayout(false);
            this.tabCategories.PerformLayout();
            this.tabReviews.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel header;
        private Label lblTitle;
        private Label lblWho;
        private Guna2Button btnLogout;
        private TabControl tabs;
        private TabPage tabShops;
        private Guna2Button btnApprove;
        private Guna2Button btnReject;
        private Guna2Button btnSuspend;
        private Guna2Button btnActivate;
        private Guna2Button btnRefreshShops;
        private DataGridView gridShops;
        private TabPage tabCommission;
        private Guna2Button btnRefreshCommission;
        private TabPage tabTopProducts;
        private Guna2Button btnRefreshTopProducts;
        private DataGridView gridTopProducts;
        private DataGridView gridCommission;
        private TabPage tabLowRated;
        private Guna2Button btnRefreshLowRated;
        private DataGridView gridLowRated;
        private TabPage tabCategories;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblCategoryDesc;
        private TextBox txtCategoryDesc;
        private Guna2Button btnAddCategory;
        private Guna2Button btnUpdateCategory;
        private Guna2Button btnDeleteCategory;
        private DataGridView gridCategories;
        private TabPage tabReviews;
        private Guna2Button btnDeleteReview;
        private Guna2Button btnRefreshReviews;
        private DataGridView gridReviews;
    }
}
