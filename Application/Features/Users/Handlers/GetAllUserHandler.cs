using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Users.Queries;
using AutoMapper;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class GetAllUserHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllUserHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrEmpty(request.Role))
        {
            var role = Enum.Parse<RoleType>(request.Role);
            query = query.Where(u => u.Role == role);
        }

        var users = await query.ToListAsync(cancellationToken);

        return _mapper.Map<List<UserDto>>(users);
    }
}