using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SportsHub.Helpers
{
    /// <summary>
    /// One shared colour palette for the whole application.
    /// Designer files keep literal colours so Visual Studio can parse them,
    /// while runtime code uses these constants for consistency.
    /// </summary>
    public static class UiTheme
    {
        // --- page/panel backgrounds (dark blue-grey) ---
        public static readonly Color Background = Color.FromArgb(14, 18, 28);
        public static readonly Color Panel = Color.FromArgb(22, 27, 40);
        public static readonly Color Surface = Color.FromArgb(24, 29, 43);
        // --- header bars ---
        public static readonly Color Header = Color.FromArgb(16, 140, 82);
        public static readonly Color DarkHeader = Color.FromArgb(5, 7, 16);
        // --- brand green + status colours ---
        public static readonly Color Accent = Color.FromArgb(24, 210, 112);
        public static readonly Color AccentDark = Color.FromArgb(20, 170, 90);
        public static readonly Color Mint = Color.FromArgb(125, 255, 190);
        public static readonly Color Input = Color.FromArgb(34, 41, 60);
        public static readonly Color AuthInput = Color.FromArgb(23, 24, 37);
        public static readonly Color Text = Color.White;
        public static readonly Color Muted = Color.Silver;
        // --- DataGridView colours (StyleGrid below) ---
        public static readonly Color GridHeader = Color.FromArgb(35, 43, 64);
        public static readonly Color GridLine = Color.FromArgb(45, 54, 77);
        public static readonly Color Danger = Color.FromArgb(190, 55, 65);
        public static readonly Color Warning = Color.FromArgb(215, 130, 20);
        public static readonly Color Info = Color.FromArgb(36, 123, 160);
        public static readonly Color Neutral = Color.FromArgb(70, 78, 98);
        public static readonly Color StatusError = Color.OrangeRed;

        /// <summary>Creates the standard Segoe UI font used by the application.</summary>
        public static Font Font(float size = 9.5f, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        /// <summary>Applies the standard dark grid style to a DataGridView.</summary>
        public static void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ForeColor = Text;
            grid.GridColor = GridLine;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 28;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ColumnHeadersHeight = 30;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle();
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            grid.ColumnHeadersDefaultCellStyle.Font = Font(9.5f, FontStyle.Bold);

            grid.DefaultCellStyle = new DataGridViewCellStyle();
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = AccentDark;
            grid.DefaultCellStyle.SelectionForeColor = Text;
        }

        /// <summary>Applies the flat coloured button style used on action bars.</summary>
        public static void StyleButton(Button button, Color fill, Color fore)
        {
            button.BackColor = fill;
            button.FlatStyle = FlatStyle.Flat;
            button.ForeColor = fore;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        /// <summary>Adds the hand cursor to third-party buttons (e.g. Guna2Button).</summary>
        public static void StyleCursor(Control button)
        {
            button.Cursor = Cursors.Hand;
        }

        // ----------------------------------------------------------------
        // Friendly grid headers.
        // Grids are bound to DataTables, so by default the column headers
        // are the raw DB column names (ShopTotal, CommissionAmount...).
        // This dictionary maps the names used by our queries to readable
        // labels. Unknown columns keep their original name.
        // ----------------------------------------------------------------
        private static readonly Dictionary<string, string> FriendlyHeaders =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "ProductId", "ID" }, { "ProductName", "Product" },
                { "ShopId", "Shop ID" }, { "ShopName", "Shop" },
                { "CategoryId", "Category ID" }, { "CategoryName", "Category" },
                { "Price", "Price (BDT)" }, { "EffectivePrice", "Discounted Price" },
                { "DiscountPercentage", "Discount %" }, { "StockQuantity", "Stock" },
                { "Description", "Description" },
                { "CartItemId", "Cart ID" }, { "Quantity", "Qty" },
                { "LineTotal", "Line Total (BDT)" }, { "UnitPrice", "Unit Price (BDT)" },
                { "DiscountAmount", "Discount (BDT)" },
                { "OrderId", "Order ID" }, { "ShopOrderId", "Shop Order ID" },
                { "OrderItemId", "Item ID" }, { "OrderDate", "Date" },
                { "CustomerName", "Customer" }, { "ShopTotal", "Shop Total (BDT)" },
                { "CommissionRate", "Commission %" }, { "CommissionAmount", "Commission (BDT)" },
                { "ShopEarning", "Shop Earning (BDT)" }, { "ShopNetEarning", "Shop Net (BDT)" },
                { "DeliveryStatus", "Delivery Status" }, { "OrderStatus", "Order Status" },
                { "DeliveryMethod", "Delivery" }, { "StockStatus", "Status" },
                { "OfferId", "Offer ID" }, { "OfferTitle", "Title" },
                { "StartDate", "Start" }, { "EndDate", "End" }, { "IsActive", "Active" },
                { "ReviewId", "Review ID" }, { "Reviewer", "Reviewer" },
                { "Rating", "Rating" }, { "Comment", "Comment" }, { "CreatedAt", "Date" },
                { "FullName", "Name" }, { "Owner", "Owner" }, { "Address", "Address" },
                { "Phone", "Phone" }, { "Status", "Status" },
                { "CompletedOrders", "Completed Orders" }, { "GrossSales", "Gross Sales (BDT)" },
                { "CommissionEarned", "Commission (BDT)" },
                { "ReviewCount", "Reviews" }, { "AvgRating", "Avg Rating" },
                { "CategoryIcon", "" }, { "CatBuys", "Category Buys" },
                { "UnitsSold", "Units Sold" }, { "Revenue", "Revenue (BDT)" },
            };

        /// <summary>
        /// Subscribes to DataBindingComplete so friendly headers are applied
        /// every time this grid's DataSource is (re)loaded. Call once per
        /// grid from the form constructor.
        /// </summary>
        public static void AttachFriendlyHeaders(DataGridView grid)
        {
            if (grid == null) return;
            grid.DataBindingComplete += (sender, e) => ApplyFriendlyHeaders(grid);
        }

        private static void ApplyFriendlyHeaders(DataGridView grid)
        {
            foreach (DataGridViewColumn column in grid.Columns)
            {
                string header;
                if (FriendlyHeaders.TryGetValue(column.Name, out header))
                    column.HeaderText = header;
            }
        }
    }
}
