using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Payments.Command;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Payments.Handler;

public class RegisterPaymentHandler: IRequestHandler<RegisterPaymentCommand, PaymentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;

    public RegisterPaymentHandler(
        IApplicationDbContext context,
        IFileStorageService fileStorageService,
        IMapper mapper)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
    }

    public async Task<PaymentDto> Handle(RegisterPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken);

        if (payment == null)
            throw new NotFoundException(nameof(Payment), request.PaymentId);

        // Subir voucher
        using var stream = request.VoucherFile.OpenReadStream();
        var voucherPath = await _fileStorageService.UploadFileAsync(
            stream,
            request.VoucherFile.FileName,
            "vouchers");

        payment.RegisterPayment(voucherPath);

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PaymentDto>(payment);
    }
}