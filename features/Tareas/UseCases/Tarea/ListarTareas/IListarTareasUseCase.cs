namespace ApiPresupuestos.Features.Tareas;

/// <summary>Lista las tareas por ID.</summary>
public interface IListarTareasUseCase
{
    Task<IReadOnlyList<TareaDto>> EjecutarAsync(CancellationToken ct);
}
