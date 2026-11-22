using System;
using System.Windows;
using MySql.Data.MySqlClient;

namespace Portalvideojuegos1
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Evento del botón "Iniciar Sesión" (TC 01, TC 03, TC 04, TC 07, TC 08, TC 09)
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Password;

            // TC 01: Campos vacíos
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Introduzca datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseHelper.GetConnection())
                {
                    // Consulta SQL parametrizada (protege contra inyección SQL - TC 09)
                    string query = "SELECT COUNT(*) FROM Usuarios WHERE nombre_usuario = @usuario AND password = @password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", user);
                        cmd.Parameters.AddWithValue("@password", pass);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // TC 03 y TC 07: Inicio de sesión exitoso -> Abrir Home (MainWindow)
                            MainWindow principal = new MainWindow();
                            principal.Show();
                            this.Close();
                        }
                        else
                        {
                            // TC 04 y TC 09: Credenciales incorrectas o intento de inyección SQL
                            MessageBox.Show("Usuario o contraseña incorrectos", "Error de acceso", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                // TC 08: Base de datos no disponible (MySQL detenido o error de conexión)
                MessageBox.Show("Error de conexión con la base de datos: " + ex.Message, "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Evento del botón "Nuevo usuario" / "Registrarse" (TC 05 y TC 06)
        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Password;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Introduzca datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "INSERT INTO Usuarios (nombre_usuario, password) VALUES (@usuario, @password)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@usuario", user);
                        cmd.Parameters.AddWithValue("@password", pass);

                        cmd.ExecuteNonQuery();

                        // TC 05: Alta de nuevo usuario correcta
                        MessageBox.Show("Usuario registrado correctamente.", "Alta de usuario", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (MySqlException ex)
            {
                // Código 1062 en MySQL = Entrada duplicada (clave UNIQUE violada)
                if (ex.Number == 1062)
                {
                    // TC 06: Alta de usuario duplicado
                    MessageBox.Show("El usuario ya existe", "Usuario duplicado", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show("Error de conexión con la base de datos: " + ex.Message, "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Evento del botón "Salir" (TC 02)
        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}