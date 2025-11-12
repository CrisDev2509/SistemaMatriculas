using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Documents.Queries;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documents.Handlers;

public class DownloadDocumentHandler : IRequestHandler<DownloadDocumentQuery, DocumentFileResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DownloadDocumentHandler(
        IApplicationDbContext context,
        IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<DocumentFileResult> Handle(DownloadDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId, cancellationToken);

        if (document == null)
            throw new NotFoundException(nameof(Document), request.DocumentId);

        var fileStream = await _fileStorageService.DownloadFileAsync(document.Path);

        var contentType = document.Extension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            _ => "application/octet-stream"
        };

        return new DocumentFileResult(fileStream, document.Name, contentType);
    }
}