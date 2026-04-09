using Microsoft.Data.SqlClient;

namespace GestionFacturationApp
{
    internal class SqlDataAdapteur
    {
        private string query;
        private SqlConnection con;

        public SqlDataAdapteur(string query, SqlConnection con)
        {
            this.query = query;
            this.con = con;
        }

        public static implicit operator SqlDataAdapteur(SqlCommand v)
        {
            throw new NotImplementedException();
        }
    }
}