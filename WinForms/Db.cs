using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace AracSatisServis
{
    public static class Db
    {
        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["AracSatisServisConn"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new InvalidOperationException("App.config içinde 'AracSatisServisConn' bağlantı dizesi bulunamadı.");
                }
                return setting.ConnectionString;
            }
        }

        private static SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            ApplyAppUserContext(conn);
            return conn;
        }

        private static void ApplyAppUserContext(SqlConnection conn)
        {
            string username = CurrentUser.Username;

            using (var cmd = new SqlCommand("EXEC sp_set_session_context N'AppUser', @u;", conn))
            {
                var param = cmd.Parameters.Add("@u", SqlDbType.NVarChar, 128);
                param.Value = string.IsNullOrWhiteSpace(username) ? (object)DBNull.Value : username;
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public static DataTable QueryStoredProcedure(string spName, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                return cmd.ExecuteNonQuery();
            }
        }
    }
}