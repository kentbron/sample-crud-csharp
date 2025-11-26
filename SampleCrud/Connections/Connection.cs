using System.Data.SqlClient;

namespace SampleCrud.Connections
{
    public static class Connection
    {
        public static SqlConnection conn;
        private static string connStr = "Server=MSI\\SQLEXPRESS;Database=MyProductDB;Trusted_Connection=True;Encrypt=False;";

        public static void DB()
        {
            conn = new SqlConnection(connStr);
            conn.Open();
        }
    }
}
