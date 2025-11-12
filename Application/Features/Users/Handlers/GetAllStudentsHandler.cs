using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Users.Queries;
using AutoMapper;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllStudentsHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<UserDto>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
    {
        var students = await _context.Users
            .Where(u => u.Role == RoleType.Children)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<UserDto>>(students);
    }
}