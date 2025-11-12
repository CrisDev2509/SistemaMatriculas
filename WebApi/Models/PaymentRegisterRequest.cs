using Microsoft.AspNetCore.Mvc;

namespace WebApi.Models;

public class PaymentRegisterRequest
{
    [FromForm(Name = "voucherFile")]
    public IFormFile VoucherFile { get; set; } = default!;
}