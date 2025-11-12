using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Features.Users.Commands;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class LoginHandler: IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var account = await _context.Accounts
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Username == request.Username, cancellationToken);

        if (account == null)
            throw new ValidationException([
            new ValidationFailure("Credencial", "Credenciales inválidas")]);

        if (!_passwordHasher.VerifyPassword(account.PasswordHash, request.Password))
            throw new ValidationException([
                new ValidationFailure("Credencial", "Credenciales inválidas")]);

        account.UpdateLastLogin();

        await _context.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(account.User);

        return new LoginResponse(token, account.UserId, account.User.Role.ToString());
    }
}