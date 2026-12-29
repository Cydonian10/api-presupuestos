using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

namespace ApiPresupuestos.Features.Usuarios;

/// <summary>Inicializa los roles de Identity y la primera cuenta administrativa.</summary>
public static class InicializadorRoles
{
    public static async Task InicializarAsync(IServiceProvider services, IConfiguration configuration, CancellationToken ct)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Usuario>>();

        await using var transaccion = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        foreach (var rol in new[] { RolesAplicacion.Admin, RolesAplicacion.User })
        {
            if (!await roleManager.RoleExistsAsync(rol))
                Verificar(await roleManager.CreateAsync(new IdentityRole(rol)), $"crear el rol {rol}");
        }

        var emailAdmin = configuration["BootstrapAdmin:Email"]?.Trim();
        var passwordAdmin = configuration["BootstrapAdmin:Password"];

        if (!string.IsNullOrWhiteSpace(emailAdmin) || !string.IsNullOrEmpty(passwordAdmin))
        {
            if (string.IsNullOrWhiteSpace(emailAdmin) || string.IsNullOrEmpty(passwordAdmin))
                throw new InvalidOperationException("Configura BootstrapAdmin:Email y BootstrapAdmin:Password juntos.");

            if ((await userManager.GetUsersInRoleAsync(RolesAplicacion.Admin)).Count == 0)
            {
                if (await userManager.FindByEmailAsync(emailAdmin) is not null)
                    throw new InvalidOperationException("El correo del administrador inicial ya pertenece a una cuenta. Configura un correo nuevo.");

                var admin = new Usuario
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    Nombres = "Administrador"
                };

                Verificar(await userManager.CreateAsync(admin, passwordAdmin), "crear el administrador inicial");
                Verificar(await userManager.AddToRoleAsync(admin, RolesAplicacion.Admin), "asignar el rol ADMIN");
            }
        }

        var usuariosSinRoles = await db.Users
            .Where(usuario => !db.UserRoles.Any(rol => rol.UserId == usuario.Id))
            .ToListAsync(ct);

        foreach (var usuario in usuariosSinRoles)
            Verificar(await userManager.AddToRoleAsync(usuario, RolesAplicacion.User), "asignar el rol USER");

        await transaccion.CommitAsync(ct);
    }

    private static void Verificar(IdentityResult resultado, string operacion)
    {
        if (!resultado.Succeeded)
            throw new InvalidOperationException($"No se pudo {operacion}: {string.Join(", ", resultado.Errors.Select(error => error.Description))}");
    }
}
