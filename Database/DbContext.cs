using ApiPresupuestos.Features.Tareas;
using Microsoft.EntityFrameworkCore;

namespace MinimalNow.Database;

/// <summary>Contexto de acceso a los datos de la aplicación.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  public DbSet<TareaEntity> Tareas => Set<TareaEntity>();

  /// <inheritdoc />
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
  }
}
