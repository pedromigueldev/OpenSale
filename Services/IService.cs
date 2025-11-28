using LanguageExt;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IService<T> where T : BaseDTO 
{
    Task<IEnumerable<T>> GetAllAsync(QueryFilter filter);
    Task<IQueryable<T>> GetQuerableAsync();
    Task<IQueryable<T>> GetFilteredQuerableAsync(QueryFilter filter);
    Task<T?> GetByIdAsync(int id);
    Task<Either<T, string>> CreateAsync(T dto);
    Task<T?> UpdateAsync(object id, T dto);
    Task<bool> DeleteAsync(int id);
}   

