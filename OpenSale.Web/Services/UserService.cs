using LanguageExt;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.Web.Context;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;

namespace OpenSale.Web.Services;

public static class UserError
{
    public static readonly ErrorDomain NotFound = new ErrorDomain(
        "UserError.NotFound", "User not found");

    public static readonly ErrorDomain UserExists = new ErrorDomain(
        "UserError.Exists", "User already exists");

    public static readonly ErrorDomain PasswordMismatch = new ErrorDomain(
        "UserError.PasswordMismatch", "Incorrect password");

    public static readonly ErrorDomain InvalidToken = new ErrorDomain(
        "UserError.InvalidToken", "Invalid token");

    public static readonly ErrorDomain RoleNotFound = new ErrorDomain(
        "UserError.RoleNotFound", "Role not found");
}

public class UserService(
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager,
    SignInManager<User> signInManager,
    ILogger<UserService> logger) : IUserService
{
    public async Task<Either<IQueryable<UserDTO>, ErrorDomain>> GetFilteredQueryableAsync(QueryFilter filter)
    {
        try
        {
            var query = userManager.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();

                query = query.Where(c =>
                    c.Email != null && EF.Functions.ILike(c.Email, $"%{search}%") ||
                    c.PhoneNumber != null && EF.Functions.ILike(c.PhoneNumber, $"%{search}%") ||
                    c.UserName != null && EF.Functions.ILike(c.UserName, $"%{search}%")
                );
            }
            var result = new List<UserDTO>();
            foreach (var user in query)
            {
                var dto = await ToDTOAsync(user);
                if (dto != null)
                    result.Add(dto);
            }

            return Left(result.AsQueryable());
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error returning queryable Product.");
            return ErrorDomain.DataBaseError;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all Product");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<UserDTO>, ErrorDomain>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            var users = userManager.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                users = users.Where(u =>
                    u.Email != null && u.Email.Contains(filter.Search) ||
                    u.UserName != null && u.UserName.Contains(filter.Search) ||
                    u.PhoneNumber != null && u.PhoneNumber.Contains(filter.Search));
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                users = filter.SortBy.ToLower() switch
                {
                    "email" => filter.Desc ? users.OrderByDescending(u => u.Email) : users.OrderBy(u => u.Email),
                    "username" => filter.Desc ? users.OrderByDescending(u => u.UserName) : users.OrderBy(u => u.UserName),
                    "phonenumber" => filter.Desc ? users.OrderByDescending(u => u.PhoneNumber) : users.OrderBy(u => u.PhoneNumber),
                    _ => users
                };
            }

            var userList = await users
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var result = new List<UserDTO>();
            foreach (var user in userList)
            {
                var dto = await ToDTOAsync(user);
                if (dto != null)
                    result.Add(dto);
            }

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all users");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<int, ErrorDomain>> GetTotalCountAsync(string? search = null)
    {
        try
        {
            var users = userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u =>
                    u.Email != null && u.Email.Contains(search) ||
                    u.UserName != null && u.UserName.Contains(search) ||
                    u.PhoneNumber != null && u.PhoneNumber.Contains(search));
            }

            return await users.CountAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user count");
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> GetByIdAsync(string id)
    {
        try
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null)
                return UserError.NotFound;

            var dto = await ToDTOAsync(user);
            return dto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user {UserId}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> GetByEmailAsync(string email)
    {
        try
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return UserError.NotFound;

            var dto = await ToDTOAsync(user);
            return dto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by email {Email}", email);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> GetByUserNameAsync(string userName)
    {
        try
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
                return UserError.NotFound;

            var dto = await ToDTOAsync(user);
            return dto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by username {UserName}", userName);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> CreateAsync(UserDTO dto, string password)
    {
        try
        {
            if (await userManager.FindByEmailAsync(dto.Email) != null)
                return UserError.UserExists;

            if (await userManager.FindByNameAsync(dto.UserName) != null)
                return UserError.UserExists;

            var user = new User
            {
                Email = dto.Email,
                UserName = dto.UserName,
                PhoneNumber = dto.PhoneNumber,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = false,
                LockoutEnabled = false,
                IsActive = dto.IsActive
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Error creating user: {Errors}", errors);
                return new ErrorDomain("UserError.CreateFailed", errors);
            }

            // Add roles if specified
            if (dto.Roles.Any())
            {
                foreach (var role in dto.Roles)
                {
                    if (await roleManager.RoleExistsAsync(role))
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            var createdDto = await ToDTOAsync(user);
            return createdDto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating user {UserName}", dto.UserName);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<UserDTO, ErrorDomain>> UpdateAsync(UserDTO dto)
    {
        try
        {
            User? user = await userManager.FindByIdAsync(dto.Id.ToString());
            if (user == null)
                return UserError.NotFound;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.UserName))
                user.UserName = dto.UserName;

            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;

            user.EmailConfirmed = dto.EmailConfirmed;
            user.PhoneNumberConfirmed = dto.PhoneNumberConfirmed;
            user.TwoFactorEnabled = dto.TwoFactorEnabled;
            user.LockoutEnabled = dto.LockoutEnabled;
            user.LockoutEnd = dto.LockoutEnd;
            user.IsActive = dto.IsActive;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Error updating user: {Errors}", errors);
                return new ErrorDomain("UserError.UpdateFailed", errors);
            }

            // Update roles if specified
            if (dto.Roles.Count != 0)
            {
                var currentRoles = await userManager.GetRolesAsync(user);
                var rolesToRemove = currentRoles.Except(dto.Roles).ToList();
                var rolesToAdd = dto.Roles.Except(currentRoles).ToList();

                foreach (var role in rolesToRemove)
                {
                    await userManager.RemoveFromRoleAsync(user, role);
                }

                foreach (var role in rolesToAdd)
                {
                    if (await roleManager.RoleExistsAsync(role))
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            var updatedDto = await ToDTOAsync(user);
            return updatedDto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating user {UserId}", dto.Id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(string id)
    {
        try
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null)
                return UserError.NotFound;

            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Error deleting user: {Errors}", errors);
                return new ErrorDomain("UserError.DeleteFailed", errors);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting user {UserId}", id);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
                return UserError.PasswordMismatch;

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error changing password for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> ResetPasswordAsync(string userId, string token, string newPassword)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var result = await userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded)
                return UserError.InvalidToken;

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error resetting password for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> AddToRoleAsync(string userId, string role)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            if (!await roleManager.RoleExistsAsync(role))
                return UserError.RoleNotFound;

            var result = await userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new ErrorDomain("UserError.AddToRoleFailed", errors);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding user {UserId} to role {Role}", userId, role);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> RemoveFromRoleAsync(string userId, string role)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var result = await userManager.RemoveFromRoleAsync(user, role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new ErrorDomain("UserError.RemoveFromRoleFailed", errors);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error removing user {UserId} from role {Role}", userId, role);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<IEnumerable<string>, ErrorDomain>> GetRolesAsync(string userId)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var roles = await userManager.GetRolesAsync(user);
            return roles.ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting roles for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> ConfirmEmailAsync(string userId, string token)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var result = await userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return UserError.InvalidToken;

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error confirming email for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<string, ErrorDomain>> GenerateEmailConfirmationTokenAsync(string userId)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            return token;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error generating email confirmation token for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<string, ErrorDomain>> GeneratePasswordResetTokenAsync(string userId)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            return token;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error generating password reset token for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    private async Task<UserDTO> ToDTOAsync(User user)
    {
        var roles = await userManager.GetRolesAsync(user);

        return new UserDTO
        {
            Id = Guid.Parse(user.Id),
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            TwoFactorEnabled = user.TwoFactorEnabled,
            LockoutEnabled = user.LockoutEnabled,
            LockoutEnd = user.LockoutEnd,
            IsActive = user.IsActive,
            Roles = roles.ToList(),
            AccessFailedCount = user.AccessFailedCount
        };
    }

    public async Task<Either<IEnumerable<PasskeyDTO>, ErrorDomain>> GetPasskeysAsync(string userId)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var passkeys = await userManager.GetPasskeysAsync(user);
            return passkeys.Select(p => new PasskeyDTO
            {
                Name = p.Name ?? "Unnamed passkey",
                CredentialId = p.CredentialId,
                CreatedAt = p.CreatedAt
            }).ToList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving passkeys for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<PasskeyDTO, ErrorDomain>> AddPasskeyAsync(string userId, string credentialJson)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var attestationResult = await signInManager.PerformPasskeyAttestationAsync(credentialJson);
            if (!attestationResult.Succeeded)
            {
                return new ErrorDomain("PasskeyError.AttestationFailed", attestationResult.Failure?.Message ?? "Attestation failed");
            }

            var addPasskeyResult = await userManager.AddOrUpdatePasskeyAsync(user, attestationResult.Passkey);
            if (!addPasskeyResult.Succeeded)
            {
                var errors = string.Join(", ", addPasskeyResult.Errors.Select(e => e.Description));
                return new ErrorDomain("PasskeyError.AddFailed", errors);
            }

            return new PasskeyDTO
            {
                Name = attestationResult.Passkey.Name ?? "Unnamed passkey",
                CredentialId = attestationResult.Passkey.CredentialId,
                CreatedAt = attestationResult.Passkey.CreatedAt
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding passkey for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }

    public async Task<Either<bool, ErrorDomain>> RemovePasskeyAsync(string userId, byte[] credentialId)
    {
        try
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                return UserError.NotFound;

            var result = await userManager.RemovePasskeyAsync(user, credentialId);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new ErrorDomain("PasskeyError.RemoveFailed", errors);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error removing passkey for user {UserId}", userId);
            return ErrorDomain.UnknownError;
        }
    }
}
