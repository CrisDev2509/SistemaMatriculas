using Application.Features.Users.Commands;
using FluentValidation;

namespace Application.Validators.Users;

public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.Surname)
            .NotEmpty().WithMessage("El apellido es requerido")
            .MaximumLength(100).WithMessage("El apellido no puede exceder 100 caracteres");

        RuleFor(x => x.Dni)
            .NotEmpty().WithMessage("El DNI es requerido")
            .Length(8).WithMessage("El DNI debe tener 8 dígitos")
            .Matches(@"^\d{8}$").WithMessage("El DNI debe contener solo números");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es requerido")
            .EmailAddress().WithMessage("El email no es válido");

        RuleFor(x => x.Phone)
            .Matches(@"^\d{9}$").WithMessage("El teléfono debe tener 9 dígitos")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("El género es requerido")
            .Must(BeValidGender).WithMessage("Género inválido");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("El rol es requerido")
            .Must(BeValidRole).WithMessage("Rol inválido");

        RuleFor(x => x.RepresentativeId)
            .NotEmpty().WithMessage("El representante es requerido")
            .When(x => x.Role == "Student");
    }

    private bool BeValidGender(string gender)
    {
        return Enum.TryParse<Domain.Enums.GenderType>(gender, out _);
    }

    private bool BeValidRole(string role)
    {
        return Enum.TryParse<Domain.Enums.RoleType>(role, out _);
    }
}