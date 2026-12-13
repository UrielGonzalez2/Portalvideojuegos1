using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Catalogo.Componentes
{
    /// <summary>
    /// Tarjeta reutilizable que muestra un juego del catálogo (carátula, título,
    /// plataforma y precio) con un botón «Añadir al carrito».
    /// </summary>
    [DefaultEvent(nameof(AgregadoAlCarrito))]
    [DefaultProperty(nameof(Titulo))]
    [Description("Tarjeta que muestra un juego del catálogo y permite añadirlo al carrito.")]
    public partial class TarjetaJuego : UserControl
    {
        private const string Categoria = "Juego";

        public TarjetaJuego()
        {
            InitializeComponent();
        }

        // =================================================================
        //  PROPIEDADES (DependencyProperty => valores por defecto + enlace de datos)
        // =================================================================

        public static readonly DependencyProperty JuegoIdProperty =
            DependencyProperty.Register(nameof(JuegoId), typeof(int), typeof(TarjetaJuego),
                new PropertyMetadata(0));

        [Category(Categoria)]
        [Description("Identificador del juego en la tabla Juegos de la base de datos.")]
        [DefaultValue(0)]
        public int JuegoId
        {
            get => (int)GetValue(JuegoIdProperty);
            set => SetValue(JuegoIdProperty, value);
        }

        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(nameof(Titulo), typeof(string), typeof(TarjetaJuego),
                new PropertyMetadata("Título del juego"));

        [Category(Categoria)]
        [Description("Título del juego que se muestra en la tarjeta.")]
        [DefaultValue("Título del juego")]
        public string Titulo
        {
            get => (string)GetValue(TituloProperty);
            set => SetValue(TituloProperty, value);
        }

        public static readonly DependencyProperty PlataformaProperty =
            DependencyProperty.Register(nameof(Plataforma), typeof(string), typeof(TarjetaJuego),
                new PropertyMetadata("PC"));

        [Category(Categoria)]
        [Description("Plataforma del juego (PC, PlayStation, Xbox, Switch...).")]
        [DefaultValue("PC")]
        public string Plataforma
        {
            get => (string)GetValue(PlataformaProperty);
            set => SetValue(PlataformaProperty, value);
        }

        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(nameof(Precio), typeof(decimal), typeof(TarjetaJuego),
                new PropertyMetadata(0m), v => (decimal)v >= 0m);

        [Category(Categoria)]
        [Description("Precio del juego en euros (no puede ser negativo).")]
        [DefaultValue(typeof(decimal), "0")]
        public decimal Precio
        {
            get => (decimal)GetValue(PrecioProperty);
            set => SetValue(PrecioProperty, value);
        }

        public static readonly DependencyProperty CaratulaProperty =
            DependencyProperty.Register(nameof(Caratula), typeof(ImageSource), typeof(TarjetaJuego),
                new PropertyMetadata(null));

        [Category(Categoria)]
        [Description("Imagen de la carátula. Si se deja vacía se muestra una carátula genérica con el título.")]
        [DefaultValue(null)]
        public ImageSource? Caratula
        {
            get => (ImageSource?)GetValue(CaratulaProperty);
            set => SetValue(CaratulaProperty, value);
        }

        public static readonly DependencyProperty TextoBotonProperty =
            DependencyProperty.Register(nameof(TextoBoton), typeof(string), typeof(TarjetaJuego),
                new PropertyMetadata("🛒 Añadir al carrito"));

        [Category(Categoria)]
        [Description("Texto del botón para añadir el juego al carrito.")]
        [DefaultValue("🛒 Añadir al carrito")]
        public string TextoBoton
        {
            get => (string)GetValue(TextoBotonProperty);
            set => SetValue(TextoBotonProperty, value);
        }

        public static readonly DependencyProperty SeleccionadaProperty =
            DependencyProperty.Register(nameof(Seleccionada), typeof(bool), typeof(TarjetaJuego),
                new PropertyMetadata(false, (d, _) => ((TarjetaJuego)d).ActualizarResaltado()));

        [Category(Categoria)]
        [Description("Indica si la tarjeta está seleccionada (se resalta con un borde). La usa la interfaz de voz.")]
        [DefaultValue(false)]
        public bool Seleccionada
        {
            get => (bool)GetValue(SeleccionadaProperty);
            set => SetValue(SeleccionadaProperty, value);
        }

        // =================================================================
        //  EVENTOS PROPIOS
        // =================================================================

        [Category(Categoria)]
        [Description("Se lanza al pulsar «Añadir al carrito». Incluye los datos del juego en un CarritoEventArgs.")]
        public event EventHandler<CarritoEventArgs>? AgregadoAlCarrito;

        [Category(Categoria)]
        [Description("Se lanza al pulsar sobre la carátula para ver el detalle del juego.")]
        public event EventHandler<CarritoEventArgs>? VerDetalle;

        protected virtual void OnAgregadoAlCarrito(CarritoEventArgs e) => AgregadoAlCarrito?.Invoke(this, e);

        protected virtual void OnVerDetalle(CarritoEventArgs e) => VerDetalle?.Invoke(this, e);

        // =================================================================
        //  MÉTODOS PÚBLICOS
        // =================================================================

        /// <summary>Añade el juego al carrito desde código (por ejemplo, desde una orden de voz).</summary>
        public void AgregarAlCarrito() => OnAgregadoAlCarrito(CrearArgs());

        private CarritoEventArgs CrearArgs() => new(JuegoId, Titulo, Plataforma, Precio);

        private void BtnAgregar_Click(object sender, RoutedEventArgs e) => AgregarAlCarrito();

        private void Caratula_Click(object sender, MouseButtonEventArgs e) => OnVerDetalle(CrearArgs());

        private void ActualizarResaltado()
        {
            bordeTarjeta.BorderBrush = Seleccionada
                ? new SolidColorBrush(Color.FromRgb(0x72, 0x89, 0xDA))
                : new SolidColorBrush(Color.FromRgb(0xDD, 0xDD, 0xDD));
            bordeTarjeta.BorderThickness = new Thickness(Seleccionada ? 3 : 1);
        }
    }
}
