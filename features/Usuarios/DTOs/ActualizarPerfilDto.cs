namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Datos personales que el usuario puede modificar.</summary>
public sealed record ActualizarPerfilDto(
    string Nombres,
    string? ApellidoPaterno,
    string? ApellidoMaterno,
    DateOnly? FechaNacimiento);
