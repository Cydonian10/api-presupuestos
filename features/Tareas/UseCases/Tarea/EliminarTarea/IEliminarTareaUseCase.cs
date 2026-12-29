using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Elimina una tarea.</summary>
public interface IEliminarTareaUseCase
{
    Task<Result<Unit>> EjecutarAsync(int id, CancellationToken ct);
}
