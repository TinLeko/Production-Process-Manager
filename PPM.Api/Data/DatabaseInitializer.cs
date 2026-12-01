using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PPM.Api.Models;
using PPM.Api.Services.Interfaces;

namespace PPM.Api.Data
{
    public static class DatabaseInitializer
    {
        private const int MaxAttempts = 30;

        public static async Task InitializeAsync(IServiceProvider services, CancellationToken ct = default)
        {
            using var scope = services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");
            var _context = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    if (_context.Database.GetMigrations().Any())
                        await _context.Database.MigrateAsync(ct);
                    else
                        await _context.Database.EnsureCreatedAsync(ct);
                    break;
                }
                catch (Exception ex) when (attempt < MaxAttempts && ex is not OperationCanceledException)
                {
                    logger.LogWarning("Database not ready (attempt {Attempt}/{Max}): {Message}", attempt, MaxAttempts, ex.Message);
                    await Task.Delay(TimeSpan.FromSeconds(3), ct);
                }
            }

            await SeedAsync(_context,
                scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
                scope.ServiceProvider.GetRequiredService<IConfiguration>(),
                logger, ct);
        }

        private static async Task SeedAsync(ApplicationDBContext db, IPasswordHasher hasher, IConfiguration config, ILogger logger, CancellationToken ct)
        {
            if (await db.Users.AnyAsync(ct))
                return;

            var adminRole = await db.UserRoles.FirstAsync(r => r.Name == "Admin", ct);
            var userRole = await db.UserRoles.FirstAsync(r => r.Name == "User", ct);

            db.Users.Add(new User
            {
                FirstName = "Adada",
                LastName = "Admin",
                Email = "admin@gmail.com".Trim().ToLowerInvariant(),
                Password = hasher.Hash("Admin123!"),
                RoleId = adminRole.Id
            });

            var assembly = new WorkPosition { Name = "Assembly Station", Description = "Assembles components." };
            var quality = new WorkPosition { Name = "Quality Control", Description = "Checks the quality of finished products." };
            var packaging = new WorkPosition { Name = "Maker", Description = "Making items." };
            db.WorkPositions.AddRange(assembly, quality, packaging);

            db.Users.AddRange(
                new User { FirstName = "Melo", LastName = "Lavar", Email = "melo@gmail.com", Password = hasher.Hash("User123!"), RoleId = userRole.Id, WorkPosition = assembly },
                new User { FirstName = "Mary", LastName = "Jane", Email = "mary@gmail.com", Password = hasher.Hash("User123!"), RoleId = userRole.Id, WorkPosition = quality },
                new User { FirstName = "Mark", LastName = "Marky", Email = "mark@gmail.com", Password = hasher.Hash("User123!"), RoleId = userRole.Id });

            await db.SaveChangesAsync(ct);
            logger.LogWarning("Admin account: {Email}.", "admin@gmail.com");
        }
    }
}