using Application.DTOs;
using MediatR;

namespace Application.Features.Users.Queries;

public record GetAllStudentsQuery : IRequest<List<UserDto>>
{
    public string? Grade { get; init; }
    public string? Section { get; init; }
}