using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using DoAnTotNghiep.Data;

namespace DoAnTotNghiep
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();

                try
                {
                    // ✅ Lấy DbContextFactory an toàn
                    var factory = services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
                    await using (var context = factory.CreateDbContext())
                    {
                        // ✅ Áp dụng Migration tự động
                        await context.Database.MigrateAsync();
                        logger.LogInformation("✅ Database migrated successfully.");

                        // ✅ Seed dữ liệu mẫu
                        SeedData.Initialize(context, logger);
                    }

                    // ✅ Seed Roles + Admin user (Identity)
                    await SeedIdentity.SeedRolesAndAdminAsync(services);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "❌ An error occurred during database initialization or seeding.");
                    throw;
                }
            }

            await host.RunAsync();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
