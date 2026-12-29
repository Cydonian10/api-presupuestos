using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Tareas;

/// <inheritdoc />
public sealed class ObtenerTareaPorIdUseCase(ITareaRepository repository) : IObtenerTareaPorIdUseCase
{
    public async Task<Result<TareaDto>> EjecutarAsync(int id, CancellationToken ct)
    {
        var tarea = await repository.ObtenerAsync(id, ct);
        if (tarea is null)
            return TareaErrores.NoEncontrada(id);

        return tarea.ToDto();
    }
}
