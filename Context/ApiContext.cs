
using Microsoft.EntityFrameworkCore;
using OpenSale.Model;

namespace OpenSale.Context;
public class ApiContext(DbContextOptions<ApiContext> options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Connection String", o => o.SetPostgresVersion(18, 0));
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
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<BaseModel>()
                .Property(e => e.Id)
                .HasDefaultValueSql("uuidv7()");
    }
}