using System;
using MySql.Data.MySqlClient;

namespace Portalvideojuegos1
{
    public class DatabaseHelper
    {
        private static readonly string connectionString = "Server=localhost;Database=catalogo_videojuegos;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}