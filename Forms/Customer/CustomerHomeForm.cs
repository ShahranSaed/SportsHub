using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SportsHub.Data;
using SportsHub.Helpers;
using SportsHub.Models;

namespace SportsHub.Forms.Customer
{
    /// <summary>
    /// Customer storefront: browse/filter products with active discounts,
    /// manage the shopping cart, place orders, view order history and write reviews.
    /// </summary>
    public partial class CustomerHomeForm : Form
    {
        // Category thumbnails (Assets\<category>.png copied next to the exe
        // by the .csproj Content items), cached: filename -> image (or null).
        private readonly Dictionary<string, Image> categoryImages =
            new Dictionary<string, Image>();

        // Printable invoice for the most recent successful checkout.
        // Filled in BtnCheckout_Click just before COMMIT; printed by
        // PrintInvoice() (PrintPreviewDialog -> Print). Null until the
        // first order of this session, so the menu item stays disabled.
        private string invoiceText;

        public CustomerHomeForm()
        {
            InitializeComponent();

            // Shared button polish (colours match the Designer file).
            UiTheme.StyleButton(btnSearch, UiTheme.Accent, Color.Black);
            UiTheme.StyleButton(btnCheckout, UiTheme.Accent, Color.Black);
            UiTheme.StyleButton(btnAddToCart, UiTheme.Info, Color.White);
            UiTheme.StyleButton(btnSubmitReview, UiTheme.Accent, Color.Black);

            // Friendly column headers (ShopTotal -> "Shop Total (BDT)" etc.)
            // for every grid, applied on each data reload.
            UiTheme.AttachFriendlyHeaders(dgvProducts);
            UiTheme.AttachFriendlyHeaders(dgvCart);
            UiTheme.AttachFriendlyHeaders(dgvMyOrders);
            UiTheme.AttachFriendlyHeaders(dgvMyReviews);
            UiTheme.AttachFriendlyHeaders(dgvRecommended);
        }

        /// <summary>Opens the storefront for a logged-in customer.</summary>
        public CustomerHomeForm(User user) : this()
        {
            if (user != null)
            {
                Session.CurrentUser = user;
                lblUser.Text = "Welcome, " + user.FullName;
            }
        }

        /// <summary>
        /// Loads all customer data on form open.
        /// The DesignMode guard prevents SQL calls while Visual Studio shows the Designer.
        /// </summary>
        private void CustomerHomeForm_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadCategories();
            LoadProducts();
            LoadCart();
            LoadMyOrders();
            LoadReviewProducts();
            LoadMyReviews();
            LoadRecommended();
        }

        // ---------------- Data loading ----------------

        /// <summary>Fills the category filter with active categories plus "All Categories".</summary>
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

                    DataRow allRow = dt.NewRow();
                    allRow["CategoryId"] = 0;
                    allRow["CategoryName"] = "All Categories";
                    dt.Rows.InsertAt(allRow, 0);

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

        /// <summary>
        /// Loads approved products from approved shops.
        /// OUTER APPLY attaches the best currently active offer so discounted
        /// prices are visible before checkout.
        /// </summary>
        private void LoadProducts()
        {
            const string sql = @"
SELECT P.ProductId, P.ProductName, S.ShopName, C.CategoryName,
       CASE C.CategoryName
           WHEN N'Cricket' THEN N'🏏' WHEN N'Football' THEN N'⚽'
           WHEN N'Badminton' THEN N'🏸' WHEN N'Fitness' THEN N'🏋'
           WHEN N'Sports Wear' THEN N'👕' ELSE N'⭐'
       END AS CategoryIcon,
       P.Price,
       P.Description,
       ISNULL(A.DiscountPercentage, 0) AS DiscountPercentage,
       CAST(P.Price - ROUND(P.Price * ISNULL(A.DiscountPercentage, 0) / 100.0, 2) AS DECIMAL(10,2)) AS EffectivePrice,
       P.StockQuantity,
       ISNULL(R.AvgRating, 0) AS AvgRating,
       ISNULL(R.ReviewCount, 0) AS ReviewCount
FROM dbo.Products P
INNER JOIN dbo.Shops S ON P.ShopId = S.ShopId
INNER JOIN dbo.Categories C ON P.CategoryId = C.CategoryId
OUTER APPLY
(
    SELECT MAX(O.DiscountPercentage) AS DiscountPercentage
    FROM dbo.Offers O
    WHERE O.ProductId = P.ProductId
      AND O.IsActive = 1
      AND O.StartDate <= SYSDATETIME()
      AND O.EndDate >= SYSDATETIME()
) A
OUTER APPLY
(
    SELECT CAST(AVG(CAST(RV.Rating AS DECIMAL(4,2))) AS DECIMAL(4,2)) AS AvgRating,
           COUNT(*) AS ReviewCount
    FROM dbo.Reviews RV
    WHERE RV.ProductId = P.ProductId
) R
WHERE P.IsActive = 1 AND S.IsActive = 1 AND S.IsApproved = 1
  AND (@Keyword = '' OR P.ProductName LIKE @Keyword OR P.Description LIKE @Keyword)
  AND (@CategoryId = 0 OR P.CategoryId = @CategoryId)
  AND (@MinPrice IS NULL OR P.Price >= @MinPrice)
  AND (@MaxPrice IS NULL OR P.Price <= @MaxPrice)
  AND (@DiscountOnly = 0 OR ISNULL(A.DiscountPercentage, 0) > 0)
ORDER BY
  CASE @Sort WHEN 1 THEN CAST(P.Price - ROUND(P.Price * ISNULL(A.DiscountPercentage, 0) / 100.0, 2) AS DECIMAL(10,2)) END ASC,
  CASE @Sort WHEN 2 THEN CAST(P.Price - ROUND(P.Price * ISNULL(A.DiscountPercentage, 0) / 100.0, 2) AS DECIMAL(10,2)) END DESC,
  CASE @Sort WHEN 4 THEN ISNULL(A.DiscountPercentage, 0) END DESC,
  CASE @Sort WHEN 5 THEN ISNULL(R.AvgRating, 0) END DESC,
  CASE WHEN @Sort = 3 THEN P.ProductName END ASC,
  P.ProductName;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    string kw = txtSearch.Text.Trim();
                    cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 150).Value =
                        string.IsNullOrEmpty(kw) ? string.Empty : "%" + kw + "%";

                    int catId = cmbCategory.SelectedValue is int id ? id : 0;
                    cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = catId;

                    decimal? minP = decimal.TryParse(cmbMinPrice.SelectedItem?.ToString(), out decimal mn) ? mn : (decimal?)null;
                    decimal? maxP = decimal.TryParse(cmbMaxPrice.SelectedItem?.ToString(), out decimal mx) ? mx : (decimal?)null;

                    cmd.Parameters.Add("@MinPrice", SqlDbType.Decimal).Value = (object)minP ?? DBNull.Value;
                    cmd.Parameters.Add("@MaxPrice", SqlDbType.Decimal).Value = (object)maxP ?? DBNull.Value;

                    // Advanced filters from the second filter row:
                    // sort dropdown (0=Featured ... 5=Top Rated, matches
                    // the CASE @Sort ordering in the SQL above) and the
                    // Discount-only checkbox.
                    int sortIndex = cmbSort.SelectedIndex < 0 ? 0 : cmbSort.SelectedIndex;
                    cmd.Parameters.Add("@Sort", SqlDbType.Int).Value = sortIndex;
                    cmd.Parameters.Add("@DiscountOnly", SqlDbType.Int).Value =
                        chkDiscountOnly.Checked ? 1 : 0;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvProducts.DataSource = dt;

                        // ProductId is needed for Add to Cart, but is not useful to display.
                        if (dgvProducts.Columns.Contains("ProductId"))
                            dgvProducts.Columns["ProductId"].Visible = false;

                        // Search autocomplete: suggest the product names of
                        // the current result set while typing (Append mode
                        // completes the text inline; Search button applies it).
                        AutoCompleteStringCollection suggestions =
                            new AutoCompleteStringCollection();
                        foreach (DataRow row in dt.Rows)
                            suggestions.Add(Convert.ToString(row["ProductName"]));
                        txtSearch.AutoCompleteMode = AutoCompleteMode.Append;
                        txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        txtSearch.AutoCompleteCustomSource = suggestions;

                        // Thumbnail column (image on the left, name beside it).
                        AttachProductImages(dgvProducts, dt);

                        // Empty storefront: tell the customer why instead of
                        // leaving a blank grid with no explanation.
                        lblProducts.Text = dt.Rows.Count == 0
                            ? "Available Products  (none yet — a shop owner has to add products first)"
                            : "Available Products";
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading products");
            }
        }

        /// <summary>Loads cart items with the discount applied to each line.</summary>
        private void LoadCart()
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0) return;

            const string sql = @"
SELECT CI.CartItemId, P.ProductId, P.ProductName, CI.Quantity, P.Price,
       CAST(P.Price - ROUND(P.Price * ISNULL(A.DiscountPercentage, 0) / 100.0, 2) AS DECIMAL(10,2)) AS EffectivePrice,
       CAST((CI.Quantity * P.Price) -
            (CI.Quantity * ROUND(P.Price * ISNULL(A.DiscountPercentage, 0) / 100.0, 2)) AS DECIMAL(10,2)) AS LineTotal
FROM dbo.CartItems CI
INNER JOIN dbo.Products P ON CI.ProductId = P.ProductId
OUTER APPLY
(
    SELECT MAX(O.DiscountPercentage) AS DiscountPercentage
    FROM dbo.Offers O
    WHERE O.ProductId = P.ProductId
      AND O.IsActive = 1
      AND O.StartDate <= SYSDATETIME()
      AND O.EndDate >= SYSDATETIME()
) A
WHERE CI.UserId = @UserId;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvCart.DataSource = dt;

                        if (dgvCart.Columns.Contains("CartItemId")) dgvCart.Columns["CartItemId"].Visible = false;
                        if (dgvCart.Columns.Contains("ProductId")) dgvCart.Columns["ProductId"].Visible = false;

                        decimal total = 0;
                        foreach (DataRow row in dt.Rows)
                            total += Convert.ToDecimal(row["LineTotal"]);
                        lblCartTotal.Text = "Total: " + total.ToString("N2") + " BDT";
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading your cart");
            }
        }

        /// <summary>
        /// Recommendation engine (simple, SQL-based): ranks not-yet-bought
        /// in-stock products by (1) categories this customer already bought
        /// from, then (2) biggest active discount, then (3) average rating.
        /// CatBuys shows how many items the customer bought in that category.
        /// With no purchase history it degrades to "top deals + top rated".
        /// </summary>
        private void LoadRecommended()
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0) return;

            const string sql = @"
SELECT TOP 12 P.ProductId, P.ProductName, S.ShopName, C.CategoryName, P.Price,
       ISNULL(A.DiscountPercentage, 0) AS DiscountPercentage,
       CAST(P.Price - ROUND(P.Price * ISNULL(A.DiscountPercentage, 0) / 100.0, 2) AS DECIMAL(10,2)) AS EffectivePrice,
       P.StockQuantity,
       ISNULL(R.AvgRating, 0) AS AvgRating,
       ISNULL(Buy.CatBuys, 0) AS CatBuys
FROM dbo.Products P
INNER JOIN dbo.Shops S ON P.ShopId = S.ShopId
INNER JOIN dbo.Categories C ON P.CategoryId = C.CategoryId
OUTER APPLY
(
    SELECT MAX(O.DiscountPercentage) AS DiscountPercentage
    FROM dbo.Offers O
    WHERE O.ProductId = P.ProductId AND O.IsActive = 1
      AND O.StartDate <= SYSDATETIME() AND O.EndDate >= SYSDATETIME()
) A
OUTER APPLY
(
    SELECT CAST(AVG(CAST(RV.Rating AS DECIMAL(4,2))) AS DECIMAL(4,2)) AS AvgRating
    FROM dbo.Reviews RV WHERE RV.ProductId = P.ProductId
) R
OUTER APPLY
(
    SELECT COUNT(*) AS CatBuys
    FROM dbo.OrderItems OI
    INNER JOIN dbo.ShopOrders SO ON OI.ShopOrderId = SO.ShopOrderId
    INNER JOIN dbo.Orders O ON SO.OrderId = O.OrderId
    WHERE O.CustomerId = @UserId
      AND OI.ProductId IN (SELECT ProductId FROM dbo.Products WHERE CategoryId = P.CategoryId)
) Buy
WHERE P.IsActive = 1 AND S.IsActive = 1 AND S.IsApproved = 1 AND P.StockQuantity > 0
  AND P.ProductId NOT IN
  (
      SELECT OI.ProductId
      FROM dbo.OrderItems OI
      INNER JOIN dbo.ShopOrders SO ON OI.ShopOrderId = SO.ShopOrderId
      INNER JOIN dbo.Orders O ON SO.OrderId = O.OrderId
      WHERE O.CustomerId = @UserId
  )
ORDER BY CASE WHEN ISNULL(Buy.CatBuys, 0) > 0 THEN 0 ELSE 1 END,
         ISNULL(A.DiscountPercentage, 0) DESC,
         ISNULL(R.AvgRating, 0) DESC,
         P.ProductName;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvRecommended.DataSource = dt;
                        if (dgvRecommended.Columns.Contains("ProductId"))
                            dgvRecommended.Columns["ProductId"].Visible = false;
                        AttachProductImages(dgvRecommended, dt);
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading recommendations");
            }
        }

        /// <summary>Shows the customer's orders split by shop with delivery status.</summary>
        private void LoadMyOrders()
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0) return;

            const string sql = @"
SELECT O.OrderId, O.OrderDate, S.ShopName, SO.ShopTotal,
       SO.CommissionAmount, SO.ShopEarning, SO.DeliveryStatus, O.OrderStatus
FROM dbo.Orders O
INNER JOIN dbo.ShopOrders SO ON O.OrderId = SO.OrderId
INNER JOIN dbo.Shops S ON SO.ShopId = S.ShopId
WHERE O.CustomerId = @UserId
ORDER BY O.OrderId DESC, SO.ShopOrderId DESC;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvMyOrders.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading your orders");
            }
        }

        /// <summary>
        /// Fills the review product list with products this customer has
        /// actually PURCHASED (via OrderItems). Products never bought
        /// cannot be reviewed — that prevents fake reviews. A customer
        /// without orders simply gets an empty list.
        /// </summary>
        private void LoadReviewProducts()
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0) return;

            const string sql = @"
SELECT DISTINCT P.ProductId, P.ProductName
FROM dbo.OrderItems OI
INNER JOIN dbo.ShopOrders SO ON OI.ShopOrderId = SO.ShopOrderId
INNER JOIN dbo.Orders O ON SO.OrderId = O.OrderId
INNER JOIN dbo.Products P ON OI.ProductId = P.ProductId
WHERE O.CustomerId = @UserId AND P.IsActive = 1
ORDER BY P.ProductName;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // UNION ALL may contain duplicate product IDs; keep the first (purchased) one.
                        DataTable unique = dt.Clone();
                        List<int> seen = new List<int>();
                        foreach (DataRow row in dt.Rows)
                        {
                            int id = Convert.ToInt32(row["ProductId"]);
                            if (!seen.Contains(id))
                            {
                                seen.Add(id);
                                unique.ImportRow(row);
                            }
                        }

                        cmbReviewProduct.DisplayMember = "ProductName";
                        cmbReviewProduct.ValueMember = "ProductId";
                        cmbReviewProduct.DataSource = unique;
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading review products");
            }
        }

        /// <summary>Loads the reviews written by the current customer.</summary>
        private void LoadMyReviews()
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0) return;

            const string sql = @"
SELECT R.ReviewId, P.ProductName, R.Rating, R.Comment, R.CreatedAt
FROM dbo.Reviews R
INNER JOIN dbo.Products P ON R.ProductId = P.ProductId
WHERE R.UserId = @UserId
ORDER BY R.CreatedAt DESC;";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvMyReviews.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Loading your reviews");
            }
        }

        // ---------------- Event handlers ----------------

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        /// <summary>Sort dropdown / Discount-only checkbox changed: reload products immediately.</summary>
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DesignMode) return;
            LoadProducts();
        }

        // Checkbox has its own conventionally-named handler (so double-clicking
        // it in the Designer navigates here); it shares the reload logic above.
        private void chkDiscountOnly_CheckedChanged(object sender, EventArgs e)
        {
            cmbSort_SelectedIndexChanged(sender, e);
        }

        // ---------------- product images & details popup ----------------

        /// <summary>
        /// Returns the cached thumbnail for a category
        /// (Assets\cricket.png etc. next to the exe), or null if the
        /// category/file is unknown (cell simply stays blank).
        /// </summary>
        private Image GetCategoryImage(string category)
        {
            string fileName;
            switch ((category ?? string.Empty).Trim().ToLower())
            {
                case "cricket": fileName = "cricket.png"; break;
                case "football": fileName = "football.png"; break;
                case "badminton": fileName = "badminton.png"; break;
                case "fitness": fileName = "fitness.png"; break;
                case "sports wear": fileName = "sportswear.png"; break;
                default: return null;
            }

            Image cached;
            if (categoryImages.TryGetValue(fileName, out cached))
                return cached;

            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Assets", fileName);
            Image image = File.Exists(path) ? Image.FromFile(path) : null;
            categoryImages[fileName] = image;
            return image;
        }

        /// <summary>
        /// Inserts the thumbnail column at the far left of a product grid
        /// (product name stays right beside it) and fills each row with
        /// its category image. Called after every (re)bind because
        /// assigning DataSource recreates the grid columns.
        /// </summary>
        private void AttachProductImages(DataGridView grid, DataTable dt)
        {
            if (!grid.Columns.Contains("ProductImage"))
            {
                DataGridViewImageColumn imageColumn = new DataGridViewImageColumn();
                imageColumn.Name = "ProductImage";
                imageColumn.HeaderText = string.Empty;
                imageColumn.Width = 64;
                imageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
                grid.Columns.Insert(0, imageColumn);
            }

            grid.RowTemplate.Height = 54; // tall enough for the thumbnails

            foreach (DataGridViewRow row in grid.Rows)
                row.Cells["ProductImage"].Value =
                    GetCategoryImage(Convert.ToString(row.Cells["CategoryName"].Value));
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ShowDetailsIfImageClicked(dgvProducts, e);
        }

        private void dgvRecommended_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ShowDetailsIfImageClicked(dgvRecommended, e);
        }

        /// <summary>Opens the details popup only when the IMAGE cell was clicked.</summary>
        private void ShowDetailsIfImageClicked(DataGridView grid, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !grid.Columns.Contains("ProductImage")) return;
            if (e.ColumnIndex != grid.Columns["ProductImage"].Index) return;
            ShowProductDetails(grid.Rows[e.RowIndex]);
        }

        private static string CellText(DataGridViewRow row, string column)
        {
            return row.Cells[column].Value == null
                ? string.Empty
                : Convert.ToString(row.Cells[column].Value);
        }

        /// <summary>
        /// Product details popup (built in code): big image on top, then
        /// shop/category/prices/stock/rating/description, with working
        /// Add to Cart and Close buttons.
        /// </summary>
        private void ShowProductDetails(DataGridViewRow row)
        {
            int productId = Convert.ToInt32(row.Cells["ProductId"].Value);
            string name = CellText(row, "ProductName");
            string shop = CellText(row, "ShopName");
            string category = CellText(row, "CategoryName");
            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
            decimal discount = RowDiscount(row);
            decimal effective = Convert.ToDecimal(row.Cells["EffectivePrice"].Value);
            int stock = Convert.ToInt32(row.Cells["StockQuantity"].Value);
            decimal rating = row.Cells["AvgRating"] == null ? 0m : Convert.ToDecimal(row.Cells["AvgRating"].Value);
            int reviewCount = (row.Cells["ReviewCount"] == null || row.Cells["ReviewCount"].Value == null)
                ? 0 : Convert.ToInt32(row.Cells["ReviewCount"].Value);
            string description = row.Cells["Description"] == null
                ? string.Empty : CellText(row, "Description");

            System.Text.StringBuilder lines = new System.Text.StringBuilder();
            lines.AppendLine("Shop: " + shop);
            lines.AppendLine("Category: " + category);
            lines.AppendLine("Price: " + price.ToString("N2") + " BDT");
            if (discount > 0)
            {
                lines.AppendLine("Discount: " + discount.ToString("N2") + "%");
                lines.AppendLine("Discounted Price: " + effective.ToString("N2") + " BDT");
            }
            lines.AppendLine("Stock: " + stock + " pcs");
            lines.AppendLine("Rating: " + rating.ToString("N2") + " / 5 (" + reviewCount + " reviews)");
            lines.AppendLine();
            lines.AppendLine("Description:");
            lines.AppendLine(description.Length == 0 ? "(no description)" : description);

            using (Form dialog = new Form())
            using (PictureBox picture = new PictureBox())
            using (Label lblDetails = new Label())
            using (Button btnAdd = new Button())
            using (Button btnClose = new Button())
            {
                dialog.Text = name;
                dialog.ClientSize = new Size(520, 660);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = Color.FromArgb(14, 18, 28);

                picture.Image = GetCategoryImage(category);
                picture.SizeMode = PictureBoxSizeMode.Zoom;
                picture.BackColor = Color.FromArgb(22, 27, 40);
                picture.Location = new Point(130, 16);
                picture.Size = new Size(260, 260);

                lblDetails.Text = lines.ToString();
                lblDetails.ForeColor = Color.White;
                lblDetails.Font = new Font("Segoe UI", 11);
                lblDetails.Location = new Point(24, 292);
                lblDetails.Size = new Size(472, 270);
                lblDetails.TextAlign = ContentAlignment.TopLeft;

                btnAdd.Text = "Add to Cart";
                btnAdd.Location = new Point(16, 592);
                btnAdd.Size = new Size(240, 40);
                btnAdd.BackColor = Color.FromArgb(24, 210, 112);
                btnAdd.ForeColor = Color.Black;
                btnAdd.FlatStyle = FlatStyle.Flat;
                btnAdd.UseVisualStyleBackColor = false;
                btnAdd.Click += (sender, args) =>
                {
                    int userId = Session.CurrentUser?.UserId ?? 0;
                    if (userId <= 0 || productId <= 0) return;
                    const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.CartItems WHERE UserId = @UserId AND ProductId = @ProductId)
    UPDATE dbo.CartItems SET Quantity = Quantity + 1 WHERE UserId = @UserId AND ProductId = @ProductId;
ELSE
    INSERT INTO dbo.CartItems (UserId, ProductId, Quantity) VALUES (@UserId, @ProductId, 1);";
                    try
                    {
                        using (SqlConnection conn = DatabaseConnection.GetConnection())
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                            cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                        LoadCart();
                        dialog.Close();
                        UiMessages.Info("Added to cart.");
                    }
                    catch (Exception ex)
                    {
                        UiMessages.Error(ex, "Adding the product to your cart");
                    }
                };

                btnClose.Text = "Close";
                btnClose.Location = new Point(264, 592);
                btnClose.Size = new Size(240, 40);
                btnClose.BackColor = Color.FromArgb(70, 78, 98);
                btnClose.ForeColor = Color.White;
                btnClose.FlatStyle = FlatStyle.Flat;
                btnClose.UseVisualStyleBackColor = false;
                btnClose.DialogResult = DialogResult.Cancel;

                dialog.Controls.Add(picture);
                dialog.Controls.Add(lblDetails);
                dialog.Controls.Add(btnAdd);
                dialog.Controls.Add(btnClose);
                dialog.AcceptButton = btnAdd;
                dialog.CancelButton = btnClose;

                dialog.ShowDialog(this);
            }
        }

        private static decimal RowDiscount(DataGridViewRow row)
        {
            object value = row.Cells["DiscountPercentage"].Value;
            return value == null ? 0m : Convert.ToDecimal(value);
        }

        /// <summary>Adds the selected RECOMMENDED product to the cart (same upsert as the main grid).</summary>
        private void btnAddRecommended_Click(object sender, EventArgs e)
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0 || dgvRecommended.CurrentRow == null)
            {
                UiMessages.Warning("Please select a recommended product first.");
                return;
            }

            int productId = Convert.ToInt32(dgvRecommended.CurrentRow.Cells["ProductId"].Value);

            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.CartItems WHERE UserId = @UserId AND ProductId = @ProductId)
    UPDATE dbo.CartItems SET Quantity = Quantity + 1 WHERE UserId = @UserId AND ProductId = @ProductId;
ELSE
    INSERT INTO dbo.CartItems (UserId, ProductId, Quantity) VALUES (@UserId, @ProductId, 1);";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Adding the product to your cart");
            }
        }

        /// <summary>Adds the selected product to the cart (or increments its quantity).</summary>
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0 || dgvProducts.CurrentRow == null)
            {
                UiMessages.Warning("Please select a product first.");
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);

            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.CartItems WHERE UserId = @UserId AND ProductId = @ProductId)
    UPDATE dbo.CartItems SET Quantity = Quantity + 1 WHERE UserId = @UserId AND ProductId = @ProductId;
ELSE
    INSERT INTO dbo.CartItems (UserId, ProductId, Quantity) VALUES (@UserId, @ProductId, 1);";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Adding the product to your cart");
            }
        }

        // ---------- cart quantity helpers ----------

        /// <summary>CartItemId of the selected cart row, or 0 when nothing is selected.</summary>
        private int SelectedCartItemId()
        {
            return dgvCart.CurrentRow != null &&
                   dgvCart.CurrentRow.Cells["CartItemId"].Value != null
                ? Convert.ToInt32(dgvCart.CurrentRow.Cells["CartItemId"].Value)
                : 0;
        }

        /// <summary>
        /// Changes the quantity of the selected cart line by +/-1.
        /// Minus at quantity 1 removes the line entirely.
        /// </summary>
        private void ChangeSelectedCartQuantity(int delta)
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            int cartItemId = SelectedCartItemId();
            if (userId <= 0 || cartItemId <= 0)
            {
                UiMessages.Warning("Select an item in your cart first.");
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    if (delta > 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE dbo.CartItems SET Quantity = Quantity + 1 " +
                            "WHERE CartItemId = @Id AND UserId = @UserId;", conn))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = cartItemId;
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Decrement only while quantity stays above 1...
                        int updated;
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE dbo.CartItems SET Quantity = Quantity - 1 " +
                            "WHERE CartItemId = @Id AND UserId = @UserId AND Quantity > 1;", conn))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = cartItemId;
                            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                            updated = cmd.ExecuteNonQuery();
                        }

                        // ...otherwise the line had quantity 1: remove it.
                        if (updated == 0)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM dbo.CartItems WHERE CartItemId = @Id AND UserId = @UserId;", conn))
                            {
                                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = cartItemId;
                                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Updating your cart");
            }
        }

        private void btnQtyPlus_Click(object sender, EventArgs e) => ChangeSelectedCartQuantity(1);
        private void btnQtyMinus_Click(object sender, EventArgs e) => ChangeSelectedCartQuantity(-1);

        /// <summary>Removes the selected line from the cart completely.</summary>
        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            int cartItemId = SelectedCartItemId();
            if (userId <= 0 || cartItemId <= 0)
            {
                UiMessages.Warning("Select an item in your cart first.");
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM dbo.CartItems WHERE CartItemId = @Id AND UserId = @UserId;", conn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = cartItemId;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Removing the cart item");
            }
        }

        /// <summary>
        /// Places a single order with one ShopOrder per shop and OrderItems rows.
        /// Active offers are applied as line discounts using OfferService so the
        /// computed LineTotal column matches the total shown in the cart.
        /// </summary>
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0) return;

            // Delivery details come from the cart footer controls:
            // HomeDelivery needs an address and costs 100 BDT;
            // Pickup is free and needs no address.
            string deliveryMethod = cmbDeliveryMethod.SelectedItem != null
                ? cmbDeliveryMethod.SelectedItem.ToString()
                : "HomeDelivery";
            string deliveryAddress = txtDeliveryAddress.Text.Trim();
            if (deliveryMethod == "HomeDelivery" && deliveryAddress.Length == 0)
            {
                UiMessages.Warning("Please enter your delivery address (or choose Pickup).", "Checkout");
                txtDeliveryAddress.Focus();
                return;
            }
            decimal deliveryCharge = deliveryMethod == "Pickup" ? 0m : 100m;

            try
            {
                Dictionary<int, decimal> activeDiscounts = OfferService.GetActiveDiscounts();

                using (SqlConnection conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Read cart rows with the shop each product belongs to.
                            // UPDLOCK: lock cart+product rows until COMMIT so two
                            // simultaneous checkouts cannot both pass the stock
                            // check below and oversell the same product.
                            const string cartSql = @"
SELECT CI.ProductId, CI.Quantity, P.ShopId, P.ProductName, P.Price, P.StockQuantity
FROM dbo.CartItems CI WITH (UPDLOCK)
INNER JOIN dbo.Products P WITH (UPDLOCK) ON CI.ProductId = P.ProductId
WHERE CI.UserId = @UserId;";

                            DataTable cart = new DataTable();
                            using (SqlCommand cmd = new SqlCommand(cartSql, conn, tx))
                            {
                                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                                    da.Fill(cart);
                            }

                            if (cart.Rows.Count == 0)
                            {
                                UiMessages.Info("Your cart is empty.", "Checkout");
                                tx.Rollback();
                                return;
                            }

                            // 2. Validate stock and calculate discounted totals.
                            decimal subtotal = 0;
                            Dictionary<int, decimal> shopTotals = new Dictionary<int, decimal>();

                            foreach (DataRow r in cart.Rows)
                            {
                                int qty = Convert.ToInt32(r["Quantity"]);
                                int stock = Convert.ToInt32(r["StockQuantity"]);
                                if (qty > stock)
                                {
                                    UiMessages.Warning("Insufficient stock for one or more items.", "Checkout");
                                    tx.Rollback();
                                    return;
                                }

                                int productId = Convert.ToInt32(r["ProductId"]);
                                int shopId = Convert.ToInt32(r["ShopId"]);
                                decimal price = Convert.ToDecimal(r["Price"]);
                                decimal discount = OfferService.GetLineDiscount(productId, price, qty, activeDiscounts);
                                decimal lineTotal = (qty * price) - discount;

                                subtotal += lineTotal;
                                if (!shopTotals.ContainsKey(shopId)) shopTotals[shopId] = 0;
                                shopTotals[shopId] += lineTotal;
                            }

                            // 3. Insert the parent order.
                            const string orderSql = @"
INSERT INTO dbo.Orders (CustomerId, SubTotal, DeliveryCharge, DeliveryMethod, DeliveryAddress, OrderStatus)
VALUES (@CustomerId, @SubTotal, @Charge, @Method, @Address, 'Pending');
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            int orderId;
                            using (SqlCommand cmd = new SqlCommand(orderSql, conn, tx))
                            {
                                cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = userId;
                                cmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = subtotal;
                                cmd.Parameters.Add("@Charge", SqlDbType.Decimal).Value = deliveryCharge;
                                cmd.Parameters.Add("@Method", SqlDbType.NVarChar, 30).Value = deliveryMethod;
                                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value =
                                    deliveryAddress.Length == 0 ? (object)DBNull.Value : deliveryAddress;
                                orderId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 4. Create one ShopOrder per shop (used for commission/earnings).
                            Dictionary<int, int> shopOrderIds = new Dictionary<int, int>();
                            foreach (KeyValuePair<int, decimal> pair in shopTotals)
                            {
                                const string soSql = @"
INSERT INTO dbo.ShopOrders (OrderId, ShopId, ShopTotal, CommissionRate, DeliveryStatus)
VALUES (@OrderId, @ShopId, @ShopTotal, 10, 'Pending');
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                                using (SqlCommand cmd = new SqlCommand(soSql, conn, tx))
                                {
                                    cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                                    cmd.Parameters.Add("@ShopId", SqlDbType.Int).Value = pair.Key;
                                    cmd.Parameters.Add("@ShopTotal", SqlDbType.Decimal).Value = pair.Value;
                                    shopOrderIds[pair.Key] = Convert.ToInt32(cmd.ExecuteScalar());
                                }
                            }

                            // 5. Insert order lines, store discounts and decrement stock.
                            foreach (DataRow r in cart.Rows)
                            {
                                int productId = Convert.ToInt32(r["ProductId"]);
                                int shopId = Convert.ToInt32(r["ShopId"]);
                                int qty = Convert.ToInt32(r["Quantity"]);
                                decimal price = Convert.ToDecimal(r["Price"]);
                                decimal discount = OfferService.GetLineDiscount(productId, price, qty, activeDiscounts);

                                const string oiSql = @"
INSERT INTO dbo.OrderItems (ShopOrderId, ProductId, Quantity, UnitPrice, DiscountAmount)
VALUES (@ShopOrderId, @ProductId, @Quantity, @UnitPrice, @DiscountAmount);";

                                using (SqlCommand cmd = new SqlCommand(oiSql, conn, tx))
                                {
                                    cmd.Parameters.Add("@ShopOrderId", SqlDbType.Int).Value = shopOrderIds[shopId];
                                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                                    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = qty;
                                    cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = price;
                                    cmd.Parameters.Add("@DiscountAmount", SqlDbType.Decimal).Value = discount;
                                    cmd.ExecuteNonQuery();
                                }

                                // Guarded decrement: only succeeds if stock is
                                // still sufficient at UPDATE time (second line
                                // of defence after the UPDLOCK read above).
                                const string stockSql = @"
UPDATE dbo.Products
SET StockQuantity = StockQuantity - @Qty, UpdatedAt = SYSDATETIME()
WHERE ProductId = @ProductId AND StockQuantity >= @Qty;";

                                using (SqlCommand cmd = new SqlCommand(stockSql, conn, tx))
                                {
                                    cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = qty;
                                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                                    if (cmd.ExecuteNonQuery() == 0)
                                        throw new InvalidOperationException(
                                            "Insufficient stock for a cart item.");
                                }
                            }

                            // 6. Clear the cart and finish the transaction.
                            using (SqlCommand cmd = new SqlCommand(
                                "DELETE FROM dbo.CartItems WHERE UserId = @UserId;", conn, tx))
                            {
                                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                                cmd.ExecuteNonQuery();
                            }

                            // 7. Build the printable invoice BEFORE commit-info is
                            // lost (cart rows are cleared by the commit below).
                            invoiceText = BuildInvoiceText(orderId, cart, shopTotals, subtotal, deliveryCharge);
                            btnPrintInvoice.Enabled = true;

                            tx.Commit();
                            UiMessages.Info("Order #" + orderId + " placed successfully! Use Print Invoice to preview/print it.", "Checkout");
                            LoadProducts();
                            LoadCart();
                            LoadMyOrders();
                            LoadRecommended();
                        }
                        catch (Exception ex)
                        {
                            tx.Rollback();
                            UiMessages.Error(ex, "Placing your order", "Checkout Error");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Placing your order", "Checkout Error");
            }
        }

        /// <summary>
        /// Submits or updates the customer's rating/comment for a product.
        /// One review per (customer, product) is kept to avoid duplicates.
        /// </summary>
        private void btnSubmitReview_Click(object sender, EventArgs e)
        {
            int userId = Session.CurrentUser?.UserId ?? 0;
            if (userId <= 0 || !(cmbReviewProduct.SelectedValue is int productId))
            {
                UiMessages.Warning("Please select a product to review.");
                return;
            }

            int rating = (int)numRating.Value;
            string comment = txtReviewComment.Text.Trim();

            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.Reviews WHERE ProductId = @ProductId AND UserId = @UserId)
    UPDATE dbo.Reviews
    SET Rating = @Rating, Comment = @Comment, CreatedAt = SYSDATETIME()
    WHERE ProductId = @ProductId AND UserId = @UserId;
ELSE
    INSERT INTO dbo.Reviews (ProductId, UserId, Rating, Comment)
    VALUES (@ProductId, @UserId, @Rating, @Comment);";

            try
            {
                using (SqlConnection conn = DatabaseConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@Rating", SqlDbType.Int).Value = rating;
                    cmd.Parameters.Add("@Comment", SqlDbType.NVarChar, 1000).Value =
                        comment.Length == 0 ? (object)DBNull.Value : comment;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                txtReviewComment.Clear();
                UiMessages.Info("Thank you! Your review has been saved.");
                LoadMyReviews();
            }
            catch (Exception ex)
            {
                UiMessages.Error(ex, "Saving your review");
            }
        }

        private void lblCategoryFilter_Click(object sender, EventArgs e)
        {

        }

        // ---------------- printable invoice ----------------

        /// <summary>
        /// Builds the plain-text invoice for a just-placed order from the
        /// cart rows read inside the checkout transaction (before commit
        /// clears the cart). Called in BtnCheckout_Click step 7.
        /// </summary>
        private string BuildInvoiceText(
            int orderId,
            DataTable cart,
            Dictionary<int, decimal> shopTotals,
            decimal subtotal,
            decimal deliveryCharge)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==================================================");
            sb.AppendLine("                 SPORTSHUB — INVOICE");
            sb.AppendLine("==================================================");
            sb.AppendLine("Invoice No. : INV-" + orderId.ToString("000000"));
            sb.AppendLine("Order ID    : #" + orderId);
            sb.AppendLine("Date        : " + DateTime.Now.ToString("dd MMM yyyy  hh:mm tt"));
            sb.AppendLine("Customer    : " + (Session.CurrentUser != null ? Session.CurrentUser.FullName : ""));
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine("Items:");
            // NOTE: cart already carries ProductName from the checkout query
            // (step 1 of BtnCheckout_Click), and discounts were computed
            // once into the same DataTable — reuse them, no extra DB hits.
            DataTable cartView = cart;
            foreach (DataRow r in cartView.Rows)
            {
                string pname = r.Table.Columns.Contains("ProductName")
                    ? Convert.ToString(r["ProductName"])
                    : ("Product #" + Convert.ToInt32(r["ProductId"]));
                int qty = Convert.ToInt32(r["Quantity"]);
                decimal price = Convert.ToDecimal(r["Price"]);
                decimal disc = r.Table.Columns.Contains("DiscountAmount")
                    ? Convert.ToDecimal(r["DiscountAmount"]) : 0m;
                decimal line = (qty * price) - disc;
                sb.AppendLine("  " + pname);
                sb.AppendLine("    " + qty + " x " + price.ToString("N2") +
                              " BDT" + (disc > 0 ? "  (-" + disc.ToString("N2") + " discount)" : "") +
                              "  =  " + line.ToString("N2") + " BDT");
            }
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine("SubTotal        : " + subtotal.ToString("N2") + " BDT");
            sb.AppendLine("Delivery Charge : " + deliveryCharge.ToString("N2") + " BDT");
            sb.AppendLine("TOTAL           : " + (subtotal + deliveryCharge).ToString("N2") + " BDT");
            sb.AppendLine("==================================================");
            sb.AppendLine("Thank you for shopping with SportsHub!");
            sb.AppendLine("Delivery will update in My Orders (per-shop status).");
            sb.AppendLine("==================================================");
            return sb.ToString();
        }

        /// <summary>Prints the last invoice via PrintPreviewDialog (Print button inside the preview).</summary>
        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(invoiceText))
            {
                UiMessages.Info("Place an order first — its invoice will appear here.", "Print Invoice");
                return;
            }
            PrintInvoice();
        }

        private void PrintInvoice()
        {
            using (PrintDocument doc = new PrintDocument())
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                doc.DocumentName = "SportsHub Invoice";
                doc.PrintPage += (sender, args) =>
                {
                    using (Font font = new Font("Consolas", 11))
                    {
                        args.Graphics.DrawString(invoiceText, font, Brushes.Black,
                            args.MarginBounds.Left, args.MarginBounds.Top);
                    }
                    args.HasMorePages = false;
                };
                preview.Document = doc;
                preview.Width = 900;
                preview.Height = 700;
                preview.ShowDialog(this);
            }
        }
    }
}
