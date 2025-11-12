using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;

public record GetEnrollmentsByRepresentativeQuery(Guid RepresentativeId) : IRequest<List<EnrollmentDto>>;