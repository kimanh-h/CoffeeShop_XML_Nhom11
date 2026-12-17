using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ShopCafeXML.Class
{
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                var item = ConfigurationManager.ConnectionStrings["ShopCafeDB"];
                if (item == null) throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối ShopCafeDB trong App.config.");
                return item.ConnectionString;
            }
        }
        public static SqlConnection Open() { var c = new SqlConnection(ConnectionString); c.Open(); return c; }
        public static DataTable Query(string sql, params SqlParameter[] p)
        {
            using (var c = Open()) using (var cmd = new SqlCommand(sql, c))
            using (var a = new SqlDataAdapter(cmd))
            {
                if (p != null) cmd.Parameters.AddRange(p);
                var t = new DataTable(); a.Fill(t); return t;
            }
        }
        public static int Execute(string sql, params SqlParameter[] p)
        {
            using (var c = Open()) using (var cmd = new SqlCommand(sql, c))
            { if (p != null) cmd.Parameters.AddRange(p); return cmd.ExecuteNonQuery(); }
        }
        public static object Scalar(string sql, params SqlParameter[] p)
        {
            using (var c = Open()) using (var cmd = new SqlCommand(sql, c))
            { if (p != null) cmd.Parameters.AddRange(p); return cmd.ExecuteScalar(); }
        }
        public static bool Test(out string message)
        {
            try { using (var c = Open()) message = "Kết nối thành công đến " + c.DataSource + " / " + c.Database; return true; }
            catch (Exception ex) { message = ex.Message; return false; }
        }
    }
}
