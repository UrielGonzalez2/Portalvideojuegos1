using MySqlConnector;

namespace Portalvideojuegos1.Datos
{
    public enum ResultadoLogin
    {
        Correcto,
        UsuarioNoExiste,
        ContrasenaIncorrecta
    }

    /// <summary>Comprobación del login contra la tabla Usuarios.</summary>
    public static class UsuarioRepositorio
    {
        public static ResultadoLogin ComprobarLogin(string usuario, string contrasena)
        {
            using var conexion = Db.AbrirConexion();

            // La contraseña se compara como hash SHA-256 dentro de MySQL (parámetros => sin inyección SQL).
            using var comando = new MySqlCommand(
                "SELECT Contrasena = SHA2(@contrasena, 256) FROM Usuarios WHERE Nombre = @usuario", conexion);
            comando.Parameters.AddWithValue("@usuario", usuario);
            comando.Parameters.AddWithValue("@contrasena", contrasena);

            object? resultado = comando.ExecuteScalar();

            if (resultado == null || resultado == DBNull.Value)
                return ResultadoLogin.UsuarioNoExiste;

            return Convert.ToInt64(resultado) == 1
                ? ResultadoLogin.Correcto
                : ResultadoLogin.ContrasenaIncorrecta;
        }
    }
}
