using MiApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiApp.Infrastructure.Persistence
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
      public DbSet<Musico> Musicos { get; set; }
      public DbSet<Genero> Generos { get; set; }
      public DbSet<Instrumento> Instrumentos { get; set; }
      public DbSet<Ocupacion> Ocupaciones { get; set; }
      public DbSet<Post> Posts { get; set; }      
      public DbSet<Comentario> Comentarios { get; set; }

       protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
    }
}