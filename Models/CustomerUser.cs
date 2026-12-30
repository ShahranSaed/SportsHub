using System.Windows.Forms;
using SportsHub.Forms.Customer;

namespace SportsHub.Models
{
    // Buyer. Stored as Role = 'Customer'.
    // Browses approved shops' products, carts, checkout,
    // order history and reviews (CustomerHomeForm).
    public class CustomerUser : User
    {
        public override string RoleTitle
        {
            get { return "Customer"; }
        }

        public override Form CreateDashboard()
        {
            return new CustomerHomeForm(this);
        }
    }
}