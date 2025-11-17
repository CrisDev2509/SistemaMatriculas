using Application.Common.Interfaces;
using Infraestructure.Percistence.Interseptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infraestructure.Percistence
{
    public class ApplicationDbContextFactory: IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Conexión de ejemplo para migraciones
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=SistemaMatriculas;Trusted_Connection=True;TrustServerCertificate=True;",
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));

            // Crear un interceptor mínimo para migraciones
            var interceptor = new AuditableEntityInterceptor(new FakeCurrentUserService());

            return new ApplicationDbContext(optionsBuilder.Options, interceptor);
        }
    }
    
    public class FakeCurrentUserService : ICurrentUserService
    {
        public Guid? UserId { get; }
        public string? Username => "System";
        public bool IsAuthenticated { get; }
        public bool IsInRole(string role)
        {
            throw new NotImplementedException();
        }
    }
}
