using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using SampleCrud.Connections;

namespace SampleCrud.DBHelper
{
    public static class DBhelper
    {
        public static void FillGrid(string query, DataGridView dgv)
        {
            try
            {
                Connection.DB();
                SqlDataAdapter da = new SqlDataAdapter(query, Connection.conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                Connection.conn.Close();
            }
            catch (Exception ex)
            {
                Connection.conn.Close();
                MessageBox.Show("FillGrid Error: " + ex.Message);
            }
        }

        public static void ExecuteQuery(string query)
        {
            try
            {
                Connection.DB();
                SqlCommand cmd = new SqlCommand(query, Connection.conn);
                cmd.ExecuteNonQuery();
                Connection.conn.Close();
            }
            catch (Exception ex)
            {
                Connection.conn.Close();
                MessageBox.Show("Query Error: " + ex.Message);
            }
        }
    }
}
