using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public interface IUserViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<UserDTO, Error>> CreateAsync(UserDTO dto, string password);
    Task<Either<UserDTO, Error>> EditAsync(UserDTO dto);
    Task<Either<IEnumerable<UserDTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(string id);
    Task<Either<UserDTO, Error>> LoadAsync(string id);
    Task<Either<UserDTO, Error>> GetByEmailAsync(string email);
    Task<Either<UserDTO, Error>> GetByUserNameAsync(string userName);
    Task<Either<bool, Error>> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task<Either<bool, Error>> ResetPasswordAsync(string userId, string token, string newPassword);
    Task<Either<bool, Error>> AddToRoleAsync(string userId, string role);
    Task<Either<bool, Error>> RemoveFromRoleAsync(string userId, string role);
    Task<Either<IEnumerable<string>, Error>> GetRolesAsync(string userId);
    Task<Either<bool, Error>> ConfirmEmailAsync(string userId, string token);
    Task<Either<string, Error>> GenerateEmailConfirmationTokenAsync(string userId);
    Task<Either<string, Error>> GeneratePasswordResetTokenAsync(string userId);
    ValueTask<GridItemsProviderResult<UserDTO>> GetDataAsync(GridItemsProviderRequest<UserDTO> request);
}

public interface IRoleViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<RoleDTO, Error>> CreateAsync(RoleDTO dto);
    Task<Either<RoleDTO, Error>> EditAsync(RoleDTO dto);
    Task<Either<IEnumerable<RoleDTO>, Error>> SearchAsync(QueryFilter filter);
    Task<Either<bool, Error>> DeleteAsync(string id);
    Task<Either<RoleDTO, Error>> LoadAsync(string id);
    Task<Either<bool, Error>> RoleExistsAsync(string roleName);
}
