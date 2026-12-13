using System.Globalization;
using System.IO;
using System.Media;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace Portalvideojuegos1.Voz
{
    /// <summary>Orden de voz entendida por el catálogo.</summary>
    public enum OrdenVoz
    {
        Siguiente,
        Anterior,
        AnadirAlCarrito,
        VerCarrito,
        CerrarCarrito,
        VaciarCarrito,
        Buscar,
        MostrarTodos,
        Recargar,
        Ayuda
    }

    public class OrdenVozEventArgs : EventArgs
    {
        public OrdenVoz Orden { get; init; }
        /// <summary>Parámetro de la orden (la plataforma en «buscar …»).</summary>
        public string? Parametro { get; init; }
        public string Texto { get; init; } = "";
        public float Confianza { get; init; }
    }

    public class NoReconocidaEventArgs : EventArgs
    {
        public string Texto { get; init; } = "";
    }

    /// <summary>
    /// Interfaz natural por voz (System.Speech, español de España):
    /// reconoce órdenes del catálogo y responde hablando.
    /// </summary>
    public sealed class InterfazVoz : IDisposable
    {
        private const float ConfianzaMinima = 0.45f;
        private static readonly CultureInfo Cultura = new("es-ES");

        private readonly SpeechRecognitionEngine reconocedor;
        private readonly SpeechSynthesizer sintetizador = new();
        private readonly Grammar gramaticaOrdenes;
        private bool escuchandoMicrofono;

        /// <summary>Se ha reconocido una orden válida.</summary>
        public event EventHandler<OrdenVozEventArgs>? OrdenReconocida;

        /// <summary>Se ha oído algo que no corresponde a ninguna orden.</summary>
        public event EventHandler<NoReconocidaEventArgs>? NoReconocida;

        public bool Activa { get; private set; }

        /// <summary>Ejemplos de órdenes para mostrar al usuario.</summary>
        public static string Ayuda =>
            "«siguiente», «anterior», «añadir al carrito», «ver carrito», «cerrar carrito», " +
            "«vaciar carrito», «buscar PC / PlayStation / Xbox / Switch», «mostrar todos», «recargar»";

        public InterfazVoz()
        {
            reconocedor = new SpeechRecognitionEngine(Cultura);

            gramaticaOrdenes = CrearGramaticaOrdenes();
            gramaticaOrdenes.Priority = 10;
            reconocedor.LoadGrammar(gramaticaOrdenes);

            // Gramática de dictado: recoge cualquier otra frase para poder decir «Interacción no reconocida».
            try
            {
                reconocedor.LoadGrammar(new DictationGrammar { Name = "dictado", Priority = 0, Weight = 0.3f });
            }
            catch
            {
                // Si el sistema no tiene dictado, las frases desconocidas llegan por SpeechRecognitionRejected.
            }

            reconocedor.SpeechRecognized += Reconocedor_SpeechRecognized;
            reconocedor.SpeechRecognitionRejected += Reconocedor_SpeechRecognitionRejected;

            // Voz de respuesta en español
            string? vozEs = sintetizador.GetInstalledVoices(Cultura).FirstOrDefault(v => v.Enabled)?.VoiceInfo?.Name;
            if (vozEs != null)
                sintetizador.SelectVoice(vozEs);
            sintetizador.SetOutputToDefaultAudioDevice();
        }

        private static Grammar CrearGramaticaOrdenes()
        {
            var plataformas = new Choices(
                new SemanticResultValue("pc", "PC"),
                new SemanticResultValue("pe ce", "PC"),
                new SemanticResultValue("playstation", "PlayStation"),
                new SemanticResultValue("play station", "PlayStation"),
                new SemanticResultValue("play", "PlayStation"),
                new SemanticResultValue("pleisteison", "PlayStation"),
                new SemanticResultValue("pley", "PlayStation"),
                new SemanticResultValue("xbox", "Xbox"),
                new SemanticResultValue("equis box", "Xbox"),
                new SemanticResultValue("switch", "Switch"),
                new SemanticResultValue("nintendo", "Switch"),
                new SemanticResultValue("nintendo switch", "Switch"));

            var buscar = new GrammarBuilder(new Choices("buscar", "busca", "mostrar", "juegos de"));
            buscar.Append(new SemanticResultKey("plataforma", plataformas));

            GrammarBuilder Orden(OrdenVoz orden, params string[] frases) =>
                new GrammarBuilder(new SemanticResultKey("orden",
                    new SemanticResultValue(new Choices(frases), orden.ToString())));

            var ordenBuscar = new GrammarBuilder(new SemanticResultKey("orden",
                new SemanticResultValue(buscar, OrdenVoz.Buscar.ToString())));

            var todas = new Choices(
                Orden(OrdenVoz.Siguiente, "siguiente", "siguiente juego"),
                Orden(OrdenVoz.Anterior, "anterior", "juego anterior"),
                Orden(OrdenVoz.AnadirAlCarrito, "añadir al carrito", "añade al carrito", "comprar"),
                Orden(OrdenVoz.VerCarrito, "ver carrito", "ver el carrito", "abrir carrito"),
                Orden(OrdenVoz.CerrarCarrito, "cerrar carrito", "cerrar el carrito"),
                Orden(OrdenVoz.VaciarCarrito, "vaciar carrito", "vaciar el carrito"),
                Orden(OrdenVoz.MostrarTodos, "mostrar todos", "mostrar todo", "todos los juegos"),
                Orden(OrdenVoz.Recargar, "recargar", "actualizar"),
                Orden(OrdenVoz.Ayuda, "ayuda", "qué puedo decir"),
                ordenBuscar);

            var gb = new GrammarBuilder(todas) { Culture = Cultura };
            return new Grammar(gb) { Name = "ordenes" };
        }

        // =================================================================
        //  ACTIVAR / DESACTIVAR (micrófono)
        // =================================================================

        /// <summary>Empieza a escuchar el micrófono predeterminado.</summary>
        public void Activar()
        {
            if (Activa) return;
            Activa = true;

            if (!escuchandoMicrofono)
            {
                reconocedor.SetInputToDefaultAudioDevice();
                reconocedor.RecognizeAsync(RecognizeMode.Multiple);
                escuchandoMicrofono = true;
            }
        }

        public void Desactivar()
        {
            if (!Activa) return;
            Activa = false;

            if (escuchandoMicrofono)
            {
                reconocedor.RecognizeAsyncCancel();
                escuchandoMicrofono = false;
            }
        }

        /// <summary>Activa la voz sin micrófono (modo de pruebas con voz sintetizada).</summary>
        public void ActivarSinMicrofono() => Activa = true;

        // =================================================================
        //  MODO DE PRUEBAS: frase hablada con voz sintetizada
        // =================================================================

        /// <summary>
        /// Modo de pruebas (--simular-voz): genera la frase con voz sintetizada, la reproduce por los
        /// altavoces y pasa ese mismo audio al reconocedor, en lugar del micrófono.
        /// </summary>
        public async Task ProcesarFraseSimuladaAsync(string frase)
        {
            if (!Activa) return;

            // 1) Sintetizar la frase del «usuario» a un WAV en memoria (voz más grave para distinguirla de la app).
            byte[] wav;
            using (var sintetizadorUsuario = new SpeechSynthesizer())
            using (var ms = new MemoryStream())
            {
                string? vozEs = sintetizadorUsuario.GetInstalledVoices(Cultura).FirstOrDefault(v => v.Enabled)?.VoiceInfo?.Name;
                if (vozEs != null) sintetizadorUsuario.SelectVoice(vozEs);
                sintetizadorUsuario.Rate = -1;
                sintetizadorUsuario.SetOutputToWaveStream(ms);

                var prompt = new PromptBuilder(Cultura);
                prompt.StartStyle(new PromptStyle { Emphasis = PromptEmphasis.Moderate });
                prompt.AppendText(frase);
                prompt.EndStyle();
                sintetizadorUsuario.Speak(prompt);
                wav = ms.ToArray();
            }

            // 2) Reproducirla por los altavoces (se oye en el vídeo) y 3) reconocerla.
            var reproducir = Task.Run(() =>
            {
                using var player = new SoundPlayer(new MemoryStream(wav));
                player.PlaySync();
            });

            await reproducir;

            var resultado = await Task.Run(() =>
            {
                reconocedor.SetInputToWaveStream(new MemoryStream(wav));
                return reconocedor.Recognize(TimeSpan.FromSeconds(5));
            });

            if (resultado == null)
                NoReconocida?.Invoke(this, new NoReconocidaEventArgs { Texto = frase });
            // Si hay resultado, ya se han lanzado SpeechRecognized / SpeechRecognitionRejected.
        }

        // =================================================================
        //  RESPUESTA HABLADA
        // =================================================================

        public void Hablar(string texto)
        {
            sintetizador.SpeakAsyncCancelAll();
            sintetizador.SpeakAsync(texto);
        }

        // =================================================================
        //  EVENTOS DEL RECONOCEDOR
        // =================================================================

        private void Reconocedor_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (!Activa) return;

            RecognitionResult r = e.Result;

            bool esOrden = r.Grammar?.Name == "ordenes"
                           && r.Confidence >= ConfianzaMinima
                           && r.Semantics?.ContainsKey("orden") == true;

            if (!esOrden || !Enum.TryParse(r.Semantics!["orden"].Value?.ToString(), out OrdenVoz orden))
            {
                NoReconocida?.Invoke(this, new NoReconocidaEventArgs { Texto = r.Text });
                return;
            }

            // La plataforma va anidada dentro de la clave "orden" en «buscar …»
            SemanticValue ordenSem = r.Semantics["orden"];
            string? parametro = ordenSem.ContainsKey("plataforma")
                ? ordenSem["plataforma"].Value?.ToString()
                : r.Semantics.ContainsKey("plataforma") ? r.Semantics["plataforma"].Value?.ToString() : null;

            OrdenReconocida?.Invoke(this, new OrdenVozEventArgs
            {
                Orden = orden,
                Parametro = parametro,
                Texto = r.Text,
                Confianza = r.Confidence
            });
        }

        private void Reconocedor_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
        {
            if (!Activa) return;
            // Se ignora el ruido sin palabras.
            if (string.IsNullOrWhiteSpace(e.Result?.Text)) return;
            NoReconocida?.Invoke(this, new NoReconocidaEventArgs { Texto = e.Result.Text });
        }

        public void Dispose()
        {
            try { reconocedor.RecognizeAsyncCancel(); } catch { /* ya parado */ }
            reconocedor.Dispose();
            sintetizador.Dispose();
        }
    }
}
