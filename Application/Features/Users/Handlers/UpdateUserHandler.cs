using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Users.Commands;
using Domain.Entities;
using Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
            throw new NotFoundException(nameof(User), request.Id);

        var email = request.Email;
        var phone = string.IsNullOrEmpty(request.Phone) ? null : request.Phone;

        user.UpdateContactInfo(email, phone);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}