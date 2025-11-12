using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Enrollments.Queries;
using AutoMapper;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class GetAllEnrollmentsHandler : IRequestHandler<GetAllEnrollmentsQuery, List<EnrollmentDetailDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllEnrollmentsHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<EnrollmentDetailDto>> Handle(GetAllEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Enrollments
            .Include(e => e.Payment)
            .Include(e => e.Documents)
            .AsQueryable();

        if (!string.IsNullOrEmpty(request.State))
        {
            var state = Enum.Parse<EnrollmentState>(request.State);
            query = query.Where(e => e.EnrollmentState == state);
        }

        if (!string.IsNullOrEmpty(request.Grade))
        {
            var grade = Enum.Parse<Grade>(request.Grade);
            query = query.Where(e => e.Grade == grade);
        }

        if (!string.IsNullOrEmpty(request.Section))
        {
            var section = Enum.Parse<Section>(request.Section);
            query = query.Where(e => e.Section == section);
        }

        var enrollments = await query.ToListAsync(cancellationToken);

        return _mapper.Map<List<EnrollmentDetailDto>>(enrollments);
    }
}