using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Portalvideojuegos1.Datos;

namespace Portalvideojuegos1
{
    /// <summary>Ventana Carrito: lista de juegos, total, quitar y vaciar.</summary>
    public partial class CarritoWindow : Window
    {
        private static readonly CultureInfo Es = new("es-ES");
        private readonly Carrito carrito;

        public CarritoWindow(Carrito carrito)
        {
            InitializeComponent();
            this.carrito = carrito;

            lstCarrito.ItemsSource = carrito.Lineas;
            carrito.Cambiado += Carrito_Cambiado;
            Closed += (_, _) => carrito.Cambiado -= Carrito_Cambiado;

            Actualizar();
        }

        private void Carrito_Cambiado(object? sender, EventArgs e) => Actualizar();

        private void Actualizar()
        {
            runTotal.Text = carrito.Total.ToString("N2", Es) + " €";
            lblCantidad.Text = carrito.Cantidad == 1 ? "1 juego" : $"{carrito.Cantidad} juegos";
            lblVacio.Visibility = carrito.Cantidad == 0 ? Visibility.Visible : Visibility.Collapsed;
            btnVaciar.IsEnabled = carrito.Cantidad > 0;
            btnQuitar.IsEnabled = lstCarrito.SelectedItem != null;
        }

        private void LstCarrito_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
            btnQuitar.IsEnabled = lstCarrito.SelectedItem != null;

        private void BtnQuitar_Click(object sender, RoutedEventArgs e)
        {
            if (lstCarrito.SelectedItem is LineaCarrito linea)
                carrito.Quitar(linea);
        }

        private void BtnVaciar_Click(object sender, RoutedEventArgs e) => carrito.Vaciar();

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
