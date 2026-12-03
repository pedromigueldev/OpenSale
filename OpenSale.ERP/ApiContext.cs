
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Model;

namespace OpenSale.ERP;

public class ApiContext(DbContextOptions<ApiContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
} 