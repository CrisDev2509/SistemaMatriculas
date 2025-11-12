using Application.DTOs;
using Application.Features.Documents.Commands;
using Application.Features.Documents.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DocumentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener documentos por matrícula
    /// </summary>
    [HttpGet("enrollment/{enrollmentId}")]
    [ProducesResponseType(typeof(List<DocumentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByEnrollment(Guid enrollmentId)
    {
        var query = new GetDocumentsByEnrollmentQuery(enrollmentId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Subir documento
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [Authorize(Roles = "Representative,Administrator")]
    [ProducesResponseType(typeof(DocumentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(UploadDocumentRequest request)
    {
        var command = new UploadDocumentCommand
        {
            EnrollmentId = request.EnrollmentId,
            DocumentType = request.DocumentType,
            File = request.File
        };

        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetByEnrollment), new { request.EnrollmentId }, result);
    }

    /// <summary>
    /// Descargar documento
    /// </summary>
    [HttpGet("{id}/download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id)
    {
        var query = new DownloadDocumentQuery(id);
        var result = await _mediator.Send(query);
        return File(result.FileStream, result.ContentType, result.FileName);
    }

    /// <summary>
    /// Eliminar documento
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Representative,Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteDocumentCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }
}