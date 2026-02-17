namespace MiApp.Domain.Entities
{
    public class Ocupacion
    {
      public Guid Id { get; set; }
      public Guid MusicoId { get; set; }
      public DateTime HoraInicio { get; set; }
      public DateTime? HoraFin { get; set; }
      public string Descripcion { get; set; } = string.Empty; 
    }
}