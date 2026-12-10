using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public static class AccountChartRegisterError
{
    public static readonly ErrorDomain DuplicateCode = new ErrorDomain(
        "AccountChartRegisterError.DuplicateCode", "Já existe um registro com este código.");

    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "AccountChartRegisterError.NotFound", "Registro do plano de contas inexistente.");
    
    public static readonly ErrorDomain InvalidParent = new ErrorDomain(
        "AccountChartRegisterError.InvalidParent", "Registro pai inválido ou inexistente.");
    
    public static readonly ErrorDomain HasChildren = new ErrorDomain(
        "AccountChartRegisterError.HasChildren", "Não é possível excluir um registro que possui filhos.");
}

public class AccountChartRegisterService(IDbContextFactory<ApiContext> ContextFactory, ILogger<AccountChartRegisterService> Logger) : IService<AccountChartRegisterDTO>
{
    public async Task<Either<IEnumerable<AccountChartRegisterDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.AccountChartRegister.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                Guid searchGuid = Guid.Empty;
                bool isGuid = Guid.TryParse(filter.Search, out searchGuid);

                query = query.Where(a =>
                    a.Code.Contains(filter.Search) ||
                    (a.Description != null && a.Description.Contains(filter.Search)) ||
                    a.AccountChartRegisterLevel.ToString().Contains(filter.Search) ||
                    (isGuid && a.Id == searchGuid)
                );
            }
            else
            {
                query = query.Where(e => e.AccountChartRegisterLevel == AccountChartRegisterLevel.Group);
            }

            var registers = query
                .Include(a => a.Parent)
                .Include(a => a.AccountChartRegisters)
                    .ThenInclude(a => a.AccountChartRegisters)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                var param = Expression.Parameter(typeof(AccountChartRegister), "x");
                var property = Expression.PropertyOrField(param, filter.SortBy);
                var selector = Expression.Lambda(property, param);

                string methodName = filter.Desc ? "OrderByDescending" : "OrderBy";

                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(AccountChartRegister), property.Type);

                registers = (IQueryable<AccountChartRegister>)method.Invoke(null, [registers, selector])!;
            }

            return await registers
                .Select(a => a.ModelToDTO())
                .ToListAsync();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error listing account chart registers.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all account chart registers");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<AccountChartRegisterDTO>, ErrorDomain>> GetQueryableAsync()
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var res = _context.AccountChartRegister
                .Include(a => a.Parent)
                .Include(a => a.AccountChartRegisters)
                .AsNoTracking()
                .Select(a => a.ModelToDTO())
                .AsQueryable();
            return Left(res);
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable account chart registers.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all account chart registers");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IQueryable<AccountChartRegisterDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var _context = await ContextFactory.CreateDbContextAsync();
            var query = _context.AccountChartRegister
                .Include(a => a.Parent)
                .Include(a => a.AccountChartRegisters)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(a =>
                    a.Code.Contains(filter.Search) ||
                    (a.Description != null && a.Description.Contains(filter.Search)) ||
                    a.AccountChartRegisterLevel.ToString().Contains(filter.Search)
                );
            }
            return Left(query.Select(a => a.ModelToDTO()));
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error returning queryable account chart registers.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving all account chart registers");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<AccountChartRegisterDTO, ErrorDomain>> GetByIdAsync(int id)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var register = await _context.AccountChartRegister
                .Include(a => a.Parent)
                .Include(a => a.AccountChartRegisters)
                .Where(a => a.ShortId == id)
                .FirstOrDefaultAsync();

            if (register is null)
                return AccountChartRegisterError.NotFound;

            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Error retrieving account chart register of id {id} due to DB.", id);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error retrieving account chart register of id {id}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<AccountChartRegisterDTO, ErrorDomain>> CreateAsync(AccountChartRegisterDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            if (string.IsNullOrWhiteSpace(dto.Description))
                return new ErrorDomain("ValidationError", "Descrição é obrigatória");

            if (!string.IsNullOrWhiteSpace(dto.Code) && await _context.AccountChartRegister.AnyAsync(a => a.Code == dto.Code))
                return AccountChartRegisterError.DuplicateCode;

            if (dto.AccountChartRegisters.Count > 0 && dto.AcceptDirectLaunch)
                return new ErrorDomain("AccountChartRegisterError.InvalidProperty", "Não é possível habilitar `AceitaLancamento` em um registro que já possua filhos ativos.");
            
            if (dto.Level != AccountChartRegisterLevel.Group && (!dto.ParentId.HasValue || dto.ParentId == Guid.Empty))
                return new ErrorDomain("AccountChartRegisterError.ValidationError", "Parent é obrigatório para este nível");

            if (dto.Level == AccountChartRegisterLevel.Group && dto.ParentId.HasValue && dto.ParentId != Guid.Empty)
                return new ErrorDomain("AccountChartRegisterError.ValidationError", "Grupo não pode ter parente");

            if ((dto.AcceptDirectLaunch || dto.Level == AccountChartRegisterLevel.Account) && dto.Nature == null)
                return new ErrorDomain("AccountChartRegisterError.ValidationError", "Natureza é obrigatória quando Aceita Lançamento está habilitado");

            if (dto.ParentId is not null && dto.ParentId != Guid.Empty)
            {
                var parent = await _context.AccountChartRegister.FindAsync(dto.ParentId.Value);
                if (parent == null) return AccountChartRegisterError.InvalidParent;
            }
            else dto.ParentId = null;

            var register = dto.DTOToModel();
            
            if (string.IsNullOrWhiteSpace(register.Code))
                register.Code = await GenerateCodeAsync(_context, register);

            await _context.AccountChartRegister.AddAsync(register);
            await _context.SaveChangesAsync();

            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error creating account chart register");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error creating account chart register: {dto}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<AccountChartRegisterDTO, ErrorDomain>> UpdateAsync(AccountChartRegisterDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var register = await _context.AccountChartRegister
                .Include(a => a.Parent)
                .Include(a => a.AccountChartRegisters)
                .Where(a => a.Id == dto.Id)
                .FirstOrDefaultAsync();

            if (register == null)
                return AccountChartRegisterError.NotFound;

            // Validate code uniqueness (excluding current register)
            if (!string.IsNullOrWhiteSpace(dto.Code) && 
                await _context.AccountChartRegister.AnyAsync(a => 
                    a.Id != dto.Id && a.Code == dto.Code))
            {
                return AccountChartRegisterError.DuplicateCode;
            }

            // Validate parent if provided
            if (dto.ParentId.HasValue)
            {
                // Cannot set parent to itself
                if (dto.ParentId.Value == dto.Id)
                {
                    return AccountChartRegisterError.InvalidParent;
                }
                
                var parent = await _context.AccountChartRegister.FindAsync(dto.ParentId.Value);
                if (parent == null)
                {
                    return AccountChartRegisterError.InvalidParent;
                }
            }

            register.SetFromDTO(dto);
            register.ParentId = dto.ParentId;
            
            await _context.SaveChangesAsync();
            
            // Reload to get updated relations
            await _context.Entry(register)
                .Reference(a => a.Parent)
                .LoadAsync();
            await _context.Entry(register)
                .Collection(a => a.AccountChartRegisters)
                .LoadAsync();
            
            return register.ModelToDTO();
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error updating account chart register {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error updating account chart register {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(AccountChartRegisterDTO dto)
    {
        try
        {
            await using var _context = await ContextFactory.CreateDbContextAsync();
            var register = await _context.AccountChartRegister
                .Include(a => a.AccountChartRegisters)
                .FirstOrDefaultAsync(a => a.Id == dto.Id);
                
            if (register == null)
                return AccountChartRegisterError.NotFound;

            // Check if there are child registers
            if (register.AccountChartRegisters.Any())
            {
                return AccountChartRegisterError.HasChildren;
            }

            _context.AccountChartRegister.Remove(register);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex)
        {
            Logger.LogError(ex, "Database error deleting account chart register {}", dto);
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting account chart register {}", dto);
            return ErrorDomain.UnknownError;
        }
    }

    private static async Task<string> GenerateCodeAsync(ApiContext context, AccountChartRegister register)
    {
        if (register.ParentId.HasValue)
        {
            var parent = await context.AccountChartRegister.FindAsync(register.ParentId.Value);
            if (parent != null)
            {
                var siblings = await context.AccountChartRegister
                    .Where(a => a.ParentId == register.ParentId)
                    .OrderByDescending(a => a.Code)
                    .FirstOrDefaultAsync();
                
                if (siblings != null && int.TryParse(siblings.Code.Split('.').Last(), out int lastNumber))
                {
                    return $"{parent.Code}.{lastNumber + 1:D2}";
                }
                return $"{parent.Code}.01";
            }
        }
        
        // For root level (groups)
        var roots = await context.AccountChartRegister
            .Where(a => a.AccountChartRegisterLevel == AccountChartRegisterLevel.Group)
            .OrderByDescending(a => a.Code)
            .FirstOrDefaultAsync();
        
        if (roots != null && int.TryParse(roots.Code, out int rootNumber))
        {
            return $"{rootNumber + 1:D2}";
        }
        return "01";
    }
}