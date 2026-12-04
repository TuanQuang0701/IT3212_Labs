using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BepNhanh.DAL
{
    public static class SqlStore
    {
        public static readonly System.Threading.AsyncLocal<int?> ActorId = new System.Threading.AsyncLocal<int?>();

        public static SqlConnection Open()
        {
            var settings = ConfigurationManager.ConnectionStrings["BepNhanh"];
            var connection = new SqlConnection(settings.ConnectionString);
            try
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SET ARITHABORT ON; EXEC sys.sp_set_session_context @key=N'ActorId', @value=@actor;";
                    cmd.Parameters.AddWithValue("@actor", (object)ActorId.Value ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
                return connection;
            }
            catch { connection.Dispose(); throw; }
        }

        public static SqlCommand Command(SqlConnection c, SqlTransaction t, string sql, params object[] args)
        {
            var cmd = new SqlCommand(sql, c, t);
            for (int i = 0; i < args.Length; i++) cmd.Parameters.AddWithValue("@p" + i, args[i] ?? DBNull.Value);
            return cmd;
        }

        public static DataTable Read(SqlConnection c, SqlTransaction t, string sql, params object[] args)
        {
            using (var cmd = Command(c, t, sql, args))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataTable Read(string sql, params object[] args)
        { using (var c = Open()) return Read(c, null, sql, args); }

        public static int Write(SqlConnection c, SqlTransaction t, string sql, params object[] args)
        { using (var cmd = Command(c, t, sql, args)) return cmd.ExecuteNonQuery(); }

        public static object Value(SqlConnection c, SqlTransaction t, string sql, params object[] args)
        { using (var cmd = Command(c, t, sql, args)) return cmd.ExecuteScalar(); }

        public static T Transaction<T>(Func<SqlConnection, SqlTransaction, T> action)
        {
            using (var c = Open())
            using (var t = c.BeginTransaction())
            {
                var result = action(c, t);
                t.Commit();
                return result;
            }
        }
    }
}
