
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Domain.Common;
using OpenSale.Domain.Dto;
using OpenSale.Domain.Model;
using OpenSale.ERP.Interfaces;
using SmartCtor.Monadics;
using ImmutableDomain.EntityFrameworkCore.Implementation;

namespace OpenSale.ERP.Features.Products;

public class ProductsService(IDbContextFactory<ApiContext> dbContextFactory) : IService<Product, ProductDto, ProductOptional, int> {
    public async Task<Result<ProductDto, ErrorDomain>> CreateAsync(ProductDto dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }

    public async Task<Option<ErrorDomain>> DeleteAsync(int id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var test = await db.Products.FindAsync([id], cancellationToken);

        if (test is not Product found) return new ErrorDomain("Products.Delete", $"Product of code {id} was not found");

        db.Products.Remove(found);
        try 
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException e)
        {
            return new ErrorDomain("Product.DeleteAsync", e.InnerException?.Message ?? e.Message);
        }

        return Option<ErrorDomain>.None;
    }

    public async Task<Result<(IEnumerable<ProductDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<Product> filter, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

		// TODO: add navigation for prices, stocks and suppliers
        var entity = db.Products.AsNoTracking();

        var search = filter.Search?.Trim();
        var isNumber = int.TryParse(search, out int searchId);

        entity = !string.IsNullOrWhiteSpace(search)
            ? entity.Where(e =>
                isNumber ? e.ProductId == searchId : false ||
                e.DescriptionReduced == search)
            : entity;

        var sort = filter.SortBy;
        if (sort is not Expression<Func<Product, object>> expression) return new ErrorDomain("Products.GetAllAsync", sort.UnwrapErr());

        entity = filter.IsDesc
            ? entity.OrderByDescending(expression)
            : entity.OrderBy(expression);

        var total = await entity.CountAsync(cancellationToken);
        return (await entity
            .Skip(filter.Page)
            .Take(filter.PageSize)
            .Select(e => e.ToDto())
            .ToListAsync(cancellationToken: cancellationToken), total);
    }

    public async Task<Result<ProductDto, ErrorDomain>> GetByIdAsync(int id, CancellationToken cancellationToken = default) {
        using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var model = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ProductId == id, cancellationToken);

        if (model is not Product result) return new ErrorDomain("Product.GetByIdAsync", $"Product of code {id} was not found");

        return result.ToDto();
    }

    public async Task<Result<ProductDto, ErrorDomain>> UpdateAsync(int id, ProductOptional dto, CancellationToken cancellationToken = default) {
        throw new NotImplementedException();
    }
}
