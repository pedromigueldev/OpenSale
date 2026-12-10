
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Net.Http.Headers;
using OpenSale.Domain.Model;

namespace OpenSale.ERP;

public class ApplicationUser : IdentityUser
{
    public bool IsActive { get; set; } = true;
}

public class CityIdConverter() : ValueConverter<CityId, int>(id => id.Key, id => new CityId(id));
public class StateIdConverter() : ValueConverter<StateId, int>(id => id.Key, id => new StateId(id));

public class ApiContext(DbContextOptions<ApiContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<CityId>().HaveConversion<CityIdConverter>();
        configurationBuilder.Properties<StateId>().HaveConversion<StateIdConverter>();
    }

    public DbSet<State> States => Set<State>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Bank> Banks => Set<Bank>();
    public DbSet<CurrentAccount> CurrentAccounts => Set<CurrentAccount>();
} 