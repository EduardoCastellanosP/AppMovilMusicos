namespace MiApp.Domain.Entities
{
    public class Instrumento
    {
        public Guid Id { get; set; }
        public required string Nombre { get; set; } 

        // Relación con Musico
        public virtual ICollection<Musico> Musicos { get; set; } = new List<Musico>();
    }
}