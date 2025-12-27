
using Microsoft.EntityFrameworkCore;
using OpenSale.Context;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;

namespace OpenSale.Services;

public class MarketingService(
                              IDbContextFactory<ApiContext> ContextFactory,
                              IService<SectionDTO> sectionService,
                              IService<GroupDTO> groupService,
                              IService<SubgroupDTO> subgroupService) : IService<MarketingDTO>
{
    private async Task<Either<MarketingDTO, Error>> Create<T>(IService<T> service,
                                                                     MarketingDTO dto) where T : BaseDTO, IMarketing, new()
    {
        using var _context = await ContextFactory.CreateDbContextAsync();
        T entity = new() { Description = dto.Description };
        
        if (entity is GroupDTO group)
        {
            var sectionExists = await _context.Section.AnyAsync(s => s.Id == dto.ParentId);
            if (!sectionExists)
                return new Error("Error.InvalidParent", "Seção pai não encontrada para o grupo.");

            group.SectionId = dto.ParentId;
        }
        else if (entity is SubgroupDTO subgroup)
            subgroup.GroupId = dto.ParentId;
        
        var result = await service.CreateAsync(entity);

        return result.Match<Either<MarketingDTO, Error>>(
            success => new MarketingDTO
            {
                Id = success.Id,
                ShortId = success.ShortId,
                Description = success.Description,
                Type = dto.Type,
            },
            error => error
        );
    }

    private async Task<Either<MarketingDTO, Error>> Update<T>(IService<T> service,
                                                              MarketingDTO dto) where T : BaseDTO, IMarketing, new()
    {
        using var _context = await ContextFactory.CreateDbContextAsync();
        T entity = new()
        {
            Id = dto.Id,
            Description = dto.Description,
        };
        
        var result = await service.UpdateAsync(entity);

        return result.Match<Either<MarketingDTO, Error>>(
            success => new MarketingDTO
            {
                Id = success.Id,
                ShortId = success.ShortId,
                Description = success.Description,
                Type = dto.Type,
            },
            error => error
        );
    }

    private async Task<Either<bool, Error>> Delete<T>(IService<T> service,
                                                      MarketingDTO dto) where T : BaseDTO, IMarketing, new()
    {
        using var _context = await ContextFactory.CreateDbContextAsync();
        T entity = new()
        {
            Description = dto.Description,
            Id = dto.Id
        };

        var result = await service.DeleteAsync(entity);

        return result.Match<Either<bool, Error>>(
            success => true,
            error => error
        );
    }

    public async Task<Either<MarketingDTO, Error>> CreateAsync(MarketingDTO dto)
    {
        return dto.Type switch {
            EntityType.MarketingSection => await Create(sectionService, dto),
            EntityType.MarketingGroup => await Create(groupService, dto),
            EntityType.MarketingSubgroup => await Create(subgroupService, dto),
            _ => dto
        };
    }

    public async Task<Either<bool, Error>> DeleteAsync(MarketingDTO dto)
    {
        return dto.Type switch {
            EntityType.MarketingSection => await Delete(sectionService, dto),
            EntityType.MarketingGroup => await Delete(groupService, dto),
            EntityType.MarketingSubgroup => await Delete(subgroupService, dto),
            _ => new Error("Error.InvalidType", "Tipo de entidade inválido para exclusão.")
        };
    }

    public async Task<Either<MarketingDTO, Error>> UpdateAsync(MarketingDTO dto)
    {
        return dto.Type switch {
            EntityType.MarketingSection => await Update(sectionService, dto),
            EntityType.MarketingGroup => await Update(groupService, dto),
            EntityType.MarketingSubgroup => await Update(subgroupService, dto),
            _ => dto
        };
    }

    public Task<Either<IEnumerable<MarketingDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<MarketingDTO, Error>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Either<MarketingDTO, Error>> GetByPKAsync(MarketingDTO dto)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<MarketingDTO>, Error>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        throw new NotImplementedException();
    }

    public Task<Either<IQueryable<MarketingDTO>, Error>> GetQueryableAsync()
    {
        throw new NotImplementedException();
    }
}