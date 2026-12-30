using System.Windows.Forms;

namespace SportsHub.Models
{
    // Base class for every logged-in person.
    // It is abstract: you can not write new User().
    // Login flow (polymorphism): UserRepository.Login reads the Role
    // column and creates the matching subclass (AdminUser /
    // ShopOwnerUser / CustomerUser). LoginForm then simply calls
    // user.CreateDashboard() — no if/else chain on roles needed.
    public abstract class User
    {
        public int UserId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        // Role name exactly as stored in the Users table
        public string Role { get; set; }

        // Text shown to the person, for example "Super Admin"
        public abstract string RoleTitle { get; }

        // Each role opens its own dashboard (polymorphism)
        public abstract Form CreateDashboard();
    }
}