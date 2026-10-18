using System;
using System.Windows;

namespace Portalvideojuegos1
{
    public partial class LoginWindow : Window
    {
        // 1. Simulación de lista de usuarios en memoria (string[,])
        private readonly string[,] usuarios = new string[,]
        {
            { "admin", "1234" },
            { "uriel", "admin2026" },
            { "gamer", "juego123" }
        };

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

            bool usuarioExiste = false;
            bool loginExitoso = false;

            // Recorrido de la matriz en memoria
            for (int i = 0; i < usuarios.GetLength(0); i++)
            {
                if (usuarios[i, 0].Equals(user, StringComparison.OrdinalIgnoreCase))
                {
                    usuarioExiste = true;
                    if (usuarios[i, 1] == pass)
                    {
                        loginExitoso = true;
                    }
                    break;
                }
            }

            // TC03: El usuario no existe
            if (!usuarioExiste)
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