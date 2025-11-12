using Application.DTOs;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StudentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener todos los estudiantes
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? grade, [FromQuery] string? section)
    {
        var query = new GetAllStudentsQuery { Grade = grade, Section = section };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener matrículas del estudiante
    /// </summary>
    [HttpGet("{id}/enrollments")]
    [ProducesResponseType(typeof(List<EnrollmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnrollments(Guid id)
    {
        var query = new GetStudentEnrollmentsQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}