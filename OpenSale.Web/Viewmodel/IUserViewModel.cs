using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public interface IUserViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<UserDTO, ErrorDomain>> CreateAsync(UserDTO dto, string password);
    Task<Either<UserDTO, ErrorDomain>> EditAsync(UserDTO dto);
    Task<Either<IEnumerable<UserDTO>, ErrorDomain>> SearchAsync(QueryFilter filter);
    Task<Either<bool, ErrorDomain>> DeleteAsync(string id);
    Task<Either<UserDTO, ErrorDomain>> LoadAsync(string id);
    Task<Either<UserDTO, ErrorDomain>> GetByEmailAsync(string email);
    Task<Either<UserDTO, ErrorDomain>> GetByUserNameAsync(string userName);
    Task<Either<bool, ErrorDomain>> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    Task<Either<bool, ErrorDomain>> ResetPasswordAsync(string userId, string token, string newPassword);
    Task<Either<bool, ErrorDomain>> AddToRoleAsync(string userId, string role);
    Task<Either<bool, ErrorDomain>> RemoveFromRoleAsync(string userId, string role);
    Task<Either<IEnumerable<string>, ErrorDomain>> GetRolesAsync(string userId);
    Task<Either<bool, ErrorDomain>> ConfirmEmailAsync(string userId, string token);
    Task<Either<string, ErrorDomain>> GenerateEmailConfirmationTokenAsync(string userId);
    Task<Either<string, ErrorDomain>> GeneratePasswordResetTokenAsync(string userId);
    ValueTask<GridItemsProviderResult<UserDTO>> GetDataAsync(GridItemsProviderRequest<UserDTO> request);
}

public interface IRoleViewModel
{
    string SearchString { get; set; }
    PaginationState Pagination { get; set; }
    Task<Either<RoleDTO, ErrorDomain>> CreateAsync(RoleDTO dto);
    Task<Either<RoleDTO, ErrorDomain>> EditAsync(RoleDTO dto);
    Task<Either<IEnumerable<RoleDTO>, ErrorDomain>> SearchAsync(QueryFilter filter);
    Task<Either<bool, ErrorDomain>> DeleteAsync(string id);
    Task<Either<RoleDTO, ErrorDomain>> LoadAsync(string id);
    Task<Either<bool, ErrorDomain>> RoleExistsAsync(string roleName);
}
