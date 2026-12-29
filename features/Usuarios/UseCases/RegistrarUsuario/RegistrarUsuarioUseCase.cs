using ApiPresupuestos.Common;
using Microsoft.AspNetCore.Identity;

namespace ApiPresupuestos.Features.Usuarios;

public sealed class RegistrarUsuarioUseCase(UserManager<Usuario> userManager) : IRegistrarUsuarioUseCase
{
    public async Task<Result<Unit>> EjecutarAsync(RegistrarUsuarioDto dto, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var usuario = dto.ToEntity();
        var resultado = await userManager.CreateAsync(usuario, dto.Password);

        if (resultado.Succeeded)
            return new Unit();

        var errores = resultado.Errors
            .GroupBy(error => error.Code)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(error => error.Description).ToArray());

        return new Error("Usuario.RegistroInvalido", "Revisa los datos de registro.", TipoError.Validacion, errores);
    }
}
