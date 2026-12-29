namespace ApiPresupuestos.Features.Tareas;

/// <summary>Título y estado que sustituyen a los actuales.</summary>
public sealed record ActualizarTareaDto(string Titulo, [property: System.Text.Json.Serialization.JsonRequired] bool Completada);
