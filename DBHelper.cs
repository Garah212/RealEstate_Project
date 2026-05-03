using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApplication1
{
    public static class DBHelper
    {
        // ===== إعدادات الاتصال - عدّلها حسب بيئتك =====
        public static string Server   = "localhost";
        public static string Database = "real_estate_db";
        public static string User     = "root";
        public static string Password = "root123";
        // ================================================

        public static string GetConnectionString()
        {
            return string.Format(
                "server={0};port=3307;database={1};user={2};password={3};charset=utf8;",
                Server, Database, User, Password);
        }

        {
            return new MySqlConnection(GetConnectionString());
        }

        public static bool TestConnection()
        {
            try
            {
                using (var con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}
