using ApiPresupuestos.Common;
using MinimalNow.Database;

namespace ApiPresupuestos.Features.Tareas;

/// <inheritdoc />
public sealed class CrearTareaUseCase(ITareaRepository repository, IUnitOfWork unitOfWork) : ICrearTareaUseCase
{
    public async Task<Result<TareaDto>> EjecutarAsync(CrearTareaDto dto, CancellationToken ct)
    {
        var tarea = dto.ToEntity();
        repository.Agregar(tarea);
        await unitOfWork.Save(ct);
        return tarea.ToDto();
    }
}
