namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Convierte los datos de registro y perfil del usuario.</summary>
public static class UsuarioMapper
{
    public static Usuario ToEntity(this RegistrarUsuarioDto dto) => new()
    {
        UserName = dto.Email.Trim(),
        Email = dto.Email.Trim(),
        Nombres = dto.Nombres.Trim()
    };

    public static PerfilUsuarioDto ToDtoProfile(this Usuario usuario, IEnumerable<string> roles)
    {
        return new PerfilUsuarioDto(
            usuario.Id,
            usuario.Email,
            usuario.EmailConfirmed,
            usuario.Nombres,
            usuario.ApellidoPaterno,
            usuario.ApellidoMaterno,
            usuario.FechaNacimiento,
            CalcularEdad(usuario.FechaNacimiento),
            roles.ToArray());
    }

    private static int? CalcularEdad(DateOnly? fechaNacimiento)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        if (fechaNacimiento is not { } nacimiento || nacimiento > hoy)
            return null;

        var edad = hoy.Year - nacimiento.Year;

        if (nacimiento.AddYears(edad) > hoy)
            edad--;

        return edad;
    }
}
