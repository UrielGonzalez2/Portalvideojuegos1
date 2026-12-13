using System.Collections.ObjectModel;
using Catalogo.Componentes;

namespace Portalvideojuegos1.Datos
{
    /// <summary>Línea del carrito de la compra.</summary>
    public class LineaCarrito
    {
        public int JuegoId { get; init; }
        public string Titulo { get; init; } = "";
        public string Plataforma { get; init; } = "";
        public decimal Precio { get; init; }
    }

    /// <summary>Carrito de la compra compartido por la Home y la ventana Carrito.</summary>
    public class Carrito
    {
        public ObservableCollection<LineaCarrito> Lineas { get; } = new();

        public int Cantidad => Lineas.Count;

        public decimal Total => Lineas.Sum(l => l.Precio);

        /// <summary>Se lanza cada vez que cambia el contenido del carrito.</summary>
        public event EventHandler? Cambiado;

        public Carrito()
        {
            Lineas.CollectionChanged += (_, _) => Cambiado?.Invoke(this, EventArgs.Empty);
        }

        public void Agregar(CarritoEventArgs juego)
        {
            Lineas.Add(new LineaCarrito
            {
                JuegoId = juego.JuegoId,
                Titulo = juego.Titulo,
                Plataforma = juego.Plataforma,
                Precio = juego.Precio
            });
        }

        public void Quitar(LineaCarrito linea) => Lineas.Remove(linea);

        public void Vaciar() => Lineas.Clear();
    }
}
