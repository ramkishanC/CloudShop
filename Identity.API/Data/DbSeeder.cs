using Identity.API.Entities;
using Identity.API.Enums;
using Microsoft.EntityFrameworkCore;

namespace Identity.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                await context.Database.MigrateAsync();

                var adminEmail = "admin@cloudshop.com";
                var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);

                if (adminUser == null)
                {
                    logger.LogInformation("Seeding Admin User...");
                    context.Users.Add(new User
                    {
                        Id = Guid.NewGuid(),
                        FirstName = "Admin",
                        LastName = "User",
                        Email = adminEmail,
                        PasswordHash = "Admin123!",
                        Role = UserRole.Admin
                    });
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error during database seeding");
            }
        }
    }
}