
using MySql.Data.MySqlClient;
using System;

namespace Spotibai
{
    public class Database
    {
        private static string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=spotibai_db;" +
            "Uid=root;" +
            "Pwd=;" +
            "SslMode=None;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
