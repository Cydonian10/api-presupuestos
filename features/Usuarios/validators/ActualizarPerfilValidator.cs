using FluentValidation;

namespace ApiPresupuestos.Features.Usuarios;

public sealed class ActualizarPerfilValidator : AbstractValidator<ActualizarPerfilDto>
{
    public ActualizarPerfilValidator()
    {
        RuleFor(dto => dto.Nombres)
            .NotEmpty().WithMessage("Los nombres son obligatorios.")
            .MaximumLength(100)
            .OverridePropertyName("nombres");

        RuleFor(dto => dto.ApellidoPaterno)
            .MaximumLength(100)
            .OverridePropertyName("apellidoPaterno");

        RuleFor(dto => dto.ApellidoMaterno)
            .MaximumLength(100)
            .OverridePropertyName("apellidoMaterno");

        RuleFor(dto => dto.FechaNacimiento)
            .Must(fecha => fecha is null || fecha.Value <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("La fecha de nacimiento no puede ser futura.")
            .OverridePropertyName("fechaNacimiento");
    }
}
