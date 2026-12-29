using System.Security.Claims;
using ApiPresupuestos.Common;
using Microsoft.AspNetCore.Identity;

namespace ApiPresupuestos.Features.Usuarios;

/// <inheritdoc />
public sealed class ActualizarPerfilUseCase(UserManager<Usuario> userManager) : IActualizarPerfilUseCase
{
    public async Task<Result<PerfilUsuarioDto>> EjecutarAsync(
        ClaimsPrincipal principal, ActualizarPerfilDto dto, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var usuario = await userManager.GetUserAsync(principal);
        if (usuario is null)
            return new Error("Usuario.NoAutenticado", "La cuenta del usuario no está disponible.", TipoError.NoAutenticado);

        usuario.Actualizar(dto);

        ct.ThrowIfCancellationRequested();
        var resultado = await userManager.UpdateAsync(usuario);
        if (!resultado.Succeeded)
        {
            if (resultado.Errors.Any(error => error.Code == userManager.ErrorDescriber.ConcurrencyFailure().Code))
                return new Error("Usuario.Conflicto", "El perfil fue modificado. Vuelve a consultar los datos.", TipoError.Conflicto);

            var errores = resultado.Errors
                .GroupBy(error => error.Code)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(error => error.Description).ToArray());

            return new Error("Usuario.PerfilInvalido", "Revisa los datos del perfil.", TipoError.Validacion, errores);
        }

        ct.ThrowIfCancellationRequested();
        var roles = await userManager.GetRolesAsync(usuario);
        return usuario.ToDtoProfile(roles);
    }
}
