using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Actualiza el título y el estado.</summary>
public interface IActualizarTareaUseCase
{
    Task<Result<TareaDto>> EjecutarAsync(int id, ActualizarTareaDto dto, CancellationToken ct);
}
