using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Catalogo.Componentes;
using MySqlConnector;
using Portalvideojuegos1.Datos;
using Portalvideojuegos1.Voz;

namespace Portalvideojuegos1
{
    public partial class MainWindow : Window
    {
        private const string TodasLasPlataformas = "Todas";
        private static readonly CultureInfo Es = new("es-ES");

        private readonly Carrito carrito = new();
        private List<Juego> juegos = new();

        /// <summary>Tarjetas visibles ahora mismo (tras aplicar el filtro).</summary>
        private readonly List<TarjetaJuego> tarjetasVisibles = new();

        /// <summary>Índice de la tarjeta seleccionada (lo usará la interfaz de voz).</summary>
        private int indiceSeleccionado = -1;

        /// <summary>Ventana Carrito abierta (null si está cerrada).</summary>
        private CarritoWindow? ventanaCarrito;

        public MainWindow()
        {
            InitializeComponent();
            carrito.Cambiado += (_, _) => ActualizarResumenCarrito();
            Closed += (_, _) => voz?.Dispose();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            CargarJuegos();
            ActualizarResumenCarrito();
            IniciarModoSimulacion();
        }

        // =================================================================
        //  CATÁLOGO
        // =================================================================

        /// <summary>Lee los juegos de MySQL y rellena el filtro de plataformas.</summary>
        private void CargarJuegos()
        {
            try
            {
                juegos = JuegoRepositorio.ObtenerTodos();
            }
            catch (MySqlException ex)
            {
                juegos = new List<Juego>();
                MessageBox.Show("No se pudieron cargar los juegos de la base de datos.\n\n" + ex.Message,
                    "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            string filtroActual = cmbPlataforma.SelectedItem as string ?? TodasLasPlataformas;

            cmbPlataforma.SelectionChanged -= CmbPlataforma_SelectionChanged;
            cmbPlataforma.Items.Clear();
            cmbPlataforma.Items.Add(TodasLasPlataformas);
            foreach (string plataforma in juegos.Select(j => j.Plataforma).Distinct().OrderBy(p => p))
                cmbPlataforma.Items.Add(plataforma);
            cmbPlataforma.SelectedItem = cmbPlataforma.Items.Contains(filtroActual) ? filtroActual : TodasLasPlataformas;
            cmbPlataforma.SelectionChanged += CmbPlataforma_SelectionChanged;

            MostrarJuegos();
        }

        /// <summary>Crea una TarjetaJuego por cada juego (filtrado por plataforma).</summary>
        private void MostrarJuegos()
        {
            string filtro = cmbPlataforma.SelectedItem as string ?? TodasLasPlataformas;

            IEnumerable<Juego> lista = filtro == TodasLasPlataformas
                ? juegos
                : juegos.Where(j => j.Plataforma.Equals(filtro, StringComparison.OrdinalIgnoreCase));

            panelJuegos.Children.Clear();
            tarjetasVisibles.Clear();

            foreach (Juego juego in lista)
            {
                var tarjeta = new TarjetaJuego
                {
                    JuegoId = juego.Id,
                    Titulo = juego.Titulo,
                    Plataforma = juego.Plataforma,
                    Precio = juego.Precio,
                    Caratula = CargarCaratula(juego.Caratula),
                    ToolTip = juego.Genero
                };
                AutomationProperties.SetName(tarjeta, juego.Titulo);
                AutomationProperties.SetAutomationId(tarjeta, "Tarjeta" + juego.Id);
                tarjeta.AgregadoAlCarrito += Tarjeta_AgregadoAlCarrito;
                tarjeta.VerDetalle += Tarjeta_VerDetalle;

                panelJuegos.Children.Add(tarjeta);
                tarjetasVisibles.Add(tarjeta);
            }

            indiceSeleccionado = -1;
            lblEstado.Text = filtro == TodasLasPlataformas
                ? $"{tarjetasVisibles.Count} juegos en el catálogo"
                : $"{tarjetasVisibles.Count} juegos de {filtro}";
        }

        /// <summary>Carga la carátula desde la carpeta Caratulas junto al ejecutable (null si no existe).</summary>
        private static ImageSource? CargarCaratula(string? fichero)
        {
            if (string.IsNullOrWhiteSpace(fichero))
                return null;

            string ruta = Path.Combine(AppContext.BaseDirectory, "Caratulas", fichero);
            if (!File.Exists(ruta))
                return null;

            var imagen = new BitmapImage();
            imagen.BeginInit();
            imagen.CacheOption = BitmapCacheOption.OnLoad;   // no deja el fichero bloqueado
            imagen.UriSource = new Uri(ruta);
            imagen.EndInit();
            imagen.Freeze();
            return imagen;
        }

        private void CmbPlataforma_SelectionChanged(object sender, SelectionChangedEventArgs e) => MostrarJuegos();

        private void BtnRecargar_Click(object sender, RoutedEventArgs e) => CargarJuegos();

        private void Tarjeta_VerDetalle(object? sender, CarritoEventArgs e)
        {
            Juego? juego = juegos.FirstOrDefault(j => j.Id == e.JuegoId);
            MessageBox.Show(
                $"{e.Titulo}\n\nPlataforma: {e.Plataforma}\nGénero: {juego?.Genero}\nPrecio: {e.Precio.ToString("N2", Es)} €",
                "Detalle del juego", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // =================================================================
        //  CARRITO
        // =================================================================

        /// <summary>Suscripción al evento propio del componente TarjetaJuego.</summary>
        private void Tarjeta_AgregadoAlCarrito(object? sender, CarritoEventArgs e)
        {
            carrito.Agregar(e);
            lblEstado.Text = $"«{e.Titulo}» añadido al carrito";
        }

        private void ActualizarResumenCarrito()
        {
            lblContadorCarrito.Text = carrito.Cantidad.ToString();
            lblTotalCarrito.Text = carrito.Total.ToString("N2", Es) + " €";
        }

        private void BtnCarrito_Click(object sender, RoutedEventArgs e) => AbrirCarrito();

        /// <summary>Abre la ventana Carrito (una sola instancia, no modal para poder seguir usando la voz).</summary>
        private void AbrirCarrito()
        {
            if (ventanaCarrito != null)
            {
                ventanaCarrito.Activate();
                return;
            }

            ventanaCarrito = new CarritoWindow(carrito) { Owner = this };
            ventanaCarrito.Closed += (_, _) => { ventanaCarrito = null; Activate(); };
            ventanaCarrito.Show();
        }

        private void CerrarCarrito() => ventanaCarrito?.Close();

        // =================================================================
        //  INTERFAZ NATURAL: VOZ
        // =================================================================

        private InterfazVoz? voz;
        private string? carpetaSimulacion;
        private bool procesandoFrase;

        private void BtnVoz_Click(object sender, RoutedEventArgs e)
        {
            if (voz?.Activa == true)
                DesactivarVoz();
            else
                ActivarVoz();
        }

        private void ActivarVoz()
        {
            try
            {
                voz ??= CrearInterfazVoz();

                if (carpetaSimulacion != null)
                    voz.ActivarSinMicrofono();
                else
                    voz.Activar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo iniciar el reconocimiento de voz.\n" +
                                "Comprueba el micrófono y que el reconocimiento de voz en español está instalado.\n\n" + ex.Message,
                    "Voz", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            btnVoz.Content = "🔴 Desactivar voz";
            btnVoz.Background = new SolidColorBrush(Color.FromRgb(0xF0, 0x47, 0x47));
            MostrarMensajeVoz("🎤 Escuchando… di «siguiente», «añadir al carrito», «ver carrito», «buscar Xbox»…", false);
            voz.Hablar("Voz activada. ¿Qué quieres hacer?");
        }

        private void DesactivarVoz()
        {
            voz?.Desactivar();
            btnVoz.Content = "🎤 Activar voz";
            btnVoz.Background = new SolidColorBrush(Color.FromRgb(0x72, 0x89, 0xDA));
            MostrarMensajeVoz("Voz desactivada", false);
        }

        private InterfazVoz CrearInterfazVoz()
        {
            var nueva = new InterfazVoz();
            // Los eventos del reconocedor llegan desde otro hilo: se pasan al hilo de la interfaz.
            nueva.OrdenReconocida += (_, e) => Dispatcher.BeginInvoke(() => EjecutarOrden(e));
            nueva.NoReconocida += (_, e) => Dispatcher.BeginInvoke(() => InteraccionNoReconocida(e.Texto));
            return nueva;
        }

        private void MostrarMensajeVoz(string texto, bool error)
        {
            lblVoz.Text = texto;
            bordeVoz.Background = new SolidColorBrush(error
                ? Color.FromRgb(0xF0, 0x47, 0x47)
                : Color.FromRgb(0x40, 0x44, 0x4B));
        }

        /// <summary>TC 03: la frase no es ninguna orden.</summary>
        private void InteraccionNoReconocida(string texto)
        {
            MostrarMensajeVoz($"⚠ Interacción no reconocida («{texto}»)", true);
            lblEstado.Text = "Interacción no reconocida: no se ha ejecutado ninguna acción";
            voz?.Hablar("Interacción no reconocida");
        }

        /// <summary>TC 01 y TC 02: se indica lo reconocido y se ejecuta la acción en el catálogo.</summary>
        private void EjecutarOrden(OrdenVozEventArgs e)
        {
            MostrarMensajeVoz($"✔ Reconocido: «{e.Texto}» ({e.Confianza:P0})", false);

            string respuesta;
            switch (e.Orden)
            {
                case OrdenVoz.Siguiente:
                    respuesta = MoverSeleccion(+1);
                    break;

                case OrdenVoz.Anterior:
                    respuesta = MoverSeleccion(-1);
                    break;

                case OrdenVoz.AnadirAlCarrito:
                    if (indiceSeleccionado < 0 || indiceSeleccionado >= tarjetasVisibles.Count)
                    {
                        respuesta = "Primero elige un juego diciendo siguiente";
                    }
                    else
                    {
                        TarjetaJuego tarjeta = tarjetasVisibles[indiceSeleccionado];
                        tarjeta.AgregarAlCarrito();   // lanza el evento AgregadoAlCarrito del componente
                        respuesta = $"{tarjeta.Titulo} añadido al carrito. Llevas {carrito.Cantidad} " +
                                    $"{(carrito.Cantidad == 1 ? "juego" : "juegos")} y el total es " +
                                    $"{carrito.Total.ToString("N2", Es)} euros";
                    }
                    break;

                case OrdenVoz.VerCarrito:
                    AbrirCarrito();
                    respuesta = carrito.Cantidad == 0
                        ? "El carrito está vacío"
                        : $"Tienes {carrito.Cantidad} {(carrito.Cantidad == 1 ? "juego" : "juegos")} en el carrito. " +
                          $"Total {carrito.Total.ToString("N2", Es)} euros";
                    break;

                case OrdenVoz.CerrarCarrito:
                    CerrarCarrito();
                    respuesta = "Carrito cerrado";
                    break;

                case OrdenVoz.VaciarCarrito:
                    carrito.Vaciar();
                    respuesta = "Carrito vaciado";
                    break;

                case OrdenVoz.Buscar:
                    string plataforma = e.Parametro ?? "";
                    if (cmbPlataforma.Items.Contains(plataforma))
                    {
                        cmbPlataforma.SelectedItem = plataforma;
                        respuesta = $"Mostrando {tarjetasVisibles.Count} {(tarjetasVisibles.Count == 1 ? "juego" : "juegos")} de {plataforma}";
                    }
                    else
                    {
                        respuesta = $"No hay juegos de {plataforma}";
                    }
                    break;

                case OrdenVoz.MostrarTodos:
                    cmbPlataforma.SelectedItem = TodasLasPlataformas;
                    respuesta = $"Mostrando todos los juegos. Hay {tarjetasVisibles.Count}";
                    break;

                case OrdenVoz.Recargar:
                    CargarJuegos();
                    respuesta = $"Catálogo recargado. Hay {juegos.Count} juegos";
                    break;

                default:
                    respuesta = "Puedes decir siguiente, añadir al carrito, ver carrito o buscar una plataforma";
                    MostrarMensajeVoz("Órdenes: " + InterfazVoz.Ayuda, false);
                    break;
            }

            lblEstado.Text = "🔊 " + respuesta;
            voz?.Hablar(respuesta);
        }

        /// <summary>Selecciona la tarjeta siguiente/anterior y la resalta.</summary>
        private string MoverSeleccion(int paso)
        {
            if (tarjetasVisibles.Count == 0)
                return "No hay juegos en el catálogo";

            if (indiceSeleccionado >= 0 && indiceSeleccionado < tarjetasVisibles.Count)
                tarjetasVisibles[indiceSeleccionado].Seleccionada = false;

            indiceSeleccionado = indiceSeleccionado < 0
                ? (paso > 0 ? 0 : tarjetasVisibles.Count - 1)
                : (indiceSeleccionado + paso + tarjetasVisibles.Count) % tarjetasVisibles.Count;

            TarjetaJuego tarjeta = tarjetasVisibles[indiceSeleccionado];
            tarjeta.Seleccionada = true;
            tarjeta.BringIntoView();

            return $"{tarjeta.Titulo}, para {tarjeta.Plataforma}, {tarjeta.Precio.ToString("N2", Es)} euros";
        }

        // -----------------------------------------------------------------
        //  Modo de pruebas: --simular-voz <carpeta>
        //  Cada frase que se escribe en <carpeta>\frase.txt se dice con voz sintetizada
        //  (se oye por los altavoces) y ese audio se pasa al reconocedor en lugar del micrófono.
        // -----------------------------------------------------------------

        private void IniciarModoSimulacion()
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "--simular-voz");
            if (i < 0 || i + 1 >= args.Length)
                return;

            carpetaSimulacion = args[i + 1];
            Directory.CreateDirectory(carpetaSimulacion);

            var temporizador = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            temporizador.Tick += async (_, _) =>
            {
                string fichero = Path.Combine(carpetaSimulacion, "frase.txt");
                if (procesandoFrase || !File.Exists(fichero))
                    return;

                procesandoFrase = true;
                try
                {
                    string frase = (await File.ReadAllTextAsync(fichero)).Trim();
                    File.Delete(fichero);
                    if (voz != null && frase.Length > 0)
                        await voz.ProcesarFraseSimuladaAsync(frase);
                }
                catch (IOException)
                {
                    // El fichero aún se está escribiendo: se reintenta en el siguiente tic.
                }
                finally
                {
                    procesandoFrase = false;
                    File.WriteAllText(Path.Combine(carpetaSimulacion, "listo.txt"), DateTime.Now.ToString("O"));
                }
            };
            temporizador.Start();
        }

        // =================================================================
        //  SESIÓN
        // =================================================================

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
