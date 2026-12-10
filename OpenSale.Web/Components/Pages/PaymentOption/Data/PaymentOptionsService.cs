using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public class PaymentOptionsService(
    IDbContextFactory<ApiContext> ContextFactory,
    ILogger<PaymentOptionsService> Logger
) : IService<PaymentOptionsDTO>
{
    public async Task<Either<PaymentOptionsDTO, ErrorDomain>> CreateAsync(PaymentOptionsDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var exists = await context.PaymentOptions
                .AsNoTracking()
                .AnyAsync(x => x.Description == dto.Description);

            if (exists)
            {
                return new ErrorDomain(
                    "PaymentOptionsService.Create",
                    "Já existe um meio de pagamento com esta descrição.");
            }

            var entity = dto.DTOToModel();

            await context.PaymentOptions.AddAsync(entity);
            await context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating payment option");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating payment option {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(PaymentOptionsDTO dto)
    {
        // TODO: verify if existam vínculos, o sistema deve bloquear a exclusão e oferecer a opção de inativação (Inativo = true) como alternativa.
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var entity = await context.PaymentOptions
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (entity == null)
            {
                return new ErrorDomain(
                    "PaymentOptionsService.Delete",
                    "Meio de pagamento não encontrado.");
            }

            context.PaymentOptions.Remove(entity);

            await context.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting payment option");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting payment option {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<PaymentOptionsDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        var result = await GetFilteredQueryableAsync(filter);

        return result.Match<
            Either<IEnumerable<PaymentOptionsDTO>, ErrorDomain>>(
            query => query.ToList(),
            error => error);
    }

    public async Task<Either<PaymentOptionsDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var entity = await context.PaymentOptions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShortId == id);

            if (entity == null)
            {
                return new ErrorDomain(
                    "PaymentOptionsService.GetById",
                    "Meio de pagamento não encontrado.");
            }

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error getting payment option");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting payment option");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<PaymentOptionsDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var context = await ContextFactory.CreateDbContextAsync();

            var query = context.PaymentOptions
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim().ToUpperInvariant();

                query = query.Where(x =>
                    x.Description.ToUpper().Contains(search) ||
                    x.DescriptionNF.ToUpper().Contains(search) ||
                    x.ShortId.ToString().Contains(search) ||
                    x.Id.ToString().Contains(search));
            }

            return Left(query.Select(x => x.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning payment options query");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving payment options");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<PaymentOptionsDTO>, ErrorDomain>> GetQueryableAsync()
    {
        try
        {
            var context = await ContextFactory.CreateDbContextAsync();

            return Left(
                context.PaymentOptions
                    .AsNoTracking()
                    .Select(x => x.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning payment options");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving payment options");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<PaymentOptionsDTO, ErrorDomain>> UpdateAsync(PaymentOptionsDTO dto)
    {
        try
        {
            await using var context = await ContextFactory.CreateDbContextAsync();

            var entity = await context.PaymentOptions
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (entity == null)
            {
                return new ErrorDomain(
                    "PaymentOptionsService.Update",
                    "Meio de pagamento não encontrado.");
            }

            var duplicated = await context.PaymentOptions
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id != dto.Id &&
                    x.Description == dto.Description);

            if (duplicated)
            {
                return new ErrorDomain(
                    "PaymentOptionsService.Update",
                    "Já existe um meio de pagamento com esta descrição.");
            }

            entity.Description = dto.Description;
            entity.DescriptionNF = dto.DescriptionNF;
            entity.Type = dto.Type;
            entity.EnableChange = dto.EnableChange;
            entity.EnablePayment = dto.EnablePayment;
            entity.EnableReceiving = dto.EnableReceiving;
            entity.EnableGenerateFinancials = dto.EnableGenerateFinancials;
            entity.EnableCheckLimit = dto.EnableCheckLimit;

            await context.SaveChangesAsync();

            return entity.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating payment option");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating payment option {@dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }
}