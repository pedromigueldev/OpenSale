using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class ProductSupplierService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductSupplierService> Logger) : IService<ProductSupplierDTO>
{
    public Task<Either<ProductSupplierDTO, ErrorDomain>> CreateAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, ErrorDomain>> DeleteAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<ProductSupplierDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductSupplierDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<ProductSupplierDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.ProductSupplier.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    EF.Functions.ILike(c.Supplier.Name, $"%{filter.Search}%")
                );
            }
            return Left(query.Select(c => ProductSupplier.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable PRODUCTSUPPLIER.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all PRODUCTSUPPLIER");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<ProductSupplierDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductSupplierDTO, ErrorDomain>> UpdateAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }
}