
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace SportsHub.Data
{
    /// <summary>
    /// Single place that knows HOW to connect to the database.
    /// The actual server/login values live in App.config
    /// (connection string "SportsHubConnection"), so changing the
    /// server or password never requires recompiling the code.
    /// Currently it uses the dedicated SQL login "sportshub"
    /// (Mixed Mode must be enabled on the server); Integrated
    /// Security alone fails when Visual Studio runs elevated,
    /// because the AzureAD token then cannot be matched to a login.
    /// </summary>
    public static class DatabaseConnection
    {
        // Reads (and validates) the connection string on every use,
        // so a missing entry fails fast with a clear message.
        private static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings =
                    ConfigurationManager.ConnectionStrings[
                        "SportsHubConnection"
                    ];

                if (settings == null)
                {
                    throw new ConfigurationErrorsException(
                        "SportsHubConnection was not found in App.config."
                    );
                }

                return settings.ConnectionString;
            }
        }

        // Returns a NEW (still closed) connection object.
        // Callers must Open() it and dispose it with "using" —
        // SqlClient pooling reuses the physical connection underneath.
        //
        // The password normally comes from App.config (fine for a local
        // demo). For a slightly safer setup it can be overridden WITHOUT
        // recompiling by setting the SPORTSHUB_DB_PASSWORD environment
        // variable before launching the app — useful if the config file
        // is shared/committed. Only the password is overridden; server,
        // database and user still come from App.config.
        public static SqlConnection GetConnection()
        {
            string passwordOverride =
                Environment.GetEnvironmentVariable("SPORTSHUB_DB_PASSWORD");

            if (string.IsNullOrEmpty(passwordOverride))
                return new SqlConnection(ConnectionString);

            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder(ConnectionString);
            builder.Password = passwordOverride;
            return new SqlConnection(builder.ConnectionString);
        }
    }
}
