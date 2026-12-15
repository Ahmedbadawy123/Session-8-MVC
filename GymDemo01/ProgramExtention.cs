using GymDemo01.Contexts;
using GymSystemDemo.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymSystemDemo
{
    public static class ProgramExtention
    {
        public static async Task<WebApplication> MigarteAndSeed(this WebApplication app)
        {
            // After Build -> Container Is Already Created
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync(); // Update-Database 
            }
            // C:\Users\RTX\Desktop\Route\ProjectMVC\GymSystem06\GymDemo01\wwwroot\Files\plans.json
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files"); // C:\Users\RTX\Desktop\Route\ProjectMVC\GymSystem06\GymDemo01
            await GymDataSeeding.SeedAsync(dbContext, folderPath);

            return app;

        }
    }
}
