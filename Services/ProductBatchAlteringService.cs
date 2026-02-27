
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;
public class ProductBatchAlteringService (IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductBatchAlteringService> Logger) : IProductBatchAlteringService
{
    public async Task<Either<IQueryable<Product>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Product.Include(p => p.Prices).Include(p => p.Brand).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(c =>
                    c.Description != null && EF.Functions.ILike(c.Description, $"%{search}%")
                );

                if (int.TryParse(search, out var intValue))
                {
                    query = query.Where(c =>
                        c.ShortId == intValue
                    );
                }
            }
            return Left(query);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable Product.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Product");
            return Error.UnknownError;
        }
    }
}