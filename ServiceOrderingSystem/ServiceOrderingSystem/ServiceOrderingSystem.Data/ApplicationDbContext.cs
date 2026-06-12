using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ServiceOrderingSystem.Data.Entities;

namespace ServiceOrderingSystem.Data;

/// <summary>
/// Головний контекст бази даних додатку
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }

    // DbSets
    public DbSet<Service> Services { get; set; }
    public DbSet<ServiceCategory> ServiceCategories { get; set; }
    public DbSet<ServiceOption> ServiceOptions { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== ServiceCategory =====
        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.HasMany(e => e.Services)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== Service =====
        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(2000);

            entity.Property(e => e.BasePrice)
                .HasPrecision(18, 2);

            entity.HasMany(e => e.OrderItems)
                .WithOne(e => e.Service)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Options)
                .WithOne(e => e.Service)
                .HasForeignKey(e => e.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.IsActive);
        });

        // ===== ServiceOption =====
        modelBuilder.Entity<ServiceOption>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.Property(e => e.AdditionalPrice)
                .HasPrecision(18, 2);

            entity.HasIndex(e => e.ServiceId);
        });

        // ===== Customer =====
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Phone)
                .HasMaxLength(20);

            entity.Property(e => e.Address)
                .HasMaxLength(500);

            entity.Property(e => e.City)
                .HasMaxLength(100);

            entity.Property(e => e.PostalCode)
                .HasMaxLength(20);

            entity.HasIndex(e => e.UserId).IsUnique();
            entity.HasIndex(e => e.Email);

            entity.HasMany(e => e.Orders)
                .WithOne(e => e.Customer)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== Order =====
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TotalPrice)
                .HasPrecision(18, 2);

            entity.Property(e => e.DiscountAmount)
                .HasPrecision(18, 2)
                .HasDefaultValue(0);

            entity.Property(e => e.TaxAmount)
                .HasPrecision(18, 2)
                .HasDefaultValue(0);

            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.HasIndex(e => e.CustomerId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.PaymentStatus);
            entity.HasIndex(e => e.CreatedAt);

            entity.HasMany(e => e.OrderItems)
                .WithOne(e => e.Order)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== OrderItem =====
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(e => e.TotalPrice)
                .HasPrecision(18, 2);

            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.ServiceId);
        });

        // ===== ApplicationUser =====
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FullName)
                .HasMaxLength(200);
        });

        // ===== Seed Data =====
        SeedData(modelBuilder);
    }

    /// <summary>
    /// Додавання початкових даних
    /// </summary>
    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Категорії
        modelBuilder.Entity<ServiceCategory>().HasData(
            new ServiceCategory { Id = 1, Name = "Товари", Description = "Різноманітні товари та продукти", DisplayOrder = 1 },
            new ServiceCategory { Id = 2, Name = "Доставка", Description = "Послуги доставки", DisplayOrder = 2 },
            new ServiceCategory { Id = 3, Name = "Встановлення", Description = "Послуги встановлення та монтажу", DisplayOrder = 3 },
            new ServiceCategory { Id = 4, Name = "Обслуговування", Description = "Послуги обслуговування та ремонту", DisplayOrder = 4 }
        );

        // Послуги (ціни в гривнях)
        modelBuilder.Entity<Service>().HasData(
            new Service 
            { 
                Id = 1, 
                Name = "Доставка посилки", 
                Description = "Стандартна доставка посилки в межах міста",
                BasePrice = 150,
                CategoryId = 2,
                IsActive = true
            },
            new Service 
            { 
                Id = 2, 
                Name = "Термінова доставка", 
                Description = "Доставка протягом 2 годин",
                BasePrice = 450,
                CategoryId = 2,
                IsActive = true
            },
            new Service 
            { 
                Id = 3, 
                Name = "Встановлення кондиціонера", 
                Description = "Професійне встановлення кондиціонера будь-якого типу",
                BasePrice = 3500,
                CategoryId = 3,
                IsActive = true
            },
            new Service 
            { 
                Id = 4, 
                Name = "Ремонт холодильника", 
                Description = "Діагностика та ремонт холодильника",
                BasePrice = 1800,
                CategoryId = 4,
                IsActive = true
            }
        );

        // Опції послуг
        modelBuilder.Entity<ServiceOption>().HasData(
            new ServiceOption 
            { 
                Id = 1, 
                ServiceId = 1, 
                Name = "Пакування", 
                Description = "Додаткове захисне пакування",
                AdditionalPrice = 50
            },
            new ServiceOption 
            { 
                Id = 2, 
                ServiceId = 1, 
                Name = "Страхування", 
                Description = "Страхування посилки на суму до 10 000 грн",
                AdditionalPrice = 120
            },
            new ServiceOption 
            { 
                Id = 3, 
                ServiceId = 2, 
                Name = "Супровід", 
                Description = "Супровід доставки дзвінком водія",
                AdditionalPrice = 30
            }
        );
    }
}
