using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using Infraestructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infraestructure.Percistence;

public class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            if (await context.Users.AnyAsync())
            {
                logger.LogInformation("La base de datos ya contiene datos. No se ejecutará el seed.");
                return;
            }

            logger.LogInformation("Iniciando seed de datos...");

            var passwordHasher = new PasswordHasherService();

            // ----------------------------
            // Usuario administrador
            // ----------------------------
            var adminUser = User.CreateAdministrator(
                "Admin",
                "Sistema",
                "12345678",
                "admin@sistemamatriculas.com",
                GenderType.Male
            );

            adminUser.UpdateContactInfo("admin@sistemamatriculas.com", "987654321");

            // Crear cuenta antes de agregar al contexto
            var adminPassword = passwordHasher.HashPassword("Admin123!");
            adminUser.CreateAccount("admin", adminPassword);

            context.Users.Add(adminUser);

            // ----------------------------
            // Representante
            // ----------------------------
            var representative = User.CreateRepresentative(
                "Juan",
                "Pérez García",
                "87654321",
                "juan.perez@example.com",
                GenderType.Male
            );

            representative.UpdateContactInfo("juan.perez@example.com", "912345678");

            // Crear cuenta antes de agregar al contexto
            var repPassword = passwordHasher.HashPassword("Rep123!");
            representative.CreateAccount("jperez", repPassword);

            // ----------------------------
            // Estudiante (hijo del representante)
            // ----------------------------
            var student = User.CreateStudent(
                "María",
                "Pérez López",
                "11223344",
                "maria.perez@example.com",
                GenderType.Female,
                representative.Id
            );

            representative.AddChild(student);

            // Agregar usuarios al contexto **en orden**
            context.Users.Add(representative);
            context.Users.Add(student);

            // Guardar todos los cambios de una vez
            await context.SaveChangesAsync();

            logger.LogInformation("Seed de datos completado exitosamente");
            logger.LogInformation("Usuario admin creado: admin / Admin123!");
            logger.LogInformation("Usuario representante creado: jperez / Rep123!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error durante el seed de datos");
            throw;
        }
    }
}