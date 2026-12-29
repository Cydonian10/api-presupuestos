namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Datos del perfil del usuario autenticado.</summary>
public sealed record PerfilUsuarioDto(
    string Id,
    string? Email,
    bool EmailConfirmed,
    string? Nombres,
    string? ApellidoPaterno,
    string? ApellidoMaterno,
    DateOnly? FechaNacimiento,
    int? Edad,
    IReadOnlyList<string> Roles);
