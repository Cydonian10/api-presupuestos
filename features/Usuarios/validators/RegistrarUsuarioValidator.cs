using FluentValidation;

namespace ApiPresupuestos.Features.Usuarios;

public sealed class RegistrarUsuarioValidator : AbstractValidator<RegistrarUsuarioDto>
{
    public RegistrarUsuarioValidator()
    {
        RuleFor(dto => dto.Email)
            .NotEmpty().EmailAddress().MaximumLength(256)
            .OverridePropertyName("email");

        RuleFor(dto => dto.Password)
            .NotEmpty()
            .OverridePropertyName("password");

        RuleFor(dto => dto.Nombres)
            .NotEmpty().MaximumLength(100)
            .OverridePropertyName("nombres");
    }
}
