using System.Windows.Forms;
using SportsHub.Forms.ShopOwner;

namespace SportsHub.Models
{
    // Business owner/seller. Stored as Role = 'ShopOwner'.
    // Creates products, offers and order updates for his own shop
    // (ShopOwnerDashboardForm).
    public class ShopOwnerUser : User
    {
        // Convenience info about the owner's shop. The dashboard itself
        // re-queries Shops by OwnerId (LoadOwnerShops) and filters every
        // query by the selected ShopId — that is the data-isolation rule:
        // one owner can never see another owner's products or orders.
        public int ShopId { get; set; }

        public string ShopName { get; set; }

        public override string RoleTitle
        {
            get { return "Shop Owner"; }
        }

        public override Form CreateDashboard()
        {
            return new ShopOwnerDashboardForm(this);
        }
    }
}