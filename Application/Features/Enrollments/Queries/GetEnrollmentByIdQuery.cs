using Application.DTOs;
using MediatR;

namespace Application.Features.Enrollments.Queries;

public record GetEnrollmentByIdQuery(Guid EnrollmentId) : IRequest<EnrollmentDetailDto>;