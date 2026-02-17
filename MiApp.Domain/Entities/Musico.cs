using MiApp.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace MiApp.Domain.Entities
{
    public class Musico : IdentityUser<Guid>
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public  int Edad { get; set; }
        
        public string? FotoPerfilUrl { get; set; }
        
        // El semáforo que diseñamos
        public EstadoDisponibilidad Estado { get; set; } = EstadoDisponibilidad.Disponible;
        public bool ManualDisponibilidadOverride { get; set; } = false;

        // Redes Sociales
        public string? InstagramUrl { get; set; }
        public string? TikTokUrl { get; set; }
        public string? YoutubeUrl { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        // Relaciones
        public virtual ICollection<Ocupacion> Ocupaciones { get; set; } = new List<Ocupacion>();
      
        public virtual ICollection<Instrumento> Instrumentos { get; set; } = new List<Instrumento>();
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
         public virtual ICollection<Genero> Generos { get; set; } = new List<Genero>();

    }
}