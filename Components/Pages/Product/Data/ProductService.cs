using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenSale.Components.Pages.Store.Data;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Extensions;
using OpenSale.Model;

namespace OpenSale.Services;

public static class ProductError
{
    public static readonly ErrorDomain SameEntity = new ErrorDomain(
        "ProductError.SameEntity", "Produto já cadastrado.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "ProductError.NotFound", "Entidade inexistente");
}
public class ProductService (IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductService> Logger) : IService<ProductDTO>
{
    public async Task<Either<ProductDTO, ErrorDomain>> CreateAsync(ProductDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Product.AnyAsync(e => e.Id == dto.Id))
                return ProductError.SameEntity;

            if (await _context.Product.AnyAsync(e => e.Description == dto.Description))
                return ProductError.SameEntity;

            if (await _context.Product.AnyAsync(e => e.DescriptionReduced == dto.DescriptionReduced))
                return ProductError.SameEntity;
            
            var entity = Product.DTOToModel(dto);
            var entity_prices = await _context.Store
                .AsNoTracking()
                .Select(e => new ProductPrice ()
                {
                    Product = entity,
                    StoreId = e.Id
                })
                .ToListAsync();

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

                if (conflicts.Count != 0)
                {
                    var message = string.Join(
                        "\n",
                        conflicts.Select(c =>
                            $"EAN {c.EANString} → Produto {c.ProductCode}")
                    );

                    return new ErrorDomain(
                        "ProductError.EANExists",
                        $"EAN já cadastrado em outro produto: \n{message}"
                    );
                }
            }

            entity.Prices = entity_prices;
            await _context.Product.AddAsync(entity);
            await _context.SaveChangesAsync();
            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating Product: {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating Product: {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(ProductDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Product.FindAsync(dto.Id);
            if (entity == null)
                return ProductError.NotFound;
            if (entity.SimilarId != Guid.Empty)
            {
                var similar = await _context.Similar.Include(e => e.Products).FirstOrDefaultAsync(e => e.Id == entity.SimilarId);
                if (similar is not null && similar.Products.Count - 1 <= 1)
                    _context.Similar.Remove(similar);
            }

            _context.Product.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting Product {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting Product {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<ProductDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Product
                .Include(p => p.Brand)
                .Include(p => p.Section)
                .Include(p => p.Group)
                .Include(p => p.Subgroup)
                .Include(p => p.SaleUnit)
                .Include(p => p.PurchaseUnit)
                .Include(p => p.Cest)
                .Include(p => p.CST)
                .Include(p => p.TaxClassification)
                    .ThenInclude(t => t!.TableA)
                .Include(p => p.TaxClassification)
                    .ThenInclude(t => t!.TableB)
                .Include(p => p.Tributacao)
                .Include(p => p.NCM)
                .Include(p => p.EANs)
                .Include(p => p.Similar)
                .Include(p => p.Prices)
                    .ThenInclude(p => p.Store)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.Supplier)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.SupplierSaleUnit)
                .AsNoTracking()
                .AsQueryable();

            if (!filter.HasFKs.IsNullOrEmpty())
            {
                entity = entity.HasFks(filter.HasFKs, e => e switch
                    {
                        Filter<StoreDTO>(var Id) => ("StoreId", Id),
                        Filter<SimilarDTO>(var Id) => ("SimilarId", Id),
                        _ => throw new InvalidCastException()
                    });
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var hasValidGuid = Guid.TryParse(filter.Search, out Guid storeId);

                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search)) ||
                    (hasValidGuid && c.Prices.Any(s => s.StoreId == storeId)) ||
                    c.EANs.Any(e => e.EANString.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Product), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Product), property.Type);

                entity = (IQueryable<Product>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Product.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing PRODUCT.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all PRODUCT");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<ProductDTO, ErrorDomain>> GetByIdAsync(int id)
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
                    .ThenInclude(p => p!.TableA)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableB)
                .Include(p => p.Tributacao)
                .Include(p => p.NCM)
                .Include(p => p.EANs)
                .Include(p => p.Similar)
                .Include(p => p.Prices)
                    .ThenInclude(p => p.Store)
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving Product of id {id}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<ProductDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Product
                .Include(p => p.Prices)
                .Include(p => p.Brand)
                .Include(p => p.Cest)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableA)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableB)
                .Include(p => p.Tributacao)
                .AsNoTracking().AsQueryable();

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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Product");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<ProductDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<ProductDTO, ErrorDomain>> UpdateAsync(ProductDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Product
                .Include(p => p.Brand)
                .Include(p => p.Section)
                .Include(p => p.Group)
                .Include(p => p.Subgroup)
                .Include(p => p.SaleUnit)
                .Include(p => p.PurchaseUnit)
                .Include(p => p.Cest)
                .Include(p => p.CST)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableA)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableB)
                .Include(p => p.Tributacao)
                .Include(p => p.NCM)
                .Include(p => p.EANs)
                .Include(p => p.Prices)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.Supplier)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.SupplierSaleUnit)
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

                if (conflicts.Count != 0)
                {
                    var message = string.Join(
                        "\n",
                        conflicts.Select(c =>
                            $"EAN {c.EANString} → Produto {c.ProductCode}")
                    );

                    return new ErrorDomain(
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
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating Product {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}