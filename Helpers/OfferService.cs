using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using SportsHub.Data;

namespace SportsHub.Helpers
{
    /// <summary>
    /// Reads currently active discount offers and computes discounted
    /// product prices. When several offers exist for one product, only
    /// the highest active discount is applied.
    /// </summary>
    public static class OfferService
    {
        /// <summary>
        /// Returns ProductId -> highest active DiscountPercentage.
        /// Offers outside their StartDate/EndDate window are ignored.
        /// </summary>
        public static Dictionary<int, decimal> GetActiveDiscounts()
        {
            Dictionary<int, decimal> discounts = new Dictionary<int, decimal>();

            const string sql = @"
SELECT ProductId, MAX(DiscountPercentage) AS DiscountPercentage
FROM dbo.Offers
WHERE IsActive = 1
  AND StartDate <= SYSDATETIME()
  AND EndDate >= SYSDATETIME()
GROUP BY ProductId;";

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable table = new DataTable();
                da.Fill(table);

                foreach (DataRow row in table.Rows)
                {
                    discounts[System.Convert.ToInt32(row["ProductId"])] =
                        System.Convert.ToDecimal(row["DiscountPercentage"]);
                }
            }

            return discounts;
        }

        /// <summary>
        /// Computes the discount for one order line.
        /// OrderItems.LineTotal = (Quantity * UnitPrice) - DiscountAmount,
        /// so DiscountAmount is the total discount of the whole line.
        /// </summary>
        public static decimal GetLineDiscount(
            int productId,
            decimal unitPrice,
            int quantity,
            Dictionary<int, decimal> activeDiscounts)
        {
            if (unitPrice <= 0 || quantity <= 0)
                return 0;

            decimal percent;
            if (activeDiscounts == null || !activeDiscounts.TryGetValue(productId, out percent))
                return 0;

            // Round the per-unit discounted price to 2 decimals (money).
            decimal discountPerUnit = System.Math.Round(unitPrice * percent / 100m, 2);
            return discountPerUnit * quantity;
        }
    }
}
