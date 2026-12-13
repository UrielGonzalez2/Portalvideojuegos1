using MySqlConnector;

namespace Portalvideojuegos1.Datos
{
    /// <summary>Lectura del catálogo de la tabla Juegos.</summary>
    public static class JuegoRepositorio
    {
        public static List<Juego> ObtenerTodos()
        {
            var juegos = new List<Juego>();

            using var conexion = Db.AbrirConexion();
            using var comando = new MySqlCommand(
                "SELECT Id, Titulo, Plataforma, Genero, Precio, Caratula FROM Juegos ORDER BY Id", conexion);
            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                juegos.Add(new Juego
                {
                    Id = lector.GetInt32("Id"),
                    Titulo = lector.GetString("Titulo"),
                    Plataforma = lector.GetString("Plataforma"),
                    Genero = lector.GetString("Genero"),
                    Precio = lector.GetDecimal("Precio"),
                    Caratula = lector.IsDBNull(lector.GetOrdinal("Caratula")) ? null : lector.GetString("Caratula")
                });
            }

            return juegos;
        }
    }
}
