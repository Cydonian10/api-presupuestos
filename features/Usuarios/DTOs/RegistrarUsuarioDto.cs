namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Datos para registrar una cuenta.</summary>
public sealed record RegistrarUsuarioDto(
    string Email,
    string Password,
    string Nombres);
