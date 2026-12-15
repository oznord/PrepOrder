using Microsoft.Data.SqlClient;

namespace PrepOrder.BDD
{
    internal static class Connexion
    {
        private const string ConnectionStringEnvironmentVariable = "PREORDER_SQLSERVER_CONNECTION_STRING";

        //private const string DefaultConnectionString =
		//	"Server=localhost\\MSSQLSERVER01;Database=prepOrder;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        private const string DefaultConnectionString =
            "Server=CAMPUS47;Database=prepOrder;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";



        public static SqlConnection CreateConnection()
        {
            string connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable)
                ?? DefaultConnectionString;

            return new SqlConnection(connectionString);
        }

        public static async Task<SqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
        {
            SqlConnection connection = CreateConnection();

            try
            {
                await connection.OpenAsync(cancellationToken);
                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}
