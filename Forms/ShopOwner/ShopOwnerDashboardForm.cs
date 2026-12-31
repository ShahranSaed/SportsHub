using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SportsHub.Data;
using SportsHub.Helpers;
using SportsHub.Models;

namespace SportsHub.Forms.ShopOwner
{
    /// <summary>
    /// Shop Owner workspace: product CRUD, order status updates,
    /// low-stock alerts, earnings/commission reports, discount offers
    /// and customer reviews for the selected shop.
    /// Every query is filtered by CurrentShopId so owners only see their own data.
    /// </summary>
    public partial class ShopOwnerDashboardForm : Form
    {
        // Product currently selected in the Products grid (0 = new product).
        private int selectedProductId = 0;

        // Monthly net-earnings points drawn by chartPanel_Paint (chartPanel
        // at the bottom of the Earnings tab; filled by LoadEarningsChart).
        private class MonthlyEarning
        {
            public string Month;
            public decimal Net;
        }
        private readonly System.Collections.Generic.List<MonthlyEarning> monthlyEarnings =
            new System.Collections.Generic.List<MonthlyEarning>();

        public ShopOwnerDashboardForm()
        {
            InitializeComponent();

            // Friendly column headers on every tab grid, applied on
            // each data reload (see UiTheme.AttachFriendlyHeaders).
            UiTheme.AttachFriendlyHeaders(dgvProducts);
            UiTheme.AttachFriendlyHeaders(dgvOrders);
            UiTheme.AttachFriendlyHeaders(dgvOrderItems);
            UiTheme.AttachFriendlyHeaders(dgvStock);
            UiTheme.AttachFriendlyHeaders(dgvEarnings);
            UiTheme.AttachFriendlyHeaders(dgvOffers);
            UiTheme.AttachFriendlyHeaders(dgvReviews);
        }

        /// <summary>Opens the dashboard for a logged-in shop owner.</summary>
        public ShopOwnerDashboardForm(User user) : this()
        {
            if (user != null)
            {
                Session.CurrentUser = user;
                lblTitle.Text = "Shop Owner Dashboard - " + user.FullName;
            }
        }

        /// <summary>
        /// Loads initial data on form open. DesignMode keeps Designer previews
        /// free of database calls.
        /// </summary>
        private void ShopOwnerDashboardForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadOwnerShops();
            LoadCategories();
            RefreshAllTabs();
        }

        /// <summary>ShopId of the shop currently chosen in the top bar.</summary>
        private int CurrentShopId => cmbShop.SelectedValue is int id ? id : 0;

        // ---------------- Data Loading ----------------

        /// <summary>Fills the shop selector with the shops owned by this user.</summary>
        private void LoadOwnerShops()
        {
            int ownerId = Session.CurrentUser?.UserId ?? 0;
            if (ownerId <= 0) return;

            const string sql = @"
SELECT ShopId, ShopName, IsApproved
FROM dbo.Shops
WHERE OwnerId = @OwnerId
ORDER BY ShopName;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@OwnerId", SqlDbType.Int).Value = ownerId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cmbShop.DisplayMember = "ShopName";
                        cmbShop.ValueMember = "ShopId";
                        cmbShop.DataSource = dt;

                        // No shop = product buttons cannot work; say so clearly
                        // instead of letting Add/Update fail with a generic error.
                        bool hasShop = dt.Rows.Count > 0;
                        btnAdd.Enabled = hasShop;
                        btnUpdate.Enabled = hasShop;
                        btnDelete.Enabled = hasShop;
                        btnCreateOffer.Enabled = hasShop;

                        if (!hasShop)
                        {
                            UiMessages.Warning(
                                "No shop is linked to this account yet. " +
                                "Sign up again using the 'Shop Owner' account type — " +
                                "a shop is created automatically during sign up.",
                                "No Shop Found");
                        }
                        else if (dt.Rows[0]["IsApproved"] == DBNull.Value ||
                                 !Convert.ToBoolean(dt.Rows[0]["IsApproved"]))
                        {
                            // Products can be added now; customers only see them
                            // after the admin approves the shop.
                            UiMessages.Info(
                                "Your shop is pending admin approval. You can add products " +
                                "now — they become visible to customers once an admin approves your shop.",
                                "Shop Pending Approval");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading your shops");
            }
        }

        /// <summary>Fills the product category drop-down with active categories.</summary>
        private void LoadCategories()
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CategoryId, CategoryName FROM dbo.Categories WHERE IsActive = 1 ORDER BY CategoryName;", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbCategory.DisplayMember = "CategoryName";
                    cmbCategory.ValueMember = "CategoryId";
                    cmbCategory.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading categories");
            }
        }

        /// <summary>Reloads every tab whenever the owner switches shop.</summary>
        private void RefreshAllTabs()
        {
            if (CurrentShopId <= 0) return;
            LoadProducts();
            LoadOrders();
            LoadStockReport();
            LoadEarnings();
            LoadOffers();
            LoadShopReviews();
        }

        /// <summary>Loads this shop's active products and the offer product picker.</summary>
        private void LoadProducts()
        {
            const string sql = @"
SELECT P.ProductId, P.ProductName, C.CategoryName, P.CategoryId, P.Price, P.StockQuantity, P.Description
FROM dbo.Products P
INNER JOIN dbo.Categories C ON P.CategoryId = C.CategoryId
WHERE P.ShopId = @ShopId AND P.IsActive = 1
ORDER BY P.ProductId DESC;";

            try
            {
                DataTable dt = QueryByShop(sql);
                dgvProducts.DataSource = dt;
                if (dgvProducts.Columns.Contains("CategoryId"))
                    dgvProducts.Columns["CategoryId"].Visible = false;

                cmbOfferProduct.DisplayMember = "ProductName";
                cmbOfferProduct.ValueMember = "ProductId";
                cmbOfferProduct.DataSource = dt.Copy();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading products");
            }
        }

        /// <summary>Loads per-shop order lines and shows details of the first order.</summary>
        private void LoadOrders()
        {
            if (CurrentShopId <= 0) return;

            const string sql = @"
SELECT SO.ShopOrderId, SO.OrderId, U.FullName AS CustomerName, O.OrderDate,
       O.DeliveryMethod, SO.ShopTotal, SO.CommissionAmount, SO.ShopEarning, SO.DeliveryStatus
FROM dbo.ShopOrders SO
INNER JOIN dbo.Orders O ON SO.OrderId = O.OrderId
INNER JOIN dbo.Users U ON O.CustomerId = U.UserId
WHERE SO.ShopId = @ShopId
ORDER BY SO.ShopOrderId DESC;";

            try
            {
                DataTable dt = QueryByShop(sql);
                dgvOrders.DataSource = dt;

                if (dt.Rows.Count > 0)
                    LoadOrderItems(Convert.ToInt32(dt.Rows[0]["ShopOrderId"]));
                else
                    dgvOrderItems.DataSource = null;
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading orders");
            }
        }

        /// <summary>Loads the purchased items of one ShopOrder (shop-verified).</summary>
        private void LoadOrderItems(int shopOrderId)
        {
            const string sql = @"
SELECT OI.OrderItemId, P.ProductName, OI.Quantity, OI.UnitPrice, OI.DiscountAmount, OI.LineTotal
FROM dbo.OrderItems OI
INNER JOIN dbo.Products P ON OI.ProductId = P.ProductId
INNER JOIN dbo.ShopOrders SO ON OI.ShopOrderId = SO.ShopOrderId
WHERE OI.ShopOrderId = @ShopOrderId AND SO.ShopId = @ShopId
ORDER BY OI.OrderItemId;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ShopOrderId", SqlDbType.Int).Value = shopOrderId;
                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvOrderItems.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading order items");
            }
        }

        /// <summary>Lists products at or below the low-stock threshold.</summary>
        private void LoadStockReport()
        {
            const string sql = @"
SELECT P.ProductId, P.ProductName, P.StockQuantity,
       CASE WHEN P.StockQuantity <= @Threshold THEN 'LOW STOCK' ELSE 'OK' END AS StockStatus
FROM dbo.Products P
WHERE P.ShopId = @ShopId AND P.IsActive = 1
ORDER BY P.StockQuantity ASC;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                    cmd.Parameters.Add("@Threshold", SqlDbType.Int).Value = (int)numThreshold.Value;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvStock.DataSource = dt;

                        // Visible alert banner (demo requirement): count products at
                        // or below the threshold and shout it in the bar. The grid
                        // above already marks each row LOW STOCK/OK; this label is
                        // the firing alarm when the list is non-empty.
                        int lowCount = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            if (Convert.ToString(row["StockStatus"]) == "LOW STOCK")
                                lowCount++;
                        }
                        lblLowStockAlert.Text = lowCount > 0
                            ? "⚠ LOW STOCK ALERT: " + lowCount + " product(s) at or below " +
                              (int)numThreshold.Value + " pcs — order more stock!"
                            : "✓ All products are above the low-stock threshold.";
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading the stock report");
            }
        }

        /// <summary>
        /// Loads earnings/commission rows and totals the earned (confirmed,
        /// delivered or picked up) shop orders.
        /// </summary>
        private void LoadEarnings()
        {
            const string sql = @"
SELECT SO.ShopOrderId, SO.OrderId, SO.ShopTotal, SO.CommissionRate, SO.CommissionAmount, SO.ShopEarning, SO.DeliveryStatus
FROM dbo.ShopOrders SO
WHERE SO.ShopId = @ShopId
ORDER BY SO.ShopOrderId DESC;";

            try
            {
                DataTable dt = QueryByShop(sql);
                dgvEarnings.DataSource = dt;

                // Only fulfilled orders count toward the summary numbers.
                decimal net = 0, comm = 0;
                foreach (DataRow r in dt.Rows)
                {
                    string status = r["DeliveryStatus"]?.ToString();
                    bool isCountable = status == "Delivered" || status == "PickedUp" || status == "Confirmed";
                    if (isCountable)
                    {
                        net += Convert.ToDecimal(r["ShopEarning"]);
                        comm += Convert.ToDecimal(r["CommissionAmount"]);
                    }
                }
                lblTotalEarnings.Text = "Net Earnings: " + net.ToString("N2") + " BDT";
                lblTotalCommission.Text = "Commission: " + comm.ToString("N2") + " BDT";

                // Keep the monthly chart under the Earnings tab in sync.
                LoadEarningsChart();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading the earnings report");
            }
        }

        /// <summary>Loads discount offers created for this shop's products.</summary>
        private void LoadOffers()
        {
            const string sql = @"
SELECT O.OfferId, P.ProductName, O.OfferTitle, O.DiscountPercentage, O.StartDate, O.EndDate, O.IsActive
FROM dbo.Offers O
INNER JOIN dbo.Products P ON O.ProductId = P.ProductId
WHERE P.ShopId = @ShopId
ORDER BY O.OfferId DESC;";

            try
            {
                dgvOffers.DataSource = QueryByShop(sql);
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading discount offers");
            }
        }

        /// <summary>
        /// Loads customer reviews for this shop's products and updates
        /// the average rating shown in the summary bar.
        /// </summary>
        private void LoadShopReviews()
        {
            const string sql = @"
SELECT R.ReviewId, P.ProductName, U.FullName AS Reviewer,
       R.Rating, R.Comment, R.CreatedAt
FROM dbo.Reviews R
INNER JOIN dbo.Products P ON R.ProductId = P.ProductId
INNER JOIN dbo.Users U ON R.UserId = U.UserId
WHERE P.ShopId = @ShopId
ORDER BY R.CreatedAt DESC;";

            try
            {
                DataTable dt = QueryByShop(sql);
                dgvReviews.DataSource = dt;

                decimal sum = 0;
                foreach (DataRow row in dt.Rows)
                    sum += Convert.ToDecimal(row["Rating"]);

                double average = dt.Rows.Count > 0 ? (double)(sum / dt.Rows.Count) : 0;
                lblReviewSummary.Text = string.Format(
                    "Average Rating: {0:N2}  ({1} reviews)", average, dt.Rows.Count);
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading customer reviews");
            }
        }

        /// <summary>Runs a shop-scoped read query (always binds @ShopId).</summary>
        private DataTable QueryByShop(string sql)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // ---------------- Product CRUD Helpers ----------------

        /// <summary>Validates product inputs and returns parsed price/stock.</summary>
        private bool TryValidateProduct(out decimal price, out int stock)
        {
            price = 0;
            stock = 0;
            if (CurrentShopId <= 0)
            {
                UiMessages.Warning(
                    "No shop is selected. Sign up as a Shop Owner first — " +
                    "a shop is created automatically during sign up.");
                return false;
            }
            if (!(cmbCategory.SelectedValue is int))
            {
                UiMessages.Warning("Please select a category first.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                UiMessages.Warning("Product name is required.");
                txtProductName.Focus();
                return false;
            }
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                UiMessages.Warning("Enter a valid positive price.");
                txtPrice.Focus();
                return false;
            }
            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0)
            {
                UiMessages.Warning("Enter a valid non-negative stock quantity.");
                txtStock.Focus();
                return false;
            }
            return true;
        }

        /// <summary>Resets the product form back to "add new product" mode.</summary>
        private void ClearProductInputs()
        {
            selectedProductId = 0;
            txtProductName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtDescription.Clear();
        }

        // ---------------- Event Handlers ----------------

        /// <summary>
        /// Creates an ADDITIONAL shop for this owner — the top-bar shop
        /// dropdown lists every shop belonging to the owner, so owners
        /// can run several shops (data stays isolated per ShopId).
        /// New shops start pending admin approval (IsApproved = 0),
        /// exactly like shops created during sign-up.
        /// </summary>
        private void btnNewShop_Click(object sender, EventArgs e)
        {
            int ownerId = Session.CurrentUser?.UserId ?? 0;
            if (ownerId <= 0)
            {
                UiMessages.Warning("Please log in again to create a shop.");
                return;
            }

            // Small modal dialog built in code (name + address only).
            using (Form dialog = new Form())
            using (Label lblName = new Label())
            using (Label lblAddress = new Label())
            using (TextBox txtName = new TextBox())
            using (TextBox txtAddress = new TextBox())
            using (Button btnCreate = new Button())
            using (Button btnCancel = new Button())
            {
                dialog.Text = "New Shop";
                dialog.ClientSize = new System.Drawing.Size(420, 200);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = Color.FromArgb(22, 27, 40);

                lblName.Text = "Shop Name";
                lblName.ForeColor = Color.Silver;
                lblName.Location = new Point(16, 14);
                lblName.AutoSize = true;

                txtName.Location = new Point(16, 38);
                txtName.Size = new Size(388, 28);
                txtName.BackColor = Color.FromArgb(34, 41, 60);
                txtName.ForeColor = Color.White;
                txtName.BorderStyle = BorderStyle.FixedSingle;

                lblAddress.Text = "Shop Address";
                lblAddress.ForeColor = Color.Silver;
                lblAddress.Location = new Point(16, 80);
                lblAddress.AutoSize = true;

                txtAddress.Location = new Point(16, 104);
                txtAddress.Size = new Size(388, 28);
                txtAddress.BackColor = Color.FromArgb(34, 41, 60);
                txtAddress.ForeColor = Color.White;
                txtAddress.BorderStyle = BorderStyle.FixedSingle;

                btnCreate.Text = "Create Shop";
                btnCreate.Location = new Point(204, 152);
                btnCreate.Size = new Size(200, 34);
                btnCreate.BackColor = Color.FromArgb(24, 210, 112);
                btnCreate.ForeColor = Color.Black;
                btnCreate.FlatStyle = FlatStyle.Flat;
                btnCreate.DialogResult = DialogResult.OK;

                btnCancel.Text = "Cancel";
                btnCancel.Location = new Point(16, 152);
                btnCancel.Size = new Size(180, 34);
                btnCancel.BackColor = Color.FromArgb(70, 78, 98);
                btnCancel.ForeColor = Color.White;
                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.DialogResult = DialogResult.Cancel;

                dialog.Controls.Add(lblName);
                dialog.Controls.Add(txtName);
                dialog.Controls.Add(lblAddress);
                dialog.Controls.Add(txtAddress);
                dialog.Controls.Add(btnCreate);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnCreate;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                string shopName = txtName.Text.Trim();
                string shopAddress = txtAddress.Text.Trim();
                if (shopName.Length < 2 || shopAddress.Length < 5)
                {
                    UiMessages.Warning("Please enter a shop name (min 2 chars) and a full shop address (min 5 chars).");
                    return;
                }

                const string sql = @"
INSERT INTO dbo.Shops (OwnerId, ShopName, Description, Address, Phone, Email, IsApproved, IsActive)
VALUES (@OwnerId, @ShopName, N'Created from Shop Owner Dashboard', @Address, @Phone, @Email, 0, 1);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                try
                {
                    int newShopId;
                    using (SqlConnection conn = DatabaseConnection.GetConnection())
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@OwnerId", SqlDbType.Int).Value = ownerId;
                        cmd.Parameters.Add("@ShopName", SqlDbType.NVarChar, 150).Value = shopName;
                        cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value = shopAddress;
                        cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                            string.IsNullOrWhiteSpace(Session.CurrentUser.Phone)
                                ? (object)DBNull.Value : Session.CurrentUser.Phone;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value =
                            Session.CurrentUser.Email;
                        conn.Open();
                        newShopId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Reload the dropdown and switch to the new shop.
                    LoadOwnerShops();
                    cmbShop.SelectedValue = newShopId;
                    RefreshAllTabs();

                    UiMessages.Info(
                        "Shop created and pending admin approval. You can add products now — " +
                        "customers will see them once an admin approves this shop.",
                        "New Shop");
                }
                catch (Exception ex)
                {
                    UiMessages.Error(ex, "Creating the shop");
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAllTabs();
        }

        /// <summary>Creates a new product for the selected shop.</summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryValidateProduct(out decimal price, out int stock)) return;

            const string sql = @"
INSERT INTO dbo.Products (ShopId, CategoryId, ProductName, Description, Price, StockQuantity, IsActive)
VALUES (@ShopId, @CategoryId, @Name, @Desc, @Price, @Stock, 1);";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                    cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (int)cmbCategory.SelectedValue;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = txtProductName.Text.Trim();
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value = txtDescription.Text.Trim();
                    cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
                    cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = stock;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClearProductInputs();
                LoadProducts();
                LoadStockReport();
                UiMessages.Info("Product added successfully.");
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Adding the product");
            }
        }

        /// <summary>Updates the product selected in the Products grid.</summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId <= 0)
            {
                UiMessages.Warning("Please select a product from the list first.");
                return;
            }
            if (!TryValidateProduct(out decimal price, out int stock)) return;

            const string sql = @"
UPDATE dbo.Products
SET CategoryId = @CategoryId,
    ProductName = @Name,
    Description = @Desc,
    Price = @Price,
    StockQuantity = @Stock,
    UpdatedAt = SYSDATETIME()
WHERE ProductId = @ProductId AND ShopId = @ShopId;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = selectedProductId;
                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                    cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (int)cmbCategory.SelectedValue;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = txtProductName.Text.Trim();
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 1000).Value = txtDescription.Text.Trim();
                    cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
                    cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = stock;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClearProductInputs();
                LoadProducts();
                LoadStockReport();
                UiMessages.Info("Product updated successfully.");
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Updating the product");
            }
        }

        /// <summary>Soft delete: IsActive = 0 keeps old OrderItems intact.</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId <= 0)
            {
                UiMessages.Warning("Please select a product from the list first.");
                return;
            }
            if (!UiMessages.Confirm("Deactivate this product? Existing orders will be preserved."))
                return;

            const string sql = @"
UPDATE dbo.Products
SET IsActive = 0, UpdatedAt = SYSDATETIME()
WHERE ProductId = @ProductId AND ShopId = @ShopId;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = selectedProductId;
                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ClearProductInputs();
                LoadProducts();
                LoadStockReport();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Deactivating the product");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductInputs();
        }

        /// <summary>Fills the product input fields from the clicked grid row.</summary>
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            cmbCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtPrice.Text = row.Cells["Price"].Value?.ToString();
            txtStock.Text = row.Cells["StockQuantity"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();
        }

        /// <summary>Shows the line items of the currently selected order.</summary>
        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow != null && dgvOrders.CurrentRow.Cells["ShopOrderId"].Value != null)
                LoadOrderItems(Convert.ToInt32(dgvOrders.CurrentRow.Cells["ShopOrderId"].Value));
        }

        private void btnRefreshOrders_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        /// <summary>
        /// Updates the delivery status of one ShopOrder and keeps the parent
        /// Orders.OrderStatus in sync across all shops in that order.
        /// </summary>
        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null || cmbOrderStatus.SelectedItem == null)
            {
                UiMessages.Warning("Select an order and a new status first.");
                return;
            }

            int shopOrderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["ShopOrderId"].Value);
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            string newStatus = cmbOrderStatus.SelectedItem.ToString();

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            const string updateSo = @"
UPDATE dbo.ShopOrders
SET DeliveryStatus = @Status, UpdatedAt = SYSDATETIME()
WHERE ShopOrderId = @ShopOrderId AND ShopId = @ShopId;";

                            using (SqlCommand cmd = new SqlCommand(updateSo, conn, tx))
                            {
                                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = newStatus;
                                cmd.Parameters.Add("@ShopOrderId", SqlDbType.Int).Value = shopOrderId;
                                cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = CurrentShopId;
                                cmd.ExecuteNonQuery();
                            }

                            // Completed when every shop finished; otherwise PartiallyCompleted.
                            const string syncOrder = @"
IF NOT EXISTS (
    SELECT 1 FROM dbo.ShopOrders
    WHERE OrderId = @OrderId AND DeliveryStatus NOT IN ('Delivered', 'PickedUp')
)
    UPDATE dbo.Orders SET OrderStatus = 'Completed' WHERE OrderId = @OrderId;
ELSE IF EXISTS (
    SELECT 1 FROM dbo.ShopOrders
    WHERE OrderId = @OrderId AND DeliveryStatus IN ('Delivered', 'PickedUp')
)
    UPDATE dbo.Orders SET OrderStatus = 'PartiallyCompleted' WHERE OrderId = @OrderId;";

                            using (SqlCommand cmd = new SqlCommand(syncOrder, conn, tx))
                            {
                                cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                            LoadOrders();
                            LoadEarnings();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Updating the order status");
            }
        }

        private void btnRefreshStock_Click(object sender, EventArgs e)
        {
            LoadStockReport();
        }

        /// <summary>Refreshes the Customer Reviews tab on demand.</summary>
        private void btnRefreshReviews_Click(object sender, EventArgs e)
        {
            LoadShopReviews();
        }

        // ---------------- Earnings chart ----------------

        /// <summary>
        /// Loads per-month net earnings (countable statuses only, matching
        /// the summary totals above) and repaints the chart panel.
        /// </summary>
        private void LoadEarningsChart()
        {
            const string sql = @"
SELECT CONVERT(NVARCHAR(7), SO.CreatedAt, 120) AS MonthLabel,
       CAST(SUM(SO.ShopEarning) AS DECIMAL(12,2)) AS Net
FROM dbo.ShopOrders SO
WHERE SO.ShopId = @ShopId
  AND SO.DeliveryStatus IN ('Delivered', 'PickedUp', 'Confirmed')
GROUP BY CONVERT(NVARCHAR(7), SO.CreatedAt, 120)
ORDER BY MIN(SO.CreatedAt);";

            try
            {
                monthlyEarnings.Clear();
                foreach (DataRow row in QueryByShop(sql).Rows)
                {
                    monthlyEarnings.Add(new MonthlyEarning
                    {
                        Month = Convert.ToString(row["MonthLabel"]),
                        Net = Convert.ToDecimal(row["Net"])
                    });
                }
                chartPanel.Invalidate();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading the earnings chart");
            }
        }

        /// <summary>
        /// Draws simple month bars (net earnings) inside chartPanel.
        /// Pure GDI+ painting — no chart library needed. Heights are
        /// scaled to the largest month; values/labels drawn with text.
        /// </summary>
        private void chartPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Font titleFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font smallFont = new Font("Segoe UI", 8.5f))
            {
                g.DrawString("Monthly Net Earnings (Confirmed / Delivered / PickedUp)",
                    titleFont, Brushes.White, 16, 10);

                if (monthlyEarnings.Count == 0)
                {
                    g.DrawString("No earnings yet — completed orders will appear here as bars.",
                        smallFont, Brushes.Silver, 16, 44);
                    return;
                }

                decimal max = 0;
                foreach (MonthlyEarning point in monthlyEarnings)
                    if (point.Net > max) max = point.Net;
                if (max <= 0) max = 1;

                float chartLeft = 24;
                float chartRight = chartPanel.Width - 24;
                float chartTop = 44;
                float chartBottom = chartPanel.Height - 36;
                float slotWidth = (chartRight - chartLeft) / monthlyEarnings.Count;
                float barWidth = Math.Min(70f, slotWidth * 0.6f);

                using (Pen axisPen = new Pen(Color.FromArgb(70, 78, 98)))
                using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(24, 210, 112)))
                {
                    g.DrawLine(axisPen, chartLeft, chartBottom, chartRight, chartBottom);

                    for (int i = 0; i < monthlyEarnings.Count; i++)
                    {
                        MonthlyEarning point = monthlyEarnings[i];
                        float barHeight = (float)(point.Net / max) * (chartBottom - chartTop);
                        float x = chartLeft + (i * slotWidth) + ((slotWidth - barWidth) / 2);
                        float y = chartBottom - barHeight;

                        g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                        string value = point.Net.ToString("N0");
                        SizeF valueSize = g.MeasureString(value, smallFont);
                        g.DrawString(value, smallFont, Brushes.White,
                            x + (barWidth - valueSize.Width) / 2, y - 18);

                        SizeF monthSize = g.MeasureString(point.Month, smallFont);
                        g.DrawString(point.Month, smallFont, Brushes.Silver,
                            x + (barWidth - monthSize.Width) / 2, chartBottom + 4);
                    }
                }
            }
        }

        /// <summary>
        /// Activates a 14-day discount offer for a product and deactivates
        /// any earlier active offer on that same product.
        /// </summary>
        private void btnCreateOffer_Click(object sender, EventArgs e)
        {
            if (!(cmbOfferProduct.SelectedValue is int productId) || string.IsNullOrWhiteSpace(txtOfferTitle.Text))
            {
                UiMessages.Warning("Select a product and enter an offer title.");
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            const string disableSql =
                                "UPDATE dbo.Offers SET IsActive = 0 WHERE ProductId = @ProductId AND IsActive = 1;";
                            using (SqlCommand cmd = new SqlCommand(disableSql, conn, tx))
                            {
                                cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                                cmd.ExecuteNonQuery();
                            }

                            const string insertSql = @"
INSERT INTO dbo.Offers (ProductId, OfferTitle, DiscountPercentage, StartDate, EndDate, IsActive)
VALUES (@ProductId, @Title, @Discount, SYSDATETIME(), DATEADD(DAY, 14, SYSDATETIME()), 1);";

                            using (SqlCommand cmd = new SqlCommand(insertSql, conn, tx))
                            {
                                cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = txtOfferTitle.Text.Trim();
                                cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = numDiscount.Value;
                                cmd.ExecuteNonQuery();
                            }

                            tx.Commit();
                            txtOfferTitle.Clear();
                            LoadOffers();
                            UiMessages.Info("Discount offer activated for 14 days.");
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Activating the discount offer");
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblShop_Click(object sender, EventArgs e)
        {

        }
    }
}
