using FluentValidation;

namespace ApiPresupuestos.Features.Tareas;

/// <summary>Valida el título antes de actualizar la tarea.</summary>
public sealed class ActualizarTareaValidator : AbstractValidator<ActualizarTareaDto>
{
    public ActualizarTareaValidator()
    {
        RuleFor(dto => dto.Titulo)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(TareaEntity.LongitudMaximaTitulo).WithMessage("El título admite hasta {MaxLength} caracteres.")
            .OverridePropertyName("titulo");
    }
}
