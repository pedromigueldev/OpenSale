
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using OpenSale.Web.Components.Pages.CEST.Data;
using OpenSale.Web.Model.SaleUpload;
using OpenSale.Web.Components.Pages.Client.Data;
using OpenSale.Web.Components.Pages.NCM.Data;
using OpenSale.Web.Components.Pages.Store.Data;
using OpenSale.Web.Components.Pages.Supplier.Data;

namespace OpenSale.Web.Context;

public class ApiContext(DbContextOptions<ApiContext> options) : IdentityDbContext<User>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NCM>(entity =>
        {
            entity.Property(e => e.InitialTerm)
                .HasConversion(
                    v => v.ToUniversalTime(),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            
            entity.Property(e => e.EndTerm)
                .HasConversion(
                    v => v.ToUniversalTime(),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        });

        modelBuilder.Entity<SaleHeaderUpload>()
        .HasIndex(x => new
        {
            x.StoreId,
            x.PosNumber,
            x.SaleDate,
            x.SequentialNumber
        })
        .IsUnique();

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Where(e => typeof(BaseModel).IsAssignableFrom(e.ClrType)))
        {
            var method = typeof(ApiContext)
                .GetMethod(nameof(SetGlobalQueryFilter), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(entityType.ClrType);
            
            method.Invoke(null, [modelBuilder]);
        }
    }


    private static void SetGlobalQueryFilter<TEntity>(ModelBuilder builder) where TEntity : BaseModel
    {
        builder.Entity<TEntity>().HasQueryFilter(e => e.Status == Status.ACTIVE);
    }
    public override int SaveChanges()
    {
        ApplyRules();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyRules();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyRules()
    {
        foreach (var entry in ChangeTracker.Entries<BaseModel>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.Status = Status.ACTIVE;

                foreach (var prop in entry.Properties)
                {
                    if (prop.Metadata.ClrType == typeof(string) && prop.CurrentValue is string s)
                    {
                        prop.CurrentValue = s.ToUpper();
                    }
                }
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;

                foreach (var prop in entry.Properties)
                {
                    if (prop.Metadata.ClrType == typeof(string) && prop.CurrentValue is string s)
                    {
                        prop.CurrentValue = s.ToUpper();
                    }
                }
            }

            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                entry.Entity.Status = Status.DELETED;
            }
        }
    }

    public DbSet<Brand> Brand { get; set; } = null!;
    public DbSet<Cest> Cest { get; set; } = null!;
    public DbSet<Client> Client { get; set; } = null!;
    public DbSet<CST> CST { get; set; } = null!;
    public DbSet<EAN> EAN { get; set; } = null!;
    public DbSet<Group> Group { get; set; } = null!;
    public DbSet<NCM> NCM { get; set; } = null!;
    public DbSet<Product> Product { get; set; } = null!;
    public DbSet<ProductPrice> ProductPrice { get; set; } = null!;
    public DbSet<ProductSupplier> ProductSupplier { get; set; } = null!;
    public DbSet<ProductUnit> ProductUnit { get; set; } = null!;
    public DbSet<Section> Section { get; set; } = null!;
    public DbSet<Store> Store { get; set; } = null!;
    public DbSet<Subgroup> Subgroup { get; set; } = null!;
    public DbSet<Supplier> Supplier { get; set; } = null!;
    public DbSet<StockLocation> StockLocation { get; set; } = null!;
    public DbSet<Stock> Stock { get; set; } = null!;
    public DbSet<StockFlows> StockFlows { get; set; } = null!;
    public DbSet<StockRequest> StockRequest { get; set; } = null!;
    public DbSet<TaxClassification> TaxClassification { get; set; } = null!;
    public DbSet<City> City { get; set; } = null!;
    public DbSet<Model.State> State { get; set; } = null!;
    public DbSet<TableA> TableA { get; set; } = null!;
    public DbSet<TableB> TableB { get; set; } = null!;
    public DbSet<Similar> Similar { get; set; } = null!;
    public DbSet<Encarte> Encarte { get; set; } = null!;
    public DbSet<AccountChartRegister> AccountChartRegister { get; set; } = null!;
    public DbSet<Bank> Banks { get; set; } = null!;
    public DbSet<CurrentAccount> CurrentAccounts { get; set; } = null!; 
    public DbSet<Debt> Debt { get; set; } = null!; 
    public DbSet<Payment> Payment { get; set; } = null!; 
    public DbSet<CurrentAccountMovement> CurrentAccountMovements { get; set; }
    public DbSet<PaymentOptions> PaymentOptions { get; set; }
    public DbSet<PaymentType> PaymentType { get; set; }
    public DbSet<SaleUpload> SaleUploads { get; set; }
    public DbSet<Subsystem> Subsystems { get; set; }
    public DbSet<Cfop> Cfop { get; set; }
    public DbSet<Tributacao> Tributacao { get; set; }
    public DbSet<ImpostoFederal> ImpostoFederal { get; set; }
    public DbSet<TabelaBPisCofins> TabelaBPisCofins { get; set; }
} 