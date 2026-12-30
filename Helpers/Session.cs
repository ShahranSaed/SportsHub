using SportsHub.Models;

namespace SportsHub.Helpers
{
    // One shared copy for the whole program: who is logged in right now.
    // Set by LoginForm after a successful login; every dashboard reads
    // CurrentUser.UserId to filter its queries (e.g. a shop owner only
    // sees his own shops/products). Cleared on logout — nothing is
    // written to disk, so restarting the app always starts logged out.
    public static class Session
    {
        public static User CurrentUser { get; set; }

        // Called after any dashboard closes (logout).
        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}