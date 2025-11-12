using Application.Features.Payments.Command;
using FluentValidation;

namespace Application.Validators.Payments;

public class RegisterPaymentValidator: AbstractValidator<RegisterPaymentCommand>
{
    public RegisterPaymentValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotEmpty().WithMessage("El ID del pago es requerido");

        RuleFor(x => x.VoucherFile)
            .NotNull().WithMessage("El voucher es requerido")
            .Must(file => file.Length > 0).WithMessage("El archivo está vacío")
            .Must(BeValidImage).WithMessage("Solo se permiten imágenes (jpg, jpeg, png, pdf)");
    }

    private bool BeValidImage(Microsoft.AspNetCore.Http.IFormFile file)
    {
        if (file == null) return false;
        
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        return allowedExtensions.Contains(extension);
    }
}