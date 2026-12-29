namespace ApiPresupuestos.Features.Tareas;

/// <inheritdoc />
public sealed class ListarTareasUseCase(ITareaRepository repository) : IListarTareasUseCase
{
    public async Task<IReadOnlyList<TareaDto>> EjecutarAsync(CancellationToken ct)
    {
        var tareas = await repository.ListarAsync(ct);
        return tareas.Select(t => t.ToDto()).ToList();
    }
}
