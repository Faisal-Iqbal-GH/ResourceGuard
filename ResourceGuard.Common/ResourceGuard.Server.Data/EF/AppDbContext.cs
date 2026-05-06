using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ResourceGuard.Server.Data.EF.Entities;
using ResourceGuard.Server.Data.EF.Enum;

namespace ResourceGuard.Server.Data;
    public class AppDbContext : IdentityDbContext<ApplicationUser>
{
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    // Sample DbSet - replace with your actual entities
    //public DbSet<Product> Products { get; set; }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    base.OnModelCreating(modelBuilder);

    //    // Configure your entities here
    //    modelBuilder.Entity<Product>(entity =>
    //    {
    //        entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
    //    });
    //}

    // Registering your 10 Entities
    public DbSet<SystemSetting> SystemSettings { get; set; }
    public DbSet<UnitOfMeasure> UnitsOfMeasure { get; set; }
    public DbSet<Resource> Resources { get; set; }
    public DbSet<ResourceStock> ResourceStocks { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<ProductComponent> ProductComponents { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<ProductionOrder> ProductionOrders { get; set; }
    public DbSet<ResourceIssuance> ResourceIssuances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Configure Decimal Precision for accurate auditing
        // This ensures 4 decimal places for ingredients (e.g., 0.0001 kg)
        foreach (var property in modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetProperties())
            .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(4);
        }

        // 2. Specific Configuration for Waste Tolerance (smaller scale)
        modelBuilder.Entity<Recipe>()
            .Property(r => r.WasteTolerancePercentage)
            .HasPrecision(5, 2);

        // 3. Relationships & Constraints
        modelBuilder.Entity<Resource>()
            .HasIndex(r => r.SKU)
            .IsUnique();

        // Prevent accidental deletion of Units if Resources are using them
        modelBuilder.Entity<Resource>()
            .HasOne(r => r.UnitOfMeasure)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // 1. Seed Units of Measure (Universal List)
        modelBuilder.Entity<UnitOfMeasure>().HasData(
            new UnitOfMeasure { Id = 1, Name = "Meter", Abbreviation = "m" },
            new UnitOfMeasure { Id = 2, Name = "Kilogram", Abbreviation = "kg" },
            new UnitOfMeasure { Id = 3, Name = "Gram", Abbreviation = "g" },
            new UnitOfMeasure { Id = 4, Name = "Yard", Abbreviation = "yd" },
            new UnitOfMeasure { Id = 5, Name = "Piece", Abbreviation = "pc" },
            new UnitOfMeasure { Id = 6, Name = "Litre", Abbreviation = "L" }
        );

        // 2. Seed a Default System Setting
        // Note: You can change ActiveIndustry based on who you are selling to
        modelBuilder.Entity<SystemSetting>().HasData(
            new SystemSetting
            {
                Id = 1,
                BusinessName = "Default Embroidery House",
                ActiveIndustry = IndustryType.Textile
            }
        );
    }
}

