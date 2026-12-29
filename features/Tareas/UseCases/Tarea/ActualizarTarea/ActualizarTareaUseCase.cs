using ApiPresupuestos.Common;
using MinimalNow.Database;

namespace ApiPresupuestos.Features.Tareas;

/// <inheritdoc />
public sealed class ActualizarTareaUseCase(ITareaRepository repository, IUnitOfWork unitOfWork) : IActualizarTareaUseCase
{
    public async Task<Result<TareaDto>> EjecutarAsync(int id, ActualizarTareaDto dto, CancellationToken ct)
    {
        var tarea = await repository.ObtenerAsync(id, ct);
        if (tarea is null)
            return TareaErrores.NoEncontrada(id);

        tarea.Actualizar(dto);
        await unitOfWork.Save(ct);
        return tarea.ToDto();
    }
}
