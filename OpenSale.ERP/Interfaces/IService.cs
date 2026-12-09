using OpenSale.Domain.Common;
using SmartCtor.Monadics;

namespace OpenSale.ERP.Interfaces;

public readonly record struct ErrorDomain(string Res, string Message);

public interface IService<TDomain, TDto, TPatch, TId> where TDomain : notnull where TDto : notnull 
{
    Task<Result<(IEnumerable<TDto>, int), ErrorDomain>> GetAllAsync(QueryFilter<TDomain> filter, CancellationToken cancellationToken = default);
    Task<Result<TDto, ErrorDomain>> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task<Result<TDto, ErrorDomain>> CreateAsync(TDto dto, CancellationToken cancellationToken = default);
    Task<Result<TDto, ErrorDomain>> UpdateAsync(TPatch dto, CancellationToken cancellationToken = default);
    Task<Option<ErrorDomain>> DeleteAsync(TId id, CancellationToken cancellationToken = default);
}   

