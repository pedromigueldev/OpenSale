using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class ProductError
{
    public static readonly Error SameEntity = new Error(
        "ProductError.SameEntity", "Produto já cadastrado.");

    public static readonly Error NotFound = new Error(
        "ProductError.NotFound", "Entidade inexistente");
}
public class ProductService (IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductService> Logger) : IService<ProductDTO>
{
    public async Task<Either<ProductDTO, Error>> CreateAsync(ProductDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Product.AnyAsync(e => e.Id == dto.Id))
                return ProductError.SameEntity;
            
            var entity = Product.DTOToModel(dto);

            var eanStrings = entity.EANs
                .Select(e => e.EANString)
                .Distinct()
                .ToList();

            if (eanStrings.Count > 0)
            {
                var conflicts = await _context.EAN
                    .Where(e =>
                        eanStrings.Contains(e.EANString) &&
                        e.ProductId != entity.Id)
                    .Select(e => new
                    {
                        e.EANString,
                        ProductCode = e.Product.ShortId
                    })
                    .ToListAsync();

                if (conflicts.Any())
                {
                    var message = string.Join(
                        "\n",
                        conflicts.Select(c =>
                            $"EAN {c.EANString} → Produto {c.ProductCode}")
                    );

                    return new Error(
                        "ProductError.EANExists",
                        $"EAN já cadastrado em outro produto: \n{message}"
                    );
                }
            }

            await _context.Product.AddAsync(entity);
            await _context.SaveChangesAsync();
            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating Product: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating Product: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(ProductDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Product.FindAsync(dto.Id);
            if (entity == null)
                return ProductError.NotFound;

            _context.Product.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Product {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Product {}", dto);
            return Error.UnknownError;
        }
    }

    public Task<Either<IEnumerable<ProductDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<ProductDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Product.Where(e => e.ShortId == id)
                .Include(p => p.Brand)
                .Include(p => p.Section)
                .Include(p => p.Group)
                .Include(p => p.Subgroup)
                .Include(p => p.SaleUnit)
                .Include(p => p.PurchaseUnit)
                .Include(p => p.Cest)
                .Include(p => p.CST)
                .Include(p => p.TaxClassification)
                .Include(p => p.NCM)
                .Include(p => p.EANs)
                .Include(p => p.Prices)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.Supplier)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.SupplierSaleUnit)
            .FirstOrDefaultAsync();

            if (entity is null)
                return ProductError.NotFound;

            return Product.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning Product of id {id}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving Product of id {id}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<ProductDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Product.AsNoTracking().AsQueryable();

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
            return Left(query.Select(c => Product.ModelToDTO(c)));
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

    public Task<Either<IQueryable<ProductDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<ProductDTO, Error>> UpdateAsync(ProductDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Product
                .Include(p => p.Suppliers)
                .Include(p => p.EANs)
                .Include(p => p.Prices)
                .FirstOrDefaultAsync(p => p.ShortId == dto.ShortId);

            if (entity == null)
                return ProductError.NotFound;

            var eanStrings = dto.EANs
                .Select(e => e.EANString)
                .Distinct()
                .ToList();

            if (eanStrings.Count > 0)
            {
                var conflicts = await _context.EAN
                    .Where(e =>
                        eanStrings.Contains(e.EANString) &&
                        e.ProductId != entity.Id)
                    .Select(e => new
                    {
                        e.EANString,
                        ProductCode = e.Product.ShortId
                    })
                    .ToListAsync();

                if (conflicts.Any())
                {
                    var message = string.Join(
                        "\n",
                        conflicts.Select(c =>
                            $"EAN {c.EANString} → Produto {c.ProductCode}")
                    );

                    return new Error(
                        "ProductError.EANExists",
                        $"EAN já cadastrado em outro produto: {message}"
                    );
                }
            }

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return Product.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating Product {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Product {}", dto);
            return Error.UnknownError;
        }
    }
}