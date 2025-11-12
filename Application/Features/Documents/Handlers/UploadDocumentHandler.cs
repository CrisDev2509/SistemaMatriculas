using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Documents.Commands;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documents.Handlers;

public class UploadDocumentHandler : IRequestHandler<UploadDocumentCommand, DocumentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;

    public UploadDocumentHandler(
        IApplicationDbContext context,
        IFileStorageService fileStorageService,
        IMapper mapper)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
    }

    public async Task<DocumentDto> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, cancellationToken);

        if (enrollment == null)
            throw new NotFoundException(nameof(Enrollment), request.EnrollmentId);

        // Subir archivo
        using var stream = request.File.OpenReadStream();
        var extension = Path.GetExtension(request.File.FileName);
        var filePath = await _fileStorageService.UploadFileAsync(
            stream,
            request.File.FileName,
            $"documents/{request.EnrollmentId}");

        var documentType = Enum.Parse<DocumentType>(request.DocumentType);

        enrollment.AddDocument(
            request.File.FileName,
            extension,
            filePath,
            documentType);

        await _context.SaveChangesAsync(cancellationToken);

        var document = enrollment.Documents.Last();
        var documentDto = _mapper.Map<DocumentDto>(document);
        documentDto = documentDto with { Url = _fileStorageService.GetFileUrl(filePath) };

        return documentDto;
    }
}