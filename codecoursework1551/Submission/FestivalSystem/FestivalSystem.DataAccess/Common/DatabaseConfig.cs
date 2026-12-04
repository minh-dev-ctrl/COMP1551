using Microsoft.Data.SqlClient;

namespace FestivalSystem.DataAccess
{
    /// <summary>
    /// Keeps the database connection string in ONE place.
    /// Every repository asks this class for a connection, so if the
    /// server or password changes, we only edit this file.
    /// </summary>
    public static class DatabaseConfig
    {
        // Server=localhost,1433 : SQL Server running in Docker (port 1433)
        // TrustServerCertificate : needed because the Docker container uses a self-signed certificate
        private const string ConnectionString =
            "Server=localhost,1433;" +
            "Database=FestivalDB;" +
            "User Id=sa;" +
            "Password=MySqlClass@2026;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;";

        /// <summary>Creates a NEW connection object (not opened yet).</summary>
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        /// <summary>
        /// Tries to open the connection and read the number of people.
        /// Returns true if everything works; the message explains the result.
        /// Used to check the setup, and later to show a friendly error at startup.
        /// </summary>
        public static bool TestConnection(out string message)
        {
            try
            {
                using var connection = CreateConnection();
                connection.Open();

                using var command = new SqlCommand("SELECT COUNT(*) FROM Person;", connection);
                int total = (int)command.ExecuteScalar()!;

                message = $"Connected successfully. Number of people in database: {total}";
                return true;
            }
            catch (SqlException ex)
            {
                // SqlException = any error coming from SQL Server (wrong password, server down...)
                message = "Cannot connect to the database: " + ex.Message;
                return false;
            }
        }
    }
}