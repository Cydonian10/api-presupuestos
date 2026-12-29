using FluentValidation;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Valida el título antes de crear la tarea.</summary>
public sealed class CrearTareaValidator : AbstractValidator<CrearTareaDto>
{
    public CrearTareaValidator()
    {
        RuleFor(dto => dto.Titulo)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(TareaEntity.LongitudMaximaTitulo).WithMessage("El título admite hasta {MaxLength} caracteres.")
            .OverridePropertyName("titulo");
    }
}
