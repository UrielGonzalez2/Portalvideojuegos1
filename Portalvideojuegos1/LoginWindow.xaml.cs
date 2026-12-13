using System;
using System.Windows;
using MySqlConnector;
using Portalvideojuegos1.Datos;

namespace Portalvideojuegos1
{
    public partial class LoginWindow : Window
    {
        // Los usuarios ya no están en memoria: se comprueban contra la tabla Usuarios de MySQL.

        // Contadores para el control de intentos fallidos
        private int intentosFallidos = 0;
        private bool estaBloqueado = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        // Evento del botón "Iniciar Sesión"
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // TC05 y TC07: Verificación de bloqueo temporal
            if (estaBloqueado)
            {
                MessageBox.Show("Se bloquea temporalmente el usuario", "Bloqueado", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Password;

            // TC04: Campos vacíos
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Introduzca datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Consulta a la base de datos (tabla Usuarios)
            ResultadoLogin resultado;
            try
            {
                resultado = UsuarioRepositorio.ComprobarLogin(user, pass);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("No se puede conectar con la base de datos.\n¿Está MySQL arrancado en XAMPP?\n\n" + ex.Message,
                    "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool loginExitoso = resultado == ResultadoLogin.Correcto;

            // TC03: El usuario no existe
            if (resultado == ResultadoLogin.UsuarioNoExiste)
            {
                MessageBox.Show("El usuario introducido no existe", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // TC01: Login correcto -> Navegar al portal de videojuegos (MainWindow)
            if (loginExitoso)
            {
                intentosFallidos = 0;
                MainWindow principal = new MainWindow();
                principal.Show();
                this.Close();
            }
            // TC02 y TC05: Contraseña incorrecta y acumulación de intentos
            else
            {
                intentosFallidos++;
                if (intentosFallidos >= 3)
                {
                    estaBloqueado = true;
                    MessageBox.Show("Se bloquea temporalmente el usuario", "Bloqueado", MessageBoxButton.OK, MessageBoxImage.Stop);
                }
                else
                {
                    MessageBox.Show("La contraseña introducida no es correcta", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        // Evento del botón "Registrarse (Nuevo Usuario)"
        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Funcionalidad de registro disponible próximamente.", "Registro", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // TC06: Evento del botón "Salir"
        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}