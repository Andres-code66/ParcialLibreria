namespace ParcialLibreria.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public int IdLibreria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
    }
}
