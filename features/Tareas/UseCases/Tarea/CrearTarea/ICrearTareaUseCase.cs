using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Crea una tarea pendiente.</summary>
public interface ICrearTareaUseCase
{
    Task<Result<TareaDto>> EjecutarAsync(CrearTareaDto dto, CancellationToken ct);
}
