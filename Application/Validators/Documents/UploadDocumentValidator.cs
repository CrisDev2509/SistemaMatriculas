using Application.Features.Documents.Commands;
using FluentValidation;

namespace Application.Validators.Documents;

public class UploadDocumentValidator: AbstractValidator<UploadDocumentCommand>
{
    public UploadDocumentValidator()
    {
        RuleFor(x => x.EnrollmentId)
            .NotEmpty().WithMessage("El ID de matrícula es requerido");

        RuleFor(x => x.DocumentType)
            .NotEmpty().WithMessage("El tipo de documento es requerido")
            .Must(BeValidDocumentType).WithMessage("Tipo de documento inválido");

        RuleFor(x => x.File)
            .NotNull().WithMessage("El archivo es requerido")
            .Must(file => file.Length > 0).WithMessage("El archivo está vacío")
            .Must(file => file.Length <= 5 * 1024 * 1024).WithMessage("El archivo no puede superar 5MB")
            .Must(BeValidFileType).WithMessage("Solo se permiten archivos PDF, JPG, JPEG, PNG");
    }

    private bool BeValidDocumentType(string type)
    {
        return Enum.TryParse<Domain.Enums.DocumentType>(type, out _);
    }

    private bool BeValidFileType(Microsoft.AspNetCore.Http.IFormFile file)
    {
        if (file == null) return false;
        
        var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        return allowedExtensions.Contains(extension);
    }
}