using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Takwene.Infrastructure.Persistence;

public sealed class TakweneDbContextFactory : IDesignTimeDbContextFactory<TakweneDbContext>
{
    public TakweneDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__Takwene")
            ?? "Server=DESKTOP-E1NR634\\SQLEXPRESS;Database=Takwene;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";
        var options = new DbContextOptionsBuilder<TakweneDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new TakweneDbContext(options);
    }
}
