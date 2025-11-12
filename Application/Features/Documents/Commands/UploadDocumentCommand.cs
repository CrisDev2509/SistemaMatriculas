using Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.Documents.Commands;

public record UploadDocumentCommand : IRequest<DocumentDto>
{
    public Guid EnrollmentId { get; init; }
    public string DocumentType { get; init; } = null!;
    public IFormFile File { get; init; } = null!;
}