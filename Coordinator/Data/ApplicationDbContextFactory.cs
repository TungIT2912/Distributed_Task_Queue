using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coordinator.Data;

public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection")
            ?? "Server=localhost;Database=DistributedTaskQueue;User=taskqueue;";

        var options = new DbContextOptionsBuilder<
            ApplicationDbContext>();

        options.UseMySql(
            connectionString,
            new MySqlServerVersion(new Version(8, 0, 21)));

        return new ApplicationDbContext(options.Options);
    }
}