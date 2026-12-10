using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;
public static class ProductPriceError
{
    public static readonly ErrorDomain ProductPriceExists = new ErrorDomain(
        "ProductPriceError.SameEntity", "Preco já cadastrado.");
    
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "ProductPriceError.NotFound", "Preco inexistente");
}
public class ProductPriceService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductPriceService> Logger) : IService<ProductPriceDTO>
{
    public async Task<Either<ProductPriceDTO, ErrorDomain>> CreateAsync(ProductPriceDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.ProductPrice.AnyAsync(e => e.ProductId == dto.ProductId || e.StoreId == dto.StoreId ))
                return ProductPriceError.ProductPriceExists;

            var entity = ProductPrice.DTOToModel(dto);

            _context.ProductPrice.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating PRICES: {dto}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating PRICES: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(ProductPriceDTO dto)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IEnumerable<ProductPriceDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.ProductPrice.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                Guid? productId = null;
                Guid? storeId = null;

                var parts = filter.Search.Split('&', StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length > 0 && Guid.TryParse(parts[0], out var p))
                    productId = p;

                if (parts.Length > 1 && Guid.TryParse(parts[1], out var s))
                    storeId = s;

                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (productId != null && c.ProductId == productId && storeId != null && c.StoreId == storeId)
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(ProductPrice), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(ProductPrice), property.Type);

                entity = (IQueryable<ProductPrice>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => ProductPrice.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing PRICES.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all PRICES");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<ProductPriceDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<ProductPriceDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<ProductPriceDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductPriceDTO, ErrorDomain>> UpdateAsync(ProductPriceDTO dto)
    {
        throw new NotImplementedException();
    }
}