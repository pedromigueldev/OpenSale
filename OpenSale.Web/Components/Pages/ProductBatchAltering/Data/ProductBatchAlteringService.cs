
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class ProductBatchAlteringService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductBatchAlteringService> Logger) : IProductBatchAlteringService
{
    public async ValueTask<Either<List<ProductDTO>, ErrorDomain>> EditAllProductsAsync(ProductBatchFilter filter,
                                                                                ProductBatchAlteringDTO productBatchAlteringDTO)
    {
        try
        {
            var queryableResult = await GetFilteredQueryableAsync(new());

            return await queryableResult.Match<Task<Either<List<ProductDTO>, ErrorDomain>>>(
                async iQueryable =>
                {
                    if (filter.TaxClassificationDTO?.Id is Guid taxId && taxId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.TaxClassificationId == taxId);

                    if (filter.NcmDTO?.Id is Guid ncmId && ncmId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.NCMId == ncmId);

                    if (filter.CESTDTO?.Id is Guid cestId && cestId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.CestId == cestId);

                    if (filter.SectionDTO?.Id is Guid sectionId && sectionId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.SectionId == sectionId);

                    if (filter.GroupDTO?.Id is Guid groupId && groupId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.GroupId == groupId);

                    if (filter.SubgroupDTO?.Id is Guid subgroupId && subgroupId != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.SubgroupId == subgroupId);

                    if (filter.SimilarDTO?.Id is Guid Id && Id != Guid.Empty)
                        iQueryable = iQueryable.Where(x => x.SimilarId == Id);

                    var filteredIds = await iQueryable.Select(p => p.Id).ToListAsync();

                    var _context = await ContextFactory.CreateDbContextAsync();
                    var entities = await _context.Product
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
                        .Include(p => p.NCM)
                        .Include(p => p.EANs)
                        .Include(p => p.Prices)
                            .ThenInclude(p => p.Store)
                        .Include(p => p.Suppliers)
                            .ThenInclude(p => p.Supplier)
                        .Include(p => p.Suppliers)
                            .ThenInclude(p => p.SupplierSaleUnit)
                        .Where(p => filteredIds.Contains(p.Id))
                        .ToListAsync();

                    foreach (var prod in entities)
                        prod.SetFromEditDto(productBatchAlteringDTO);

                    await _context.SaveChangesAsync();

                    return (Either<List<ProductDTO>, ErrorDomain>)entities.Select(Product.ModelToDTO).ToList();
                },
                async error => error
            );
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error editing all Products.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error editing all Products.");
            return ErrorDomain.UnknownError;
        }
    }

    public async ValueTask<Either<List<ProductDTO>, ErrorDomain>> EditProduct(IEnumerable<ProductDTO> selectedProducts,
                                                                        ProductBatchAlteringDTO productBatchAlteringDTO,
                                                                        bool SelectAll)
    {
        try
        {
            var selectedIds = selectedProducts.Select(p => p.Id).Distinct().ToList();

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
                    .ThenInclude(p => p!.TableA)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableB)
                .Include(p => p.NCM)
                .Include(p => p.EANs)
                .Include(p => p.Similar)
                .Include(p => p.Prices)
                    .ThenInclude(p => p.Store)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.Supplier)
                .Include(p => p.Suppliers)
                    .ThenInclude(p => p.SupplierSaleUnit)
                .Where(p => selectedIds.Contains(p.Id))
                .ToListAsync();

            foreach (var prod in entity)
                prod.SetFromEditDto(productBatchAlteringDTO);

            await _context.SaveChangesAsync();
            return entity.Select(Product.ModelToDTO).ToList();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error editing Products.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all Products");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<Product>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Product
                .Include(p => p.Prices)
                .Include(p => p.Brand)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableA)
                .Include(p => p.TaxClassification)
                    .ThenInclude(p => p!.TableB)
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
            return Left(query);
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
}