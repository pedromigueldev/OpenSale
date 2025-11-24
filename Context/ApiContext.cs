
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OpenSale.Model;
using CsvHelper;
using System.Globalization;
using CsvHelper.Configuration;

namespace OpenSale.Context;

public class ApiContext(DbContextOptions<ApiContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.ShortId).ValueGeneratedOnAdd();
        });
        modelBuilder.Entity<PersonBaseModel>(entity =>
        {
            entity.Property(e => e.ShortId).ValueGeneratedOnAdd();
        });

        base.OnModelCreating(modelBuilder);
    }
    public override int SaveChanges()
    {
        var entries = ChangeTracker.Entries<BaseModel>();
        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;

            entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
        return base.SaveChanges();
    }

    public DbSet<Brand> Brand { get; set; } = null!;
    public DbSet<Cest> Cest { get; set; } = null!;
    public DbSet<Client> Client { get; set; } = null!;
    public DbSet<CST> CST { get; set; } = null!;
    public DbSet<EAN> EAN { get; set; } = null!;
    public DbSet<Group> Group { get; set; } = null!;
    public DbSet<NCM> NCM { get; set; } = null!;
    public DbSet<NCMCest> NCMCest { get; set; } = null!;
    public DbSet<Product> Product { get; set; } = null!;
    public DbSet<ProductPrice> ProductPrice { get; set; } = null!;
    public DbSet<ProductSupplier> ProductSupplier { get; set; } = null!;
    public DbSet<Section> Section { get; set; } = null!;
    public DbSet<Store> Store { get; set; } = null!;
    public DbSet<Subgroup> Subgroup { get; set; } = null!;
    public DbSet<Supplier> Supplier { get; set; } = null!;
    public DbSet<TaxClassification> TaxClassification { get; set; } = null!;
    public DbSet<City> City { get; set; } = null!;
    public DbSet<State> State { get; set; } = null!;
}