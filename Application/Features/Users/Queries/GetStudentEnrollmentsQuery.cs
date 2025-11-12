using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;

public record GetStudentEnrollmentsQuery(Guid StudentId) : IRequest<List<EnrollmentDto>>;