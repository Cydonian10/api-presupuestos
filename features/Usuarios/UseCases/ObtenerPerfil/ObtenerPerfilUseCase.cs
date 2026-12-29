using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace ApiPresupuestos.Features.Usuarios;

/// <inheritdoc />
public sealed class ObtenerPerfilUseCase(UserManager<Usuario> userManager) : IObtenerPerfilUseCase
{
    public async Task<PerfilUsuarioDto?> EjecutarAsync(ClaimsPrincipal principal, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var usuario = await userManager.GetUserAsync(principal);
        if (usuario is null)
            return null;

        ct.ThrowIfCancellationRequested();
        var roles = await userManager.GetRolesAsync(usuario);

        return usuario.ToDtoProfile(roles);
    }
}
