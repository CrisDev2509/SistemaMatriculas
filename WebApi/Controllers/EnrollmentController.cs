using Application.DTOs;
using Application.Features.Enrollments.Commands;
using Application.Features.Enrollments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EnrollmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener matrícula por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EnrollmentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetEnrollmentByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener matrículas pendientes de revisión
    /// </summary>
    [HttpGet("pending")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(List<EnrollmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPending()
    {
        var query = new GetPendingEnrollmentsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Crear nueva matrícula
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Representative,Administrator")]
    [ProducesResponseType(typeof(EnrollmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Enviar matrícula a revisión
    /// </summary>
    [HttpPost("{id}/submit")]
    [Authorize(Roles = "Representative,Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitForReview(Guid id)
    {
        var command = new SubmitEnrollmentForReviewCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Aprobar matrícula
    /// </summary>
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(Guid id)
    {
        var command = new ApprovedEnrollmentCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Rechazar matrícula
    /// </summary>
    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectEnrollmentCommand command)
    {
        if (id != command.EnrollmentId)
            return BadRequest("ID mismatch");

        await _mediator.Send(command);
        return NoContent();
    }
}