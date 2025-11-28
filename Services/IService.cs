using LanguageExt;
using OpenSale.DTO;
using OpenSale.Interfaces;
using OpenSale.Model;

namespace OpenSale.Services;

public sealed record Error(string Code, string Description){
    public static readonly Error None = new(string.Empty, string.Empty);

    public static readonly Error DataBaseError = new(
        "Error.Service", "Serviço temporariamente indisponível");

    public static readonly Error UnknownError = new(
        "Error.Some", "Erro desconhecido");
}

public interface IService<T> where T : BaseDTO 
{
    Task<IEnumerable<T>> GetAllAsync(QueryFilter filter);
    Task<IQueryable<T>> GetQuerableAsync();
    Task<IQueryable<T>> GetFilteredQuerableAsync(QueryFilter filter);
    Task<T?> GetByIdAsync(int id);
    Task<Either<T, Error>> CreateAsync(T dto);
    Task<T?> UpdateAsync(object id, T dto);
    Task<bool> DeleteAsync(int id);
}   

