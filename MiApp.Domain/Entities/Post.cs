namespace MiApp.Domain.Entities
{
    public class Post
    {
        public Guid Id { get; set; }
        public Guid MusicoId { get; set; }
        public string Contenido { get; set; } = string.Empty;
        public bool EsAnonimo { get; set; } = false;
        public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;

        // Relación con Musico
        public virtual Musico Musico { get; set; } = null!;

        //relación con comentarios
        public virtual ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}