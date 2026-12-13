using MySqlConnector;

namespace Portalvideojuegos1.Datos
{
    /// <summary>
    /// Conexión con la base de datos MySQL (XAMPP) creada por database.sql.
    /// Si tu usuario root tiene contraseña, ponla en Password=.
    /// </summary>
    public static class Db
    {
        public const string CadenaConexion =
            "Server=localhost;Port=3306;Database=portalvideojuegos;User ID=root;Password=;CharSet=utf8mb4;";

        public static MySqlConnection AbrirConexion()
        {
            var conexion = new MySqlConnection(CadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}
