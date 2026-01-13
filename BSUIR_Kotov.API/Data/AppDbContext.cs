using BSUIR_Kotov.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Kotov.API.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Category> Categories { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}