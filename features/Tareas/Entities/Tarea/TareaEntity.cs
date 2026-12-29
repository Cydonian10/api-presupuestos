namespace ApiPresupuestos.Features.Tareas;

/// <summary>Tarea pendiente o completada.</summary>
public sealed class TareaEntity
{
    public const int LongitudMaximaTitulo = 150;
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public bool Completada { get; set; }
}
