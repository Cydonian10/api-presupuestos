using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Consultas y cambios pendientes sobre la tabla de tareas.</summary>
public sealed class TareaRepository(ApplicationDbContext db) : ITareaRepository
{
    public void Agregar(TareaEntity tarea) => db.Tareas.Add(tarea);
    public void Eliminar(TareaEntity tarea) => db.Tareas.Remove(tarea);

    public Task<List<TareaEntity>> ListarAsync(CancellationToken ct) =>
        db.Tareas.AsNoTracking().OrderBy(t => t.Id).ToListAsync(ct);

    public Task<TareaEntity?> ObtenerAsync(int id, CancellationToken ct) =>
        db.Tareas.SingleOrDefaultAsync(t => t.Id == id, ct);
}
