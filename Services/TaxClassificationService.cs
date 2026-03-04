using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class TaxClassificationError
{
    public static readonly Error TCExists = new Error(
        "TaxClassificationError.SameEntity", "Classificação já cadastrada.");
    
    public static readonly Error NotFound = new Error(
        "TaxClassificationError.NotFound", "Entidade inexistente");
}

public class TaxClassificationService (IDbContextFactory<ApiContext> ContextFactory, ILogger<TaxClassificationService> Logger) : IService<TaxClassificationDTO>
{
    public async Task<Either<TaxClassificationDTO, Error>> CreateAsync(TaxClassificationDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();

            if (await _context.TaxClassification.AnyAsync(e => e.Id == dto.Id))
                return TaxClassificationError.TCExists;
            
            var entity = TaxClassification.DTOToModel(dto);

            await _context.TaxClassification.AddAsync(entity);
            await _context.SaveChangesAsync();

            return dto;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating TaxClassification: {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating TaxClassification: {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(TaxClassificationDTO dto)
    {
        try
        {
            using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.TaxClassification.FindAsync(dto.Id);
            if (entity == null)
                return TaxClassificationError.NotFound;

            _context.TaxClassification.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting TaxClassification {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting TaxClassification {}", dto);
            return Error.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<TaxClassificationDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        { 
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = _context.TaxClassification.Include(e => e.CST).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                entity = entity.Where(c =>
                    c.ShortId.ToString().Contains(filter.Search) ||
                    (c.Description != null && c.Description.Contains(filter.Search)) ||
                    EF.Functions.ILike(
                        (c.CST.TableA!.Code ?? "") + (c.CST.TableB!.Code ?? ""),
                        $"{filter.Search}%"
                    )
                );
            }
            
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(TaxClassification), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(TaxClassification), property.Type);

                entity = (IQueryable<TaxClassification>)method.Invoke(null, [entity, selector])!;
            }

            return await entity
                .Select(c => TaxClassification.ModelToDTO(c))
                .Skip(filter.Page - 1)
                .Take(filter.PageSize)
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing TaxClassification.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all TaxClassification");
            return Error.UnknownError;
        }
    }

    public Task<Either<TaxClassificationDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<Either<IQueryable<TaxClassificationDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.TaxClassification
                .Include(e => e.CST)
                    .ThenInclude(e => e.TableA)
                .Include(e => e.CST)
                    .ThenInclude(e => e.TableB)
                    .AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(c =>
                                    c.ShortId.ToString().Contains(filter.Search) ||
                                    (c.Description != null && c.Description.Trim().ToLower().Contains(search.ToLower())) ||
                                    (c.CST != null && c.CST.TableA != null && c.CST.TableB != null &&
                                        EF.Functions.ILike( c.CST.TableA.Code + c.CST.TableB.Code, search + "%"))
                                );
            }
            return Left(query.Select(c => TaxClassification.ModelToDTO(c)));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable TaxClassifications.");
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all TaxClassifications");
            return Error.UnknownError;
        }
    }

    public Task<Either<IQueryable<TaxClassificationDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Either<TaxClassificationDTO, Error>> UpdateAsync(TaxClassificationDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var entity = await _context.TaxClassification.Where( e => e.Id == dto.Id).FirstAsync();
            // var entity = await _context.TaxClassification.Include(e => e.Cests).Where( e => e.Id == dto.Id).FirstAsync();
            if (entity == null)
                return TaxClassificationError.NotFound;

            entity.SetFromDTO(dto);

            // var toRemove = entity.Cests
            //     .Where(e => !dto.Cests.Any(d => d.Id == e.Id))
            //     .ToList();

            // foreach (var cest in toRemove)
            //     entity.Cests.Remove(cest);

            // foreach (var child in dto.Cests)
            // {
            //     if (!entity.Cests.Any(e => e.Id == child.Id))
            //     {
            //         var TaxClassification = await _context.CEST.FindAsync(child.Id)
            //                 ?? CEST.DTOToModel(child);

            //         entity.Cests.Add(TaxClassification);
            //     }
            // }

            await _context.SaveChangesAsync();

            return TaxClassification.ModelToDTO(entity);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating TAXCLASSIFICATION {}", dto);
            return Error.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating TAXCLASSIFICATION {}", dto);
            return Error.UnknownError;
        }
    }
}