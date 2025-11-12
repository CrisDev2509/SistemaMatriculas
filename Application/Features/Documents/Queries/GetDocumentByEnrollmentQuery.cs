using Application.DTOs;
using MediatR;

namespace Application.Features.Documents.Queries;

public record GetDocumentsByEnrollmentQuery(Guid EnrollmentId) : IRequest<List<DocumentDto>>;