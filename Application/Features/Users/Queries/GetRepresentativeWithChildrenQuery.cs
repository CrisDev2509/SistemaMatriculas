using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;

public record GetRepresentativeWithChildrenQuery(Guid RepresentativeId) : IRequest<UserDetailDto>;