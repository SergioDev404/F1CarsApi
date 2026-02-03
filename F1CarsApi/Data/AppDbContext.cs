    using Microsoft.EntityFrameworkCore;
    using F1CarsApi.Models;


    namespace F1CarsApi.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            public DbSet<Car> Cars { get; set; }
            public DbSet<Team> Teams { get; set; }
        }
    }
