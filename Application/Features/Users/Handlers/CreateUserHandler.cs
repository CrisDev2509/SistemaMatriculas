using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.DTOs;
using Application.Features.Users.Commands;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Handlers;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateUserHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Validar DNI único
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Dni == request.Dni, cancellationToken);

        if (existingUser != null)
            throw new ValidationException([
                new ValidationFailure("DNI", "Ya existe un usuario con este DNI")
            ]);

        // Validar Email único
        var existingEmail = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (existingEmail != null)
            throw new ValidationException([
                new ValidationFailure("Email", "Ya existe un usuario con este email")
            ]);

        var gender = Enum.Parse<GenderType>(request.Gender);
        var role = Enum.Parse<RoleType>(request.Role);

        User user;

        if (role == RoleType.Children)
        {
            if (!request.RepresentativeId.HasValue)
                throw new ValidationException([
                    new ValidationFailure("User", "Un estudiante debe tener un representante")
                ]);

            var representative = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.RepresentativeId.Value, cancellationToken);

            if (representative == null)
                throw new NotFoundException(nameof(User), request.RepresentativeId.Value);

            user = User.CreateStudent(
                request.Name,
                request.Surname,
                request.Dni,
                request.Email,
                gender,
                request.RepresentativeId.Value);
        }
        else if (role == RoleType.Representative)
        {
            user = User.CreateRepresentative(
                request.Name,
                request.Surname,
                request.Dni,
                request.Email,
                gender);
        }
        else
        {
            user = User.CreateAdministrator(
                request.Name,
                request.Surname,
                request.Dni,
                request.Email,
                gender);
        }

        if (!string.IsNullOrEmpty(request.Phone))
        {
            user.UpdateContactInfo(user.Email, request.Phone);
        }

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserDto>(user);
    }
}