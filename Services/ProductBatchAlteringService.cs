
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public class ProductBatchAlteringService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductBatchAlteringService> Logger) : IProductBatchAlteringService
{
    public async ValueTask<Either<List<ProductDTO>, Error>> EditProduct(IEnumerable<ProductDTO> selectedProducts, ProductBatchAlteringDTO productBatchAlteringDTO)
    {
        try
        {
            var selectedIds = selectedProducts.Select(p => p.Id).ToList();

            var _context = await ContextFactory.CreateDbContextAsync();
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
                .Include(p => p.NCM)
                .Include(p => p.EANs)
                .Include(p => p.Prices)
                    .ThenInclude(p => p.Store)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.Supplier)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.SupplierSaleUnit)
                .Where(p => selectedIds.Contains(p.Id))   // ✅ This translates to SQL IN
                .ToListAsync();

            foreach (var prod in entity)
            {
                prod.SetFromEditDto(productBatchAlteringDTO);
            }

            await _context.SaveChangesAsync();
            return entity.Select(Product.ModelToDTO).ToList();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error editing Products.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Products");
            return Error.UnknownError;
        }
    }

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