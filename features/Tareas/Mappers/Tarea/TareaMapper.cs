namespace ApiPresupuestos.Features.Tareas;

/// <summary>Convierte entre los datos HTTP y la entidad persistida.</summary>
public static class TareaMapper
{
    public static TareaEntity ToEntity(this CrearTareaDto dto) => new() { Titulo = dto.Titulo.Trim() };

    public static void Actualizar(this TareaEntity tarea, ActualizarTareaDto dto)
    {
        tarea.Titulo = dto.Titulo.Trim();
        tarea.Completada = dto.Completada;
    }

    public static TareaDto ToDto(this TareaEntity tarea) => new(tarea.Id, tarea.Titulo, tarea.Completada);
}
