using OpenSale.Domain.Common;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Interfaces;

public readonly record struct ErrorDomain(string Res, string Message);

public interface IService<TDomain, TDto, TPatch> where TDomain : notnull where TDto : notnull
{
    Task<Result<IEnumerable<TDto>, ErrorDomain>> GetAllAsync(QueryFilter filter);
    Task<Result<IQueryable<TDomain>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
    Task<Result<IQueryable<TDomain>, ErrorDomain>> GetQueryableAsync();
    Task<Result<TDto, ErrorDomain>> GetByIdAsync(int id);
    Task<Result<TDto, ErrorDomain>> CreateAsync(TDto dto);
    Task<Result<TDto, ErrorDomain>> UpdateAsync(TPatch dto);
    Task<Option<ErrorDomain>> DeleteAsync(TDto dto);
}   

