using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class UserViewModel(IUserService userService) : IUserViewModel
{
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new() { ItemsPerPage = 10 };

    public async Task<Either<UserDTO, ErrorDomain>> CreateAsync(UserDTO dto, string password)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.CreateAsync(dto, password);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> EditAsync(UserDTO dto)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.UpdateAsync(dto);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<IEnumerable<UserDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GetAllAsync(filter);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async ValueTask<GridItemsProviderResult<UserDTO>> GetDataAsync(GridItemsProviderRequest<UserDTO> request)
    {
        await _semaphore.WaitAsync();
        try
        {
            var filter = new QueryFilter
            {
                Search = SearchString,
                Page = (request.StartIndex / (request.Count ?? Pagination.ItemsPerPage)) + 1,
                PageSize = request.Count ?? Pagination.ItemsPerPage,
            };

            var result = await userService.GetAllAsync(filter);

            return result.Match(
                users => GridItemsProviderResult.From(
                    users.ToList(),
                    users.Count()
                ),
                error => GridItemsProviderResult.From<UserDTO>([], 0)
            );
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(string id)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.DeleteAsync(id);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> LoadAsync(string id)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GetByIdAsync(id);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> GetByEmailAsync(string email)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GetByEmailAsync(email);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> GetByUserNameAsync(string userName)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GetByUserNameAsync(userName);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<bool, ErrorDomain>> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.ChangePasswordAsync(userId, currentPassword, newPassword);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<bool, ErrorDomain>> ResetPasswordAsync(string userId, string token, string newPassword)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.ResetPasswordAsync(userId, token, newPassword);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<bool, ErrorDomain>> AddToRoleAsync(string userId, string role)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.AddToRoleAsync(userId, role);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<bool, ErrorDomain>> RemoveFromRoleAsync(string userId, string role)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.RemoveFromRoleAsync(userId, role);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<IEnumerable<string>, ErrorDomain>> GetRolesAsync(string userId)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GetRolesAsync(userId);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<bool, ErrorDomain>> ConfirmEmailAsync(string userId, string token)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.ConfirmEmailAsync(userId, token);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<string, ErrorDomain>> GenerateEmailConfirmationTokenAsync(string userId)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GenerateEmailConfirmationTokenAsync(userId);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Either<string, ErrorDomain>> GeneratePasswordResetTokenAsync(string userId)
    {
        await _semaphore.WaitAsync();
        try
        {
            return await userService.GeneratePasswordResetTokenAsync(userId);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}