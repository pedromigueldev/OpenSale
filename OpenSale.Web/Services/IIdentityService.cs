using LanguageExt;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public interface IUserService
{
    Task<Either<IEnumerable<UserDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter);
    Task<Either<int, ErrorDomain>> GetTotalCountAsync(string? search = null);
    Task<Either<UserDTO, ErrorDomain>> GetByIdAsync(string id);
    Task<Either<UserDTO, ErrorDomain>> GetByEmailAsync(string email);
    Task<Either<UserDTO, ErrorDomain>> GetByUserNameAsync(string userName);
    Task<Either<UserDTO, ErrorDomain>> CreateAsync(UserDTO dto, string password);
    Task<Either<UserDTO, ErrorDomain>> UpdateAsync(UserDTO dto);
    Task<Either<bool, ErrorDomain>> DeleteAsync(string id);
    Task<Either<bool, ErrorDomain>> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task<Either<bool, ErrorDomain>> ResetPasswordAsync(string userId, string token, string newPassword);
    Task<Either<bool, ErrorDomain>> AddToRoleAsync(string userId, string role);
    Task<Either<bool, ErrorDomain>> RemoveFromRoleAsync(string userId, string role);
    Task<Either<IEnumerable<string>, ErrorDomain>> GetRolesAsync(string userId);
    Task<Either<bool, ErrorDomain>> ConfirmEmailAsync(string userId, string token);
    Task<Either<string, ErrorDomain>> GenerateEmailConfirmationTokenAsync(string userId);
    Task<Either<string, ErrorDomain>> GeneratePasswordResetTokenAsync(string userId);
}

public interface IRoleService
{
    Task<Either<IEnumerable<RoleDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter);
    Task<Either<RoleDTO, ErrorDomain>> GetByIdAsync(string id);
    Task<Either<RoleDTO, ErrorDomain>?> GetByNameAsync(string name);
    Task<Either<RoleDTO, ErrorDomain>> CreateAsync(RoleDTO dto);
    Task<Either<RoleDTO, ErrorDomain>> UpdateAsync(RoleDTO dto);
    Task<Either<bool, ErrorDomain>> DeleteAsync(string id);
    Task<Either<bool, ErrorDomain>> RoleExistsAsync(string roleName);
}