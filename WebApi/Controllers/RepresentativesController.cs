using Application.DTOs;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Representative,Administrator")]
public class RepresentativesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RepresentativesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener representante con sus hijos
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWithChildren(Guid id)
    {
        var query = new GetRepresentativeWithChildrenQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener matrículas del representante
    /// </summary>
    [HttpGet("{id}/enrollments")]
    [ProducesResponseType(typeof(List<EnrollmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnrollments(Guid id)
    {
        var query = new GetEnrollmentsByRepresentativeQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}