using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Errores de negocio de las tareas.</summary>
public static class TareaErrores
{
    public static Error NoEncontrada(int id) =>
        new("Tarea.NoEncontrada", $"No existe la tarea con ID {id}.", TipoError.NoEncontrado);
}
