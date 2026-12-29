using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Usuario de la aplicación gestionado por Identity.</summary>
public class Usuario : IdentityUser
{
    /// <summary>Nombres del usuario.</summary>
    [MaxLength(100)]
    public string? Nombres { get; set; }

    /// <summary>Apellido paterno del usuario.</summary>
    [MaxLength(100)]
    public string? ApellidoPaterno { get; set; }

    /// <summary>Apellido materno del usuario.</summary>
    [MaxLength(100)]
    public string? ApellidoMaterno { get; set; }
}
