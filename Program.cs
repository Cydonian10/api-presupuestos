using ApiPresupuestos.Features.Tareas;
using ApiPresupuestos.Features.Usuarios;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MinimalNow.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var origenesPermitidos = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(origenesPermitidos)
        .AllowAnyHeader()
        .AllowAnyMethod()));

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<Usuario>(options => options.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddProblemDetails();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IObtenerPerfilUseCase, ObtenerPerfilUseCase>();
builder.Services.AddScoped<IActualizarPerfilUseCase, ActualizarPerfilUseCase>();
builder.Services.AddScoped<IValidator<ActualizarPerfilDto>, ActualizarPerfilValidator>();
builder.Services.AddScoped<IRegistrarUsuarioUseCase, RegistrarUsuarioUseCase>();
builder.Services.AddScoped<IValidator<RegistrarUsuarioDto>, RegistrarUsuarioValidator>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITareaRepository, TareaRepository>();
builder.Services.AddScoped<ICrearTareaUseCase, CrearTareaUseCase>();
builder.Services.AddScoped<IValidator<CrearTareaDto>, CrearTareaValidator>();
builder.Services.AddScoped<IListarTareasUseCase, ListarTareasUseCase>();
builder.Services.AddScoped<IObtenerTareaPorIdUseCase, ObtenerTareaPorIdUseCase>();
builder.Services.AddScoped<IActualizarTareaUseCase, ActualizarTareaUseCase>();
builder.Services.AddScoped<IValidator<ActualizarTareaDto>, ActualizarTareaValidator>();
builder.Services.AddScoped<IEliminarTareaUseCase, EliminarTareaUseCase>();

var app = builder.Build();

await InicializadorRoles.InicializarAsync(app.Services, app.Configuration, app.Lifetime.ApplicationStopping);

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

var auth = app.MapGroup("/auth");
auth.MapAuthEndpoints();

app.MapTareasEndpoints();
app.Run();
