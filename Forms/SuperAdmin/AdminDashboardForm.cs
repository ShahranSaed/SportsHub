using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SportsHub.Data;
using SportsHub.Helpers;
using SportsHub.Models;

namespace SportsHub.Forms.SuperAdmin
{
    /// <summary>
    /// Super Admin console: shop approval/suspension, platform commission,
    /// low-rated shop alerts, category management and review moderation.
    /// </summary>
    public partial class AdminDashboardForm : Form
    {
        private readonly ShopRepository shops = new ShopRepository();

        // Category currently selected in the Categories tab (0 = new category).
        private int selectedCategoryId = 0;

        public AdminDashboardForm()
        {
            InitializeComponent();

            // Friendly column headers on every tab grid, applied on
            // each data reload (see UiTheme.AttachFriendlyHeaders).
            UiTheme.AttachFriendlyHeaders(gridShops);
            UiTheme.AttachFriendlyHeaders(gridCommission);
            UiTheme.AttachFriendlyHeaders(gridLowRated);
            UiTheme.AttachFriendlyHeaders(gridCategories);
            UiTheme.AttachFriendlyHeaders(gridReviews);
            UiTheme.AttachFriendlyHeaders(gridTopProducts);
        }

        public AdminDashboardForm(User user) : this()
        {
            lblTitle.Text = "Super Admin Dashboard";
            lblWho.Text = user != null
                ? user.FullName + "  |  " + user.RoleTitle
                : "Super Admin";
        }

        /// <summary>Loads all admin reports on form open (never in Designer).</summary>
        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            RefreshAll();
        }

        /// <summary>Refreshes all five admin tabs.</summary>
        private void RefreshAll()
        {
            LoadShops();
            LoadCommissionReport();
            LoadTopProducts();
            LoadLowRatedShops();
            LoadCategories();
            LoadReviews();
        }

        private void LoadShops()
        {
            try { gridShops.DataSource = shops.GetAll(); }
            catch (Exception ex) { UiMessages.Error(ex, "loading or saving data", "Database Error"); }
        }

        /// <summary>
        /// Approves or rejects the shop selected in the grid.
        /// Reject is permanent-ish: ShopRepository.SetApproval(false)
        /// sets IsApproved = 0 AND IsActive = 0 (shop hidden from customers).
        /// For a temporary removal use Suspend instead (ChangeActive).
        /// </summary>
        private void ChangeApproval(bool approve)
        {
            if (gridShops.CurrentRow == null) return;
            int shopId = Convert.ToInt32(gridShops.CurrentRow.Cells["ShopId"].Value);
            string name = gridShops.CurrentRow.Cells["ShopName"].Value?.ToString();
            string action = approve ? "Approve" : "Reject";

            if (!UiMessages.Confirm($"{action} \"{name}\"?"))
                return;

            try
            {
                shops.SetApproval(shopId, approve);
                LoadShops();
            }
            catch (Exception ex) { UiMessages.Error(ex, "loading or saving data", "Database Error"); }
        }

        /// <summary>
        /// Suspends or reactivates a shop WITHOUT changing its approval:
        /// only IsActive flips, so a suspended approved shop comes back
        /// exactly as approved when re-activated.
        /// </summary>
        private void ChangeActive(bool active)
        {
            if (gridShops.CurrentRow == null) return;
            int shopId = Convert.ToInt32(gridShops.CurrentRow.Cells["ShopId"].Value);
            string name = gridShops.CurrentRow.Cells["ShopName"].Value?.ToString();
            string action = active ? "Activate" : "Suspend";

            if (!UiMessages.Confirm($"{action} \"{name}\"?"))
                return;

            try
            {
                const string sql = "UPDATE dbo.Shops SET IsActive = @IsActive WHERE ShopId = @ShopId;";
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = active;
                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = shopId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadShops();
            }
            catch (Exception ex) { UiMessages.Error(ex, "loading or saving data", "Database Error"); }
        }

        /// <summary>Platform commission earned from completed/delivered shop orders.</summary>
        private void LoadCommissionReport()
        {
            const string sql = @"
SELECT S.ShopId, S.ShopName,
       COUNT(SO.ShopOrderId) AS CompletedOrders,
       SUM(SO.ShopTotal) AS GrossSales,
       SUM(SO.CommissionAmount) AS CommissionEarned,
       SUM(SO.ShopEarning) AS ShopNetEarning
FROM dbo.ShopOrders SO
INNER JOIN dbo.Shops S ON SO.ShopId = S.ShopId
WHERE SO.DeliveryStatus IN ('Delivered', 'PickedUp')
GROUP BY S.ShopId, S.ShopName
ORDER BY CommissionEarned DESC;";

            gridCommission.DataSource = QueryTable(sql);
        }

        /// <summary>Best-selling products across the platform (units sold + revenue from order lines).</summary>
        private void LoadTopProducts()
        {
            const string sql = @"
SELECT TOP 10 P.ProductName, S.ShopName,
       SUM(OI.Quantity) AS UnitsSold,
       CAST(SUM(OI.LineTotal) AS DECIMAL(12,2)) AS Revenue
FROM dbo.OrderItems OI
INNER JOIN dbo.Products P ON P.ProductId = OI.ProductId
INNER JOIN dbo.ShopOrders SO ON SO.ShopOrderId = OI.ShopOrderId
INNER JOIN dbo.Shops S ON S.ShopId = SO.ShopId
GROUP BY P.ProductName, S.ShopName
ORDER BY Revenue DESC;";

            gridTopProducts.DataSource = QueryTable(sql);
        }

        /// <summary>Lists shops whose average customer rating is below 2.5.</summary>
        private void LoadLowRatedShops()
        {
            const string sql = @"
SELECT S.ShopId, S.ShopName,
       COUNT(R.ReviewId) AS ReviewCount,
       AVG(CAST(R.Rating AS DECIMAL(4,2))) AS AvgRating
FROM dbo.Shops S
INNER JOIN dbo.Products P ON S.ShopId = P.ShopId
INNER JOIN dbo.Reviews R ON P.ProductId = R.ProductId
GROUP BY S.ShopId, S.ShopName
HAVING AVG(CAST(R.Rating AS DECIMAL(4,2))) < 2.5;";

            gridLowRated.DataSource = QueryTable(sql);
        }

        private void LoadCategories()
        {
            const string sql = @"
SELECT CategoryId, CategoryName, Description, IsActive
FROM dbo.Categories
ORDER BY CategoryName;";

            gridCategories.DataSource = QueryTable(sql);
        }

        private void LoadReviews()
        {
            const string sql = @"
SELECT R.ReviewId, P.ProductName, U.FullName AS Reviewer, R.Rating, R.Comment, R.CreatedAt
FROM dbo.Reviews R
INNER JOIN dbo.Products P ON R.ProductId = P.ProductId
INNER JOIN dbo.Users U ON R.UserId = U.UserId
ORDER BY R.CreatedAt DESC;";

            gridReviews.DataSource = QueryTable(sql);
        }

        /// <summary>Runs a read-only report query and returns an empty table on failure.</summary>
        private DataTable QueryTable(string sql)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "loading or saving data", "Database Error");
                return new DataTable();
            }
        }

        // ---------- event handlers ----------

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (UiMessages.Confirm("Do you want to log out?", "Logout"))
                Close();
        }

        private void btnApprove_Click(object sender, EventArgs e) { ChangeApproval(true); }
        private void btnReject_Click(object sender, EventArgs e) { ChangeApproval(false); }
        private void btnSuspend_Click(object sender, EventArgs e) { ChangeActive(false); }
        private void btnActivate_Click(object sender, EventArgs e) { ChangeActive(true); }
        private void btnRefreshShops_Click(object sender, EventArgs e) { LoadShops(); }
        private void btnRefreshCommission_Click(object sender, EventArgs e) { LoadCommissionReport(); }
        private void btnRefreshTopProducts_Click(object sender, EventArgs e) { LoadTopProducts(); }
        private void btnRefreshLowRated_Click(object sender, EventArgs e) { LoadLowRatedShops(); }
        private void btnRefreshReviews_Click(object sender, EventArgs e) { LoadReviews(); }

        private void gridCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridCategories.Rows[e.RowIndex];
            selectedCategoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString();
            txtCategoryDesc.Text = row.Cells["Description"].Value?.ToString();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                UiMessages.Warning("Enter a category name first.");
                return;
            }

            const string sql = @"
INSERT INTO dbo.Categories (CategoryName, Description, IsActive)
VALUES (@Name, @Desc, 1);";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = txtCategoryName.Text.Trim();
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = txtCategoryDesc.Text.Trim();
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                txtCategoryName.Clear();
                txtCategoryDesc.Clear();
                selectedCategoryId = 0;
                LoadCategories();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Adding the category");
            }
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId <= 0 || string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                UiMessages.Warning("Select a category and enter a name first.");
                return;
            }

            const string sql = @"
UPDATE dbo.Categories
SET CategoryName = @Name, Description = @Desc
WHERE CategoryId = @Id;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = selectedCategoryId;
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = txtCategoryName.Text.Trim();
                    cmd.Parameters.Add("@Desc", SqlDbType.NVarChar, 500).Value = txtCategoryDesc.Text.Trim();
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCategories();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Updating the category");
            }
        }

        /// <summary>
        /// Soft-deletes the selected category (IsActive = 0). The category
        /// disappears from shop-owner/customer lists, but existing products
        /// keep their CategoryId, so order history stays intact.
        /// (The admin grid still shows inactive rows, marked IsActive = 0.)
        /// </summary>
        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId <= 0)
            {
                UiMessages.Warning("Select a category from the list first.");
                return;
            }
            if (!UiMessages.Confirm(
                    "Deactivate this category? It will no longer be offered for new products.",
                    "Delete Category"))
                return;

            try
            {
                const string sql = "UPDATE dbo.Categories SET IsActive = 0 WHERE CategoryId = @Id;";
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = selectedCategoryId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                txtCategoryName.Clear();
                txtCategoryDesc.Clear();
                selectedCategoryId = 0;
                LoadCategories();
                UiMessages.Info("Category deleted (deactivated).");
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Deleting the category");
            }
        }

        private void btnDeleteReview_Click(object sender, EventArgs e)
        {
            if (gridReviews.CurrentRow == null) return;
            int reviewId = Convert.ToInt32(gridReviews.CurrentRow.Cells["ReviewId"].Value);

            if (!UiMessages.Confirm("Delete selected review?"))
                return;

            const string sql = "DELETE FROM dbo.Reviews WHERE ReviewId = @Id;";
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reviewId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadReviews();
        }
    }
}
