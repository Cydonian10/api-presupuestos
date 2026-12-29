namespace ApiPresupuestos.Features.Tareas;

/// <summary>Datos públicos de una tarea.</summary>
public sealed record TareaDto(int Id, string Titulo, bool Completada);
