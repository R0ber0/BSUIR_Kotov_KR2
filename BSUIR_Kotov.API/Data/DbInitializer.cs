using BSUIR_Kotov.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BSUIR_Kotov.API.Data
{
    public class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.MigrateAsync();

            context.Categories.AddRange(
                new Category { Name = "Стартеры", NormalizedName = "starters" },
                new Category { Name = "Десерты", NormalizedName = "desserts" }
            );
            await context.SaveChangesAsync();

            context.Dishes.AddRange(
                new Dish { Name = "Суп-харчо", Description = "Очень острый, невкусный", Calories = 200, Image = "Images/soup.jpg", CategoryId = 3 },
                new Dish { Name = "Котлета по-киевски", Description = "Хлеб, 80% мяса, 20% сала", Calories = 635, Image = "Images/kotlet.jpg", CategoryId = 4 }
            );
            await context.SaveChangesAsync();
        }
    }
}