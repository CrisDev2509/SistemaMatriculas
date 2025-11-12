using Application.Features.Enrollments.Commands;
using FluentValidation;

namespace Aplication.Validators.Enrollment;

public class CreateEnrollmentValidator : AbstractValidator<CreateEnrollmentCommand>
{
    public CreateEnrollmentValidator()
    {
        RuleFor(x => x.RepresentativeId)
            .NotEmpty().WithMessage("El representante es requerido");
        
        RuleFor(x => x.ChildId)
            .NotEmpty().WithMessage("El estudiante es requerido");

        RuleFor(x => x.EnrollmentType)
            .NotEmpty().WithMessage("El tipo de matrícula es requerido")
            .Must(BeValidEnrollmentType).WithMessage("Tipo de matrícula inválido");

        RuleFor(x => x.Grade)
            .NotEmpty().WithMessage("El grado es requerido");

        RuleFor(x => x.Section)
            .NotEmpty().WithMessage("La sección es requerida");
    }
    
    private bool BeValidEnrollmentType(string type)
    {
        return Enum.TryParse<Domain.Enums.EnrollmentType>(type, out _);
    }
}