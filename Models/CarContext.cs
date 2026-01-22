using Microsoft.EntityFrameworkCore;

namespace CarLectureDemo.Models
{
    public class CarContext(DbContextOptions<CarContext> options) : DbContext(options)
    {
        public DbSet<Car> Cars { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().HasData(
                new Car { CarId = 1, Make = "Toyota", Model = "Camry", Year = 2020 },
                new Car { CarId = 2, Make = "Honda", Model = "Civic", Year = 2019 },
                new Car { CarId = 3, Make = "Ford", Model = "Mustang", Year = 2021 }
            );

            modelBuilder.Entity<CarDetails>().HasData(
                new CarDetails { CarId = 1,  Color = "Red", Horsepower = 203, EngineType= "2.5L 4-Cylinder" },
                new CarDetails { CarId = 2, Color = "Blue", Horsepower=200, EngineType= "2.0L 4-Cylinder" },
                new CarDetails { CarId = 3,  Color = "Black", Horsepower=300, EngineType= "5.0L V8" }
            );
        }
    }
}
