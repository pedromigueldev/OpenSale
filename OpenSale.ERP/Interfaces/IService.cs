using OpenSale.Domain.Common;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Interfaces;

public readonly record struct ErrorDomain(string Res, string Message);

public interface IService<TDomain, TDto, TPatch> where TDomain : notnull where TDto : notnull 
{
    Task<Result<IEnumerable<TDto>, ErrorDomain>> GetAllAsync(QueryFilter<TDomain> filter, CancellationToken cancellationToken = default);
    Task<Result<IQueryable<TDomain>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter<TDomain> filter, CancellationToken cancellationToken = default);
    Task<Result<IQueryable<TDomain>, ErrorDomain>> GetQueryableAsync(CancellationToken cancellationToken = default);
    Task<Result<TDto, ErrorDomain>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<TDto, ErrorDomain>> CreateAsync(TDto dto, CancellationToken cancellationToken = default);
    Task<Result<TDto, ErrorDomain>> UpdateAsync(TPatch dto, CancellationToken cancellationToken = default);
    Task<Option<ErrorDomain>> DeleteAsync(TDto dto, CancellationToken cancellationToken = default);
}   

