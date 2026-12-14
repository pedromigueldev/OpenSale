using Xunit;

namespace OpenSale.ERP.Services.Seeding;

public class SeedingTest
{
    readonly TestDbContextFactory _factory;
    public SeedingTest()
    {
        _factory = new TestDbContextFactory();

        using var db = _factory.CreateDbContext();
        db.SaveChanges();
    }
}