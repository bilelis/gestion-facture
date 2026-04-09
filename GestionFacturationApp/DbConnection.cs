using Microsoft.Data.SqlClient;

namespace GestionFacturationApp
{
    public class DbConnection
    {
        private string cs = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=FacturationFournisseur;Integrated Security=True;TrustServerCertificate=True";

        public DbConnection()
        {
            
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(cs);
        }
    }
}