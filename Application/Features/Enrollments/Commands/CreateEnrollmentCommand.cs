using Application.DTOs;
using MediatR;

namespace Application.Features.Enrollments.Commands;

public class CreateEnrollmentCommand : IRequest<EnrollmentDto>
{
    public Guid RepresentativeId { get; init; }
    public Guid ChildId { get; init; }
    public string EnrollmentType { get; init; } = null!;
    public string Grade { get; init; } = null!;
    public string Section { get; init; } = null!;
}