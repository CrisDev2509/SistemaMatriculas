using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Users.Commands;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class ChangePasswordHandler: IRequestHandler<ChangePasswordCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public ChangePasswordHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.UserId == request.UserId, cancellationToken);

        if (account == null)
            throw new NotFoundException("No se encontró una cuenta para este usuario");

        // Verificar contraseña actual
        if (!_passwordHasher.VerifyPassword(account.PasswordHash, request.CurrentPassword))
            throw new ValidationException([
            new ValidationFailure("Contraseña", "La contraseña actual es incorrecta")]);

        var newHashedPassword = _passwordHasher.HashPassword(request.NewPassword);

        account.ChangePassword(newHashedPassword);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}