using System.Security.Claims;
using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Actualiza los datos personales del usuario autenticado.</summary>
public interface IActualizarPerfilUseCase
{
    Task<Result<PerfilUsuarioDto>> EjecutarAsync(ClaimsPrincipal principal, ActualizarPerfilDto dto, CancellationToken ct);
}
