using Microsoft.Data.SqlClient;

namespace PrepOrder.BDD
{
    internal static class Connexion
    {
        private const string ConnectionStringEnvironmentVariable = "PREORDER_SQLSERVER_CONNECTION_STRING";

        private const string DefaultConnectionString =
			"Server=localhost;Database=prepOrder;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        //localhost\\MSSQLSERVER01
        //CAMPUS47
        //Autres Server pour se connecter à la BDD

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
