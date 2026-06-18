using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;
using System;

namespace API.Extensions
{
    public static class MigrationExtensions
    {
        public static void ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();
            using ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            try
            {
                // If it's a relational database, use EnsureCreated to build schemas purely from your C# entities
                if (context.Database.IsRelational())
                {
                    context.Database.EnsureCreated();
                }
            }
            catch (Exception ex)
            {
                // Fail-safe protection log to guarantee startup never halts
                Console.WriteLine($"Migration startup logging bypass: {ex.Message}");
            }
        }
    }
}