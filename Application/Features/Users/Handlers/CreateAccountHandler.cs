using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Users.Commands;
using Domain.Entities;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class CreateAccountHandler: IRequestHandler<CreateAccountCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public CreateAccountHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Unit> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Account)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
            throw new NotFoundException(nameof(User), request.UserId);

        // Validar username único
        var existingAccount = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Username == request.Username, cancellationToken);

        if (existingAccount != null)
            throw new ValidationException([
            new ValidationFailure("Cuenta", "Ya existe una cuenta con este username")]);

        var hashedPassword = _passwordHasher.HashPassword(request.Password);

        user.CreateAccount(request.Username, hashedPassword);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}