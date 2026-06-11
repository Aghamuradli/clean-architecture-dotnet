using CleanArchitecture.Application.Abstractions.Auth;
using CleanArchitecture.Application.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CleanArchitecture.Infrastructure.Persistence;

/// <summary>
/// Lets EF Core tools (migrations) build the DbContext at design time without the
/// full application host. Run: dotnet ef migrations add &lt;Name&gt;
/// --project CleanArchitecture.Infrastructure --startup-project CleanArchitecture.Api
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=CleanArchitecture_Design;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options;

        return new ApplicationDbContext(options, new StubDateTime(), new StubCurrentUser());
    }

    private sealed class StubDateTime : IDateTimeService
    {
        public DateTime Now => DateTime.Now;
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private sealed class StubCurrentUser : ICurrentUserService
    {
        public int? UserId => null;
        public string? Role => null;
        public bool IsAuthenticated => false;
    }
}
