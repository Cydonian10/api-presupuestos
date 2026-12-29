using System.Security.Claims;

namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Obtiene el perfil del usuario autenticado.</summary>
public interface IObtenerPerfilUseCase
{
    Task<PerfilUsuarioDto?> EjecutarAsync(ClaimsPrincipal principal, CancellationToken ct);
}
