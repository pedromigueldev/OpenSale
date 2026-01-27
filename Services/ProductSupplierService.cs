using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class ProductSupplierService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductSupplierService> Logger) : IService<ProductSupplierDTO>
{
    public Task<Either<ProductSupplierDTO, Error>> CreateAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<bool, Error>> DeleteAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IEnumerable<ProductSupplierDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductSupplierDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<ProductSupplierDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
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
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all PRODUCTSUPPLIER");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<ProductSupplierDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Either<ProductSupplierDTO, Error>> UpdateAsync(ProductSupplierDTO dto)
    {
        throw new NotImplementedException();
    }
}