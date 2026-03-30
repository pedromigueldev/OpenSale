using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class UserViewModel(IUserService userService) : IUserViewModel
{
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new() { ItemsPerPage = 10 };

    public async Task<Either<UserDTO, Error>> CreateAsync(UserDTO dto, string password)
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

    public async Task<Either<UserDTO, Error>> EditAsync(UserDTO dto)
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

    public async Task<Either<IEnumerable<UserDTO>, Error>> SearchAsync(QueryFilter filter)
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

    public async Task<Either<bool, Error>> DeleteAsync(string id)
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

    public async Task<Either<UserDTO, Error>> LoadAsync(string id)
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

    public async Task<Either<UserDTO, Error>> GetByEmailAsync(string email)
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

    public async Task<Either<UserDTO, Error>> GetByUserNameAsync(string userName)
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

    public async Task<Either<bool, Error>> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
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

    public async Task<Either<bool, Error>> ResetPasswordAsync(string userId, string token, string newPassword)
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

    public async Task<Either<bool, Error>> AddToRoleAsync(string userId, string role)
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

    public async Task<Either<bool, Error>> RemoveFromRoleAsync(string userId, string role)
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

    public async Task<Either<IEnumerable<string>, Error>> GetRolesAsync(string userId)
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

    public async Task<Either<bool, Error>> ConfirmEmailAsync(string userId, string token)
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

    public async Task<Either<string, Error>> GenerateEmailConfirmationTokenAsync(string userId)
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

    public async Task<Either<string, Error>> GeneratePasswordResetTokenAsync(string userId)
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