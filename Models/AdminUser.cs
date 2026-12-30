using System.Windows.Forms;
using SportsHub.Forms.SuperAdmin;

namespace SportsHub.Models
{
    // Platform owner (Super Admin). Stored as Role = 'Admin'.
    // Manages shop approvals, commissions, categories and reviews
    // for the whole marketplace (AdminDashboardForm).
    public class AdminUser : User
    {
        public override string RoleTitle
        {
            get { return "Super Admin"; }
        }

        public override Form CreateDashboard()
        {
            return new AdminDashboardForm(this);
        }
    }
}