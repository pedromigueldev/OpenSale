using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public static class ProductUnitError
{
    public static readonly ErrorDomain SameEntity = new ErrorDomain(
        "ProductUnitError.SameEntity", "Unidade já cadastrada.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "ProductUnitError.NotFound", "Entidade inexistente");
}

public class ProductUnitService(IDbContextFactory<ApiContext> ContextFactory, ILogger<ProductUnitService> Logger) : IService<ProductUnitDTO>
{
    public async Task<Either<ProductUnitDTO, ErrorDomain>> CreateAsync(ProductUnitDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.ProductUnit.AnyAsync(e => e.Description == dto.Description))
                return ProductUnitError.SameEntity;
            
            var entity = ProductUnit.DTOToModel(dto);

            await _context.ProductUnit.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating ProductUnit: {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating ProductUnit: {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(ProductUnitDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.ProductUnit.FindAsync(dto.Id);
            if (entity == null)
                return false;

            _context.ProductUnit.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting ProductUnit {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting ProductUnit {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<ProductUnitDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.ProductUnit.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(ProductUnit), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(ProductUnit), property.Type);

                entity = (IQueryable<ProductUnit>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => ProductUnit.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing ProductUnit.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all ProductUnit");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<ProductUnitDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<ProductUnitDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.ProductUnit.AsNoTracking().AsQueryable();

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
            return Left(query.Select(c => ProductUnit.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable ProductUnit.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all ProductUnit");
            return ErrorDomain.UnknownError;
        }
    }

    public Task<Either<IQueryable<ProductUnitDTO>, ErrorDomain>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<ProductUnitDTO, ErrorDomain>> UpdateAsync(ProductUnitDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.ProductUnit.FindAsync(dto.Id);
            
            if (entity == null)
                return ProductUnitError.NotFound;

            entity.SetFromDTO(dto);
            await _context.SaveChangesAsync();
            return ProductUnit.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating ProductUnit {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating ProductUnit {}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}