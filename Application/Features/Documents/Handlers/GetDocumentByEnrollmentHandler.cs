using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Documents.Queries;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Documents.Handlers;

public class GetDocumentByEnrollmentHandler : IRequestHandler<GetDocumentsByEnrollmentQuery, List<DocumentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorageService;

    public GetDocumentByEnrollmentHandler(
        IApplicationDbContext context,
        IMapper mapper,
        IFileStorageService fileStorageService)
    {
        _context = context;
        _mapper = mapper;
        _fileStorageService = fileStorageService;
    }

    public async Task<List<DocumentDto>> Handle(GetDocumentsByEnrollmentQuery request, CancellationToken cancellationToken)
    {
        var documents = await _context.Documents
            .Where(d => d.EnrollmentId == request.EnrollmentId)
            .ToListAsync(cancellationToken);

        var documentDtos = _mapper.Map<List<DocumentDto>>(documents);

        // Agregar URLs
        foreach (var dto in documentDtos)
        {
            var document = documents.First(d => d.Id == dto.Id);
            var documentDto = dto;
            documentDto = dto with { Url = _fileStorageService.GetFileUrl(document.Path) };
        }

        return documentDtos;
    }
}