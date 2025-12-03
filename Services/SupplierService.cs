using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class SupplierError
{
    public static readonly Error DocumentExists = new Error(
        "SupplierError.SameUser", "Documento já cadastrado.");
    
    public static readonly Error NotFound = new Error(
        "SupplierError.NotFound", "Fornecedor não existe no sistema");
}

public class SupplierService(IDbContextFactory<ApiContext> ContextFactory, ILogger<SupplierService> Logger) : IService<SupplierDTO>
{
    public async Task<Either<IEnumerable<SupplierDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.Supplier.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Document != null && c.Document.Contains(filter.Search)) ||
                    (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                    (c.Name != null && c.Name.Contains(filter.Search))
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(Supplier), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(Supplier), property.Type);

                entity = (IQueryable<Supplier>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => Supplier.ToDTO(c))
                .Skip(filter.Page)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing suppliers.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all suppliers");
            return Error.UnknownError;
        }
    }
    public async Task<Either<IQueryable<SupplierDTO>, Error>> GetQuerableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.Supplier.AsNoTracking().Select(C => Supplier.ToDTO(C)).AsQueryable();
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable suppliers.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all suppliers");
            return Error.UnknownError;
        }
    }

    public async Task<Either<IQueryable<SupplierDTO>, Error>> GetFilteredQuerableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.Supplier.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Document != null && c.Document.Contains(filter.Search)) ||
                    (c.ShortName != null && c.ShortName.Contains(filter.Search)) ||
                    (c.Name != null && c.Name.Contains(filter.Search))
                );
            }
            return Left(query.Select(c => Supplier.ToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable suppliers.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all suppliers");
            return Error.UnknownError;
        }
    }

    public async Task<Either<SupplierDTO, Error>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Supplier.Where(e => e.ShortId == id).FirstOrDefaultAsync();

            if (entity is null)
                return SupplierError.NotFound;

            return Supplier.ToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving supplier of id {id} due to DB.", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving supplier of id {id}", id);
            return Error.UnknownError;
        }
    }
    public async Task<Either<SupplierDTO, Error>> CreateAsync(SupplierDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.Supplier.AnyAsync(e => e.Document == dto.Document))
                return SupplierError.DocumentExists;

            var entity = Supplier.ToModel(dto);

            _context.Supplier.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating supplier: {dto}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating supplier: {dto}", dto);
            return Error.UnknownError;
        }
    }
    public async Task<Either<SupplierDTO, Error>> UpdateAsync(object id, SupplierDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Supplier.FindAsync(id);
            if (entity == null)
                return SupplierError.NotFound;

            entity.FromDTO(dto);
            await _context.SaveChangesAsync();
            return Supplier.ToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating supplier with ID {}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating supplier with ID {}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.Supplier.Where(e => e.ShortId == id).FirstOrDefaultAsync();
            if (entity == null)
                return SupplierError.NotFound;

            _context.Supplier.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting supplier with ID {}", id);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting supplier with ID {}", id);
            return Error.UnknownError;
        }
    }
}   