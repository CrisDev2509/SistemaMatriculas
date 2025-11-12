using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Users.Queries;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class GetEnrollmentsByRepresentativeHandler : IRequestHandler<GetEnrollmentsByRepresentativeQuery, List<EnrollmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetEnrollmentsByRepresentativeHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<EnrollmentDto>> Handle(GetEnrollmentsByRepresentativeQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await _context.Enrollments
            .Where(e => e.RepresentativeId == request.RepresentativeId)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<EnrollmentDto>>(enrollments);
    }
}