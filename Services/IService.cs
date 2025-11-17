using OpenSale.DTO;

namespace OpenSale.Services;
public interface IService<T> where T : BaseDTO
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T?> CreateAsync(T dto);
    Task<T?> UpdateAsync(int id, T dto);
    Task<bool> DeleteAsync(int id);
}   

