using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Documents.Commands;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documents.Handlers;

public class DeleteDocumentHandler: IRequestHandler<DeleteDocumentCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DeleteDocumentHandler(
        IApplicationDbContext context,
        IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<Unit> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId, cancellationToken);

        if (document == null)
            throw new NotFoundException(nameof(Document), request.DocumentId);

        // Eliminar archivo del storage
        await _fileStorageService.DeleteFileAsync(document.Path);

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}