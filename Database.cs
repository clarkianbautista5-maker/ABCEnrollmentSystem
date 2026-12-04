using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ABCEnrollmentSystem
{
    internal static class Database
    {
        //public const string ConnectionString = "Server=DESKTOP-JG0361V\\SQLEXPRESS;Database=ABCEnrollmentDb;Trusted_Connection=True;TrustServerCertificate=True;"; //Rodd con string
        public const string ConnectionString = "Server=DESKTOP-JG0361V\\SQLEXPRESS;Database=ABCEnrollmentDb;Trusted_Connection=True;TrustServerCertificate=True;"; //Clark con string

        //public const string ConnectionString = "Server=DESKTOP-JG0361V\\SQLEXPRESS;Database=ABCEnrollmentDb;Trusted_Connection=True;TrustServerCertificate=True;";//sulit connection string

       // public const string ConnectionString = "Server=ANNEX-PC00;Database=ABCEnrollmentDb;User Id=sulit.411504;Password=123456;TrustServerCertificate=True;";//school connection string
        public static DataTable GetTable(string sql, string keyword)
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(ConnectionString)) 
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if(keyword != null)
                {
                    cmd.Parameters.AddWithValue("@k", keyword);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(table);
            }
            return table;
        }
        
        public static int Execute(string sql, Dictionary<string, object> values)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    foreach (KeyValuePair<string, object> pair in values)
                    {
                        cmd.Parameters.AddWithValue(pair.Key, pair.Value);
                    }
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }

            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Database error: " + ex.Message);
            }

        }
    }
}
