using GymManagementSystem.Context;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagementSystem
{
    public static class ProgramExtention
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
           using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending =(await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} Pending migraarion" , pending.Count);
                await dbContext.Database.MigrateAsync();
            }
            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext , seedPath , logger);
        } 
    }
}
