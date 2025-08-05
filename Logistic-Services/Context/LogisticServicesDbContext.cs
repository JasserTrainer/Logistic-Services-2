using Logistic_Services.Models;
using Microsoft.EntityFrameworkCore;

namespace Logistic_Services.Context
{
    public class LogisticServicesDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderServiceEmployee> OrderServiceEmployees { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Testimoial> Testimoials { get; set; }
        public LogisticServicesDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Shared Configurations for All Entities
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var entity = modelBuilder.Entity(entityType.ClrType);

                // Primary Key
                entity.HasKey("Id");
                entity.Property<int>("Id").UseIdentityColumn();

                // IsDeleted
                if (entityType.FindProperty("IsDeleted") != null)
                {
                    entity.Property<bool>("IsDeleted")
                        .HasDefaultValue(false);
                }
            }

            // User Entity
            modelBuilder.Entity<User>()
                .ToTable("Users")
                .HasIndex(u => u.Email)
                .IsUnique();

            // Service Entity
            modelBuilder.Entity<Service>()
                .ToTable("Services")
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category Entity
            modelBuilder.Entity<Category>()
                .ToTable("Categories");

            // Order Entity
            modelBuilder.Entity<Order>()
                .ToTable("Orders")
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Testimoial>()
               .ToTable("Testimoials")
               .HasOne<User>()
               .WithMany()
               .HasForeignKey(o => o.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne<PaymentMethod>()
                .WithMany()
                .HasForeignKey(o => o.PaymentMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderServiceEmployee Entity
            modelBuilder.Entity<OrderServiceEmployee>()
                .ToTable("OrderServiceEmployees")
                .HasOne<Order>()
                .WithMany()
                .HasForeignKey(ose => ose.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderServiceEmployee>()
                .HasOne<Service>()
                .WithMany()
                .HasForeignKey(ose => ose.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderServiceEmployee>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(ose => ose.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // PaymentMethod Entity
            modelBuilder.Entity<PaymentMethod>()
                .ToTable("PaymentMethods");


            // Seed Data (Optional)
            SeedData(modelBuilder);
        }


        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Ahmad",
                    LastName = "Ali",
                    Email = "ahmad.ali@example.com",
                    Password = "hashedpassword1", // Replace with actual hashed password
                    Phone = "+962790123456",
                    CountryCode = "JO",
                    Nationality = "Jordanian",
                    UserType = "Admin",
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new User
                {
                    Id = 2,
                    FirstName = "Obada",
                    LastName = "Saleh",
                    Email = "obada.saleh@example.com",
                    Password = "hashedpassword2",
                    Phone = "+962790654321",
                    CountryCode = "SY",
                    Nationality = "Syrian",
                    UserType = "Customer",
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Transportation",
                    Description = "Services related to logistics transportation.",
                    Image = "transportation.jpg",
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 2,
                    Name = "Warehousing",
                    Description = "Services related to storage and warehousing.",
                    Image = "warehousing.jpg",
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );

            // Seed Services
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Name = "Truck Rental",
                    Description = "Rental service for logistics trucks.",
                    Image = "truck_rental.jpg",
                    Price = 200.0f,
                    Unit = "Per Day",
                    CategoryId = 1,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new Service
                {
                    Id = 2,
                    Name = "Cold Storage",
                    Description = "Storage service for perishable goods.",
                    Image = "cold_storage.jpg",
                    Price = 500.0f,
                    Unit = "Per Month",
                    CategoryId = 2,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );

            // Seed PaymentMethods
            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod
                {
                    Id = 1,
                    VisaNumber = "4111111111111111",
                    Code = "123",
                    ExpireDate = new DateTime(2025, 12, 31),
                    Balance = 1000.0f,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                },
                new PaymentMethod
                {
                    Id = 2,
                    VisaNumber = "5555555555554444",
                    Code = "456",
                    ExpireDate = new DateTime(2026, 06, 30),
                    Balance = 500.0f,
                    CreationDate = DateTime.UtcNow,
                    IsDeleted = false
                }
            );
        }

    }
}
