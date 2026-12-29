using ApiPresupuestos.Common;
using FluentValidation;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Rutas del CRUD de tareas.</summary>
public static class TareaEndpoints
{
    public static RouteGroupBuilder MapTareasEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/tareas").WithTags("Tareas");

        grupo.MapPost("/", async (CrearTareaDto dto, IValidator<CrearTareaDto> validator,
            ICrearTareaUseCase caso, CancellationToken ct) =>
        {
            var validacion = await validator.ValidateAsync(dto, ct);
            if (!validacion.IsValid)
                return Error.Validacion(validacion).ToProblemDetails();

            var resultado = await caso.EjecutarAsync(dto, ct);
            return resultado.ToHttpResult(t => TypedResults.Created($"/tareas/{t.Id}", t));
        })
        .WithName("CrearTarea")
        .WithSummary("Crea una tarea pendiente")
        .Produces<TareaDto>(201)
        .ProducesValidationProblem();

        grupo.MapGet("/", async (IListarTareasUseCase caso, CancellationToken ct) =>
        {
            var resultado = await caso.EjecutarAsync(ct);
            return TypedResults.Ok(resultado);
        })
        .WithName("ListarTareas")
        .WithSummary("Lista las tareas por ID")
        .Produces<IReadOnlyList<TareaDto>>(200);

        grupo.MapGet("/{id:int}", async (int id, IObtenerTareaPorIdUseCase caso, CancellationToken ct) =>
        {
            var resultado = await caso.EjecutarAsync(id, ct);
            return resultado.ToHttpResult(t => TypedResults.Ok(t));
        })
        .WithName("ObtenerTareaPorId")
        .WithSummary("Consulta una tarea")
        .Produces<TareaDto>(200)
        .ProducesProblem(404);

        grupo.MapPut("/{id:int}", async (int id, ActualizarTareaDto dto, IValidator<ActualizarTareaDto> validator,
            IActualizarTareaUseCase caso, CancellationToken ct) =>
        {
            var validacion = await validator.ValidateAsync(dto, ct);
            if (!validacion.IsValid)
                return Error.Validacion(validacion).ToProblemDetails();

            var resultado = await caso.EjecutarAsync(id, dto, ct);
            return resultado.ToHttpResult(t => TypedResults.Ok(t));
        })
        .WithName("ActualizarTarea")
        .WithSummary("Actualiza el título y el estado")
        .Produces<TareaDto>(200)
        .ProducesValidationProblem()
        .ProducesProblem(404);

        grupo.MapDelete("/{id:int}", async (int id, IEliminarTareaUseCase caso, CancellationToken ct) =>
        {
            var resultado = await caso.EjecutarAsync(id, ct);
            return resultado.ToHttpResult(_ => TypedResults.NoContent());
        })
        .WithName("EliminarTarea")
        .WithSummary("Elimina una tarea")
        .Produces(204)
        .ProducesProblem(404);

        return grupo;
    }
}
