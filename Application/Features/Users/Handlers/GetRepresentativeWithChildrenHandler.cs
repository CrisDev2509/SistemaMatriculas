using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Users.Queries;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class GetRepresentativeWithChildrenHandler: IRequestHandler<GetRepresentativeWithChildrenQuery, UserDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetRepresentativeWithChildrenHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserDetailDto> Handle(GetRepresentativeWithChildrenQuery request, CancellationToken cancellationToken)
    {
        var representative = await _context.Users
            .Include(u => u.Children)
            .Include(u => u.Account)
            .FirstOrDefaultAsync(u => u.Id == request.RepresentativeId && u.Role == RoleType.Representative, cancellationToken);

        if (representative == null)
            throw new NotFoundException(nameof(User), request.RepresentativeId);

        return _mapper.Map<UserDetailDto>(representative);
    }
}