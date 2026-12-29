namespace ApiPresupuestos.Features.Tareas;

/// <summary>Acceso a tareas dentro de la unidad de trabajo.</summary>
public interface ITareaRepository
{
    void Agregar(TareaEntity tarea);
    void Eliminar(TareaEntity tarea);
    Task<List<TareaEntity>> ListarAsync(CancellationToken ct);
    Task<TareaEntity?> ObtenerAsync(int id, CancellationToken ct);
}
