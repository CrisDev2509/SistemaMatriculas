using Application.DTOs;
using Application.Features.Enrollments.Queries;
using Application.Features.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public class AdministratorsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdministratorsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Crear cuenta para usuario
    /// </summary>
    [HttpPost("accounts")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand command)
    {
        await _mediator.Send(command);
        return CreatedAtAction(nameof(CreateAccount), null);
    }

    /// <summary>
    /// Cambiar contraseña
    /// </summary>
    [HttpPost("accounts/change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
    {
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Obtener estadísticas de matrículas
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(EnrollmentStatisticsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatistics()
    {
        var query = new GetEnrollmentStatisticsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener todas las matrículas con filtros
    /// </summary>
    [HttpGet("enrollments")]
    [ProducesResponseType(typeof(List<EnrollmentDetailDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllEnrollments(
        [FromQuery] string? state,
        [FromQuery] string? grade,
        [FromQuery] string? section)
    {
        var query = new GetAllEnrollmentsQuery
        {
            State = state,
            Grade = grade,
            Section = section
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }
}