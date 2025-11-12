using Application.DTOs;
using MediatR;

namespace Application.Features.Enrollments.Queries;

public record GetPendingEnrollmentsQuery : IRequest<List<EnrollmentDto>>;