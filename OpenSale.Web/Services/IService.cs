using LanguageExt;
using OpenSale.Web.DTO;
using OpenSale.Web.Interfaces;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public sealed record ErrorDomain(string Code, string Description){
    public static readonly ErrorDomain None = new(string.Empty, string.Empty);

    public static readonly ErrorDomain NotFound = new(
        "Error.NotFound", "Recurso não foi econtrado");
    public static readonly ErrorDomain DataBaseError = new(
        "Error.Service", "Serviço temporariamente indisponível");
    public static readonly ErrorDomain UnknownError = new(
        "Error.Some", "Erro desconhecido");
    public static readonly ErrorDomain Exists = new(
        "Error.Exists", "Recurso já existe");
}

public interface IService<T> where T : BaseDTO 
{
    Task<Either<IEnumerable<T>, ErrorDomain>> GetAllAsync(QueryFilter filter);
    Task<Either<IQueryable<T>, ErrorDomain>> GetQueryableAsync();
    Task<Either<IQueryable<T>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter);
    Task<Either<T, ErrorDomain>> GetByIdAsync(int id);
    Task<Either<T, ErrorDomain>> CreateAsync(T dto);
    Task<Either<T, ErrorDomain>> UpdateAsync(T dto);
    Task<Either<bool, ErrorDomain>> DeleteAsync(T dto);
}   

