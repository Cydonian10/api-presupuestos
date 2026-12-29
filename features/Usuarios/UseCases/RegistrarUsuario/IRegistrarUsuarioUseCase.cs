using ApiPresupuestos.Common;

namespace ApiPresupuestos.Features.Usuarios;

public interface IRegistrarUsuarioUseCase
{
    Task<Result<Unit>> EjecutarAsync(RegistrarUsuarioDto dto, CancellationToken ct);
}
