using Application.DTOs;
using Application.Features.Payments.Command;
using Application.Features.Payments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener pago por matrícula
    /// </summary>
    [HttpGet("enrollment/{enrollmentId}")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByEnrollment(Guid enrollmentId)
    {
        var query = new GetPaymentsByEnrollmentQuery(enrollmentId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Asignar pago a matrícula
    /// </summary>
    [HttpPost("assign")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AssignPayment([FromBody] AssignPaymentToEnrollmentCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetByEnrollment), new { enrollmentId = result.EnrollmentId }, result);
    }

    /// <summary>
    /// Registrar pago con voucher
    /// </summary>
    [HttpPost("{id}/register")]
    [Authorize(Roles = "Representative,Administrator")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(PaymentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterPayment(Guid id, [FromForm] PaymentRegisterRequest request)
    {
        var command = new RegisterPaymentCommand
        {
            PaymentId = id,
            VoucherFile = request.VoucherFile
        };

        var result = await _mediator.Send(command);
        return Ok(result);
    }
}