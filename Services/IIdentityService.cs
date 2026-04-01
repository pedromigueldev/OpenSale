using LanguageExt;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public interface IUserService
{
    Task<Either<IEnumerable<UserDTO>, Error>> GetAllAsync(QueryFilter filter);
    Task<Either<int, Error>> GetTotalCountAsync(string? search = null);
    Task<Either<UserDTO, Error>> GetByIdAsync(string id);
    Task<Either<UserDTO, Error>> GetByEmailAsync(string email);
    Task<Either<UserDTO, Error>> GetByUserNameAsync(string userName);
    Task<Either<UserDTO, Error>> CreateAsync(UserDTO dto, string password);
    Task<Either<UserDTO, Error>> UpdateAsync(UserDTO dto);
    Task<Either<bool, Error>> DeleteAsync(string id);
    Task<Either<bool, Error>> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task<Either<bool, Error>> ResetPasswordAsync(string userId, string token, string newPassword);
    Task<Either<bool, Error>> AddToRoleAsync(string userId, string role);
    Task<Either<bool, Error>> RemoveFromRoleAsync(string userId, string role);
    Task<Either<IEnumerable<string>, Error>> GetRolesAsync(string userId);
    Task<Either<bool, Error>> ConfirmEmailAsync(string userId, string token);
    Task<Either<string, Error>> GenerateEmailConfirmationTokenAsync(string userId);
    Task<Either<string, Error>> GeneratePasswordResetTokenAsync(string userId);
}

public interface IRoleService
{
    Task<Either<IEnumerable<RoleDTO>, Error>> GetAllAsync(QueryFilter filter);
    Task<Either<RoleDTO, Error>> GetByIdAsync(string id);
    Task<Either<RoleDTO, Error>?> GetByNameAsync(string name);
    Task<Either<RoleDTO, Error>> CreateAsync(RoleDTO dto);
    Task<Either<RoleDTO, Error>> UpdateAsync(RoleDTO dto);
    Task<Either<bool, Error>> DeleteAsync(string id);
    Task<Either<bool, Error>> RoleExistsAsync(string roleName);
}