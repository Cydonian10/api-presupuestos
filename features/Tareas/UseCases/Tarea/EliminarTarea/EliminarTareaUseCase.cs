using ApiPresupuestos.Common;
using MinimalNow.Database;

namespace ApiPresupuestos.Features.Tareas;

/// <inheritdoc />
public sealed class EliminarTareaUseCase(ITareaRepository repository, IUnitOfWork unitOfWork) : IEliminarTareaUseCase
{
    public async Task<Result<Unit>> EjecutarAsync(int id, CancellationToken ct)
    {
        var tarea = await repository.ObtenerAsync(id, ct);
        if (tarea is null)
            return TareaErrores.NoEncontrada(id);

        repository.Eliminar(tarea);
        await unitOfWork.Save(ct);
        return new Unit();
    }
}
