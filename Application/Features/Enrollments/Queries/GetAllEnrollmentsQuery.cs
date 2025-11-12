using Application.DTOs;
using MediatR;

namespace Application.Features.Enrollments.Queries;

public record GetAllEnrollmentsQuery : IRequest<List<EnrollmentDetailDto>>
{
    public string? State { get; init; }
    public string? Grade { get; init; }
    public string? Section { get; init; }
}