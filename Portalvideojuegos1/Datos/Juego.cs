namespace Portalvideojuegos1.Datos
{
    /// <summary>Fila de la tabla Juegos.</summary>
    public class Juego
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = "";
        public string Plataforma { get; set; } = "";
        public string Genero { get; set; } = "";
        public decimal Precio { get; set; }
        public string? Caratula { get; set; }
    }
}
