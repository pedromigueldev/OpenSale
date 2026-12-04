
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace OpenSale.ERP;

public class ApplicationUser : IdentityUser
{
    public bool IsActive { get; set; } = true;
}


public class ApiContext(DbContextOptions<ApiContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Domain.Model.City>()
            .HasOne<Domain.Model.State>()
            .WithMany()
            .HasForeignKey(c => c.FederalUnityCode)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public DbSet<Domain.Model.State> States => Set<Domain.Model.State>();
    public DbSet<Domain.Model.City> Cities => Set<Domain.Model.City>();
} 