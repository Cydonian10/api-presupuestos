using System.Security.Claims;
using ApiPresupuestos.Common;
using FluentValidation;
using Microsoft.AspNetCore.Routing.Patterns;

namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Rutas adicionales de autenticación y perfil.</summary>
public static class UsuarioEndpoints
{
    /// <summary>Conserva las rutas de Identity y sustituye el registro por el personalizado.</summary>
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder grupo)
    {
        grupo.MapIdentityApi<Usuario>().Add(endpoint =>
        {
            if (endpoint is RouteEndpointBuilder ruta &&
                ruta.RoutePattern.PathSegments.LastOrDefault()?.Parts.SingleOrDefault()
                    is RoutePatternLiteralPart { Content: "register" })
            {
                ruta.Metadata.Add(new SuppressMatchingMetadata());
                ruta.Metadata.Add(new ExcludeFromDescriptionAttribute());
            }
        });

        return grupo.MapUsuarioEndpoints();
    }

    public static RouteGroupBuilder MapUsuarioEndpoints(this RouteGroupBuilder grupo)
    {
        grupo.MapPost("/register", async (
            RegistrarUsuarioDto dto, IValidator<RegistrarUsuarioDto> validator,
            IRegistrarUsuarioUseCase caso, CancellationToken ct) =>
        {
            var validacion = await validator.ValidateAsync(dto, ct);
            if (!validacion.IsValid)
                return Error.Validacion(validacion).ToProblemDetails();

            var resultado = await caso.EjecutarAsync(dto, ct);
            return resultado.ToHttpResult(_ => TypedResults.Ok());
        })
        .AllowAnonymous()
        .WithTags("Usuarios")
        .WithName("RegistrarUsuario")
        .WithSummary("Registra un usuario con sus datos personales")
        .Produces(200)
        .ProducesValidationProblem();

        grupo.MapGet("/profile", async (
            ClaimsPrincipal principal, IObtenerPerfilUseCase caso, CancellationToken ct) =>
        {
            var perfil = await caso.EjecutarAsync(principal, ct);
            return perfil is null
                ? Results.Unauthorized()
                : Results.Ok(perfil);
        })
        .RequireAuthorization()
        .WithTags("Usuarios")
        .WithName("ObtenerPerfilUsuario")
        .WithSummary("Obtiene el perfil y los roles del usuario autenticado")
        .Produces<PerfilUsuarioDto>(200)
        .Produces(401);

        grupo.MapPut("/profile", async (
            ClaimsPrincipal principal, ActualizarPerfilDto dto, IValidator<ActualizarPerfilDto> validator,
            IActualizarPerfilUseCase caso, CancellationToken ct) =>
        {
            var validacion = await validator.ValidateAsync(dto, ct);
            if (!validacion.IsValid)
                return Error.Validacion(validacion).ToProblemDetails();

            var resultado = await caso.EjecutarAsync(principal, dto, ct);
            return resultado.ToHttpResult(perfil => TypedResults.Ok(perfil));
        })
        .RequireAuthorization()
        .WithTags("Usuarios")
        .WithName("ActualizarPerfilUsuario")
        .WithSummary("Actualiza los datos personales del usuario autenticado")
        .Produces<PerfilUsuarioDto>(200)
        .ProducesValidationProblem()
        .ProducesProblem(401)
        .ProducesProblem(409);

        return grupo;
    }
}
