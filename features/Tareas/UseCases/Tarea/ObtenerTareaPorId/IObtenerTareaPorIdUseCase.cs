using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Consulta una tarea.</summary>
public interface IObtenerTareaPorIdUseCase
{
    Task<Result<TareaDto>> EjecutarAsync(int id, CancellationToken ct);
}
