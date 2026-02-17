namespace MiApp.Domain.Entities
{
    public class Comentario
    {
        public Guid Id { get; set; }
        public string Contenido { get; set; } = string.Empty;
        public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;
        public bool EsAnonimo { get; set; } = false;

        public Guid PostId { get; set; }
        // Relación con Post
        public virtual Post Post { get; set; } = null!;

        public Guid MusicoId { get; set; }
        // Relación con Musico
        public virtual Musico Musico { get; set; } = null!;
    }
}