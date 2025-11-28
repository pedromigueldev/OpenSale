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
    Task<Either<IEnumerable<T>, Error>> GetAllAsync(QueryFilter filter);
    Task<Either<IQueryable<T>, Error>> GetQuerableAsync();
    Task<Either<IQueryable<T>, Error>> GetFilteredQuerableAsync(QueryFilter filter);
    Task<Either<T, Error>> GetByIdAsync(int id);
    Task<Either<T, Error>> CreateAsync(T dto);
    Task<Either<T, Error>> UpdateAsync(object id, T dto);
    Task<Either<bool, Error>> DeleteAsync(int id);
}   

