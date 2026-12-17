using Coordinator.Models;
using Microsoft.EntityFrameworkCore;

namespace Coordinator.Data;

public static class DatabaseSeeder
{
    public static async System.Threading.Tasks.Task SeedAsync(
        ApplicationDbContext db,
        IConfiguration configuration)
    {
        await EnsureUserAsync(
            db,
            configuration["Bootstrap:AdminUsername"],
            configuration["Bootstrap:AdminPassword"],
            "admin@example.com",
            "Admin");

        await EnsureUserAsync(
            db,
            configuration["Bootstrap:WorkerUsername"],
            configuration["Bootstrap:WorkerPassword"],
            "worker@example.com",
            "Worker");
    }

    private static async System.Threading.Tasks.Task EnsureUserAsync(
        ApplicationDbContext db,
        string? username,
        string? password,
        string email,
        string role)
    {
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                $"Bootstrap credentials for {role} are missing.");
        }

        var existing = await db.Users
            .SingleOrDefaultAsync(u => u.Username == username);

        if (existing != null)
        {
            if (existing.Role != role)
            {
                throw new InvalidOperationException(
                    $"Unexpected role for user {username}.");
            }

            return;
        }

        db.Users.Add(new User
        {
            Username = username,
            Email = email,
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(password),
            Role = role
        });

        await db.SaveChangesAsync();
    }
}