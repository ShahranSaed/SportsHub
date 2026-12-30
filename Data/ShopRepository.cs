using System.Data;
using System.Data.SqlClient;

namespace SportsHub.Data
{
    /// <summary>
    /// Shop listing and approval, used only by the Super Admin dashboard.
    /// Shop owners never see other shops' rows through this class.
    /// </summary>
    public class ShopRepository
    {
        /// <summary>
        /// Returns all shops with a display Status computed in SQL:
        /// IsActive = 0 -> "Rejected", IsApproved = 1 -> "Approved",
        /// otherwise "Pending" (registered, waiting for admin decision).
        /// Pending shops can already receive products from their owner,
        /// but customers only see them after approval.
        /// </summary>
        public DataTable GetAll()
        {
            string query = @"
SELECT S.ShopId, S.ShopName, U.FullName AS Owner, S.Address, S.Phone,
       CASE WHEN S.IsActive = 0 THEN 'Rejected'
            WHEN S.IsApproved = 1 THEN 'Approved'
            ELSE 'Pending' END AS Status
FROM dbo.Shops S
INNER JOIN dbo.Users U ON U.UserId = S.OwnerId
ORDER BY S.IsApproved, S.CreatedAt DESC;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // true = approve, false = reject.
        // IMPORTANT: one UPDATE sets BOTH flags to the same value —
        // approve  -> IsApproved = 1 AND IsActive = 1 (shop goes live)
        // reject   -> IsApproved = 0 AND IsActive = 0 (shop disappears)
        // This is different from Suspend (AdminDashboardForm.ChangeActive),
        // which only flips IsActive and keeps the approval decision.
        public void SetApproval(int shopId, bool approve)
        {
            string query =
                "UPDATE dbo.Shops SET IsApproved = @Value, IsActive = @Value " +
                "WHERE ShopId = @ShopId;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Value", SqlDbType.Bit).Value = approve;
                command.Parameters.Add("@ShopId", SqlDbType.Int).Value = shopId;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}