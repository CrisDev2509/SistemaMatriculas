using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Enrollments.Commands;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Enrollments.Handler;

public class CreateEnrollmentHandler : IRequestHandler<CreateEnrollmentCommand, EnrollmentDto>
{
   private readonly IApplicationDbContext _context;
   private readonly IMapper _mapper;

   public CreateEnrollmentHandler(IApplicationDbContext context, IMapper mapper)
   {
      _context = context;
      _mapper = mapper;
   }

   public async Task<EnrollmentDto> Handle(CreateEnrollmentCommand request, CancellationToken cancellationToken)
   {
      var representative =
         await _context.Users.FirstOrDefaultAsync(u => u.Id == request.RepresentativeId, cancellationToken);
      
      if(representative == null)
         throw new NotFoundException(nameof(User), request.RepresentativeId);

      var child = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.ChildId, cancellationToken);
      
      if(child == null)
         throw new NotFoundException(nameof(User), request.ChildId);
      
      var enrollmentType = Enum.Parse<EnrollmentType>(request.EnrollmentType);
      var grade = Enum.Parse<Grade>(request.Grade);
      var section = Enum.Parse<Section>(request.Section);

      var enrollment = Enrollment.Create(
         request.RepresentativeId,
         request.ChildId,
         enrollmentType,
         grade,
         section);
      
      _context.Enrollments.Add(enrollment);
      await _context.SaveChangesAsync(cancellationToken);
      
      return _mapper.Map<EnrollmentDto>(enrollment);
   }
}