using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Enrollments.Queries;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class GetEnrollmentByIdHandler : IRequestHandler<GetEnrollmentByIdQuery, EnrollmentDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetEnrollmentByIdHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<EnrollmentDetailDto> Handle(GetEnrollmentByIdQuery request, CancellationToken cancellationToken)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Payment)
            .Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == request.EnrollmentId, cancellationToken);
        
        if (enrollment is null)
            throw new NotFoundException(nameof(Enrollment), request.EnrollmentId);
        
        return _mapper.Map<EnrollmentDetailDto>(enrollment);
    }
}