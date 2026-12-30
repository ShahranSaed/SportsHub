using System;
using System.Threading;
using System.Windows.Forms;
using SportsHub.Forms.Auth;
using SportsHub.Forms.SuperAdmin;
using SportsHub.Helpers;
using SportsHub.Services;

namespace SportsHub
{
    internal static class Program
    {
        /// <summary>
        /// Application entry point.
        /// First run opens AdminSetupForm; normal runs start at LoginForm.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Catch unexpected UI errors so the app shows a clear message
            // instead of silently closing.
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            AdminService adminService = new AdminService();

            try
            {
                // First run: no Super Admin exists yet.
                if (!adminService.HasConfiguredAdmin())
                {
                    Application.Run(new AdminSetupForm());

                    // Setup window was closed without creating an admin.
                    if (!adminService.HasConfiguredAdmin())
                        return;
                }
            }
            catch (Exception ex)
            {
                // HasConfiguredAdmin() throws when the DB is unreachable
                // (wrong server, SQL auth not enabled, DB in SINGLE_USER
                // mode, ...). That is exactly the "Database Connection
                // Error" startup dialog — fix the DB/connection, not code.
                UiMessages.Error(ex, "Starting SportsHub", "Database Connection Error");
                return;
            }

            // Normal start: LoginForm handles authentication and routing.
            Application.Run(new LoginForm());
        }

        // Unexpected exception on the UI thread.
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            UiMessages.Error(e.Exception, "An unexpected error occurred");
        }

        // Unexpected exception on a background thread.
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            UiMessages.Error(ex, "An unexpected error occurred");
        }
    }
}
