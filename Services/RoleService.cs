using LanguageExt;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenSale.DTO;
using OpenSale.Model;

namespace OpenSale.Services;

public static class RoleError
{
    public static readonly Error NotFound = new Error(
        "RoleError.NotFound", "Role not found");

    public static readonly Error RoleExists = new Error(
        "RoleError.Exists", "Role already exists");

    public static readonly Error HasUsers = new Error(
        "RoleError.HasUsers", "Role cannot be deleted while it has users");
}

public class RoleService(
    RoleManager<IdentityRole> roleManager,
    UserManager<IdentityUser> userManager,
    ILogger<RoleService> logger) : IRoleService
{
    public async Task<Either<IEnumerable<RoleDTO>, Error>> GetAllAsync(QueryFilter filter)
    {
        try
        {
            var roles = roleManager.Roles.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                roles = roles.Where(r =>
                    r.Name != null && r.Name.Contains(filter.Search));
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                roles = filter.SortBy.ToLower() switch
                {
                    "name" => filter.Desc ? roles.OrderByDescending(r => r.Name) : roles.OrderBy(r => r.Name),
                    _ => roles
                };
            }

            var roleList = await roles
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var result = roleList.Select(ToDTO);
            return Left(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all roles");
            return Error.UnknownError;
        }
    }

    public async Task<Either<RoleDTO, Error>> GetByIdAsync(string id)
    {
        try
        {
            var role = await roleManager.FindByIdAsync(id);
            if (role == null)
                return RoleError.NotFound;

            return ToDTO(role);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving role {RoleId}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<RoleDTO, Error>?> GetByNameAsync(string name)
    {
        try
        {
            var role = await roleManager.FindByNameAsync(name);
            if (role == null)
                return null;

            return ToDTO(role);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving role {RoleName}", name);
            return Error.UnknownError;
        }
    }

    public async Task<Either<RoleDTO, Error>> CreateAsync(RoleDTO dto)
    {
        try
        {
            if (await roleManager.RoleExistsAsync(dto.Name))
                return RoleError.RoleExists;

            var role = new IdentityRole
            {
                Name = dto.Name,
                NormalizedName = dto.NormalizedName?.ToUpper()
            };

            var result = await roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Error creating role: {Errors}", errors);
                return new Error("RoleError.CreateFailed", errors);
            }

            dto.Id = Guid.Parse(role.Id);
            return dto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating role {RoleName}", dto.Name);
            return Error.UnknownError;
        }
    }

    public async Task<Either<RoleDTO, Error>> UpdateAsync(RoleDTO dto)
    {
        try
        {
            var role = await roleManager.FindByIdAsync(dto.Id.ToString());
            if (role == null)
                return RoleError.NotFound;

            role.Name = dto.Name;
            role.NormalizedName = dto.NormalizedName?.ToUpper();

            var result = await roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Error updating role: {Errors}", errors);
                return new Error("RoleError.UpdateFailed", errors);
            }

            return ToDTO(role);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating role {RoleId}", dto.Id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> DeleteAsync(string id)
    {
        try
        {
            var role = await roleManager.FindByIdAsync(id);
            if (role == null)
                return RoleError.NotFound;

            // Check if role has users
            var usersInRole = await userManager.GetUsersInRoleAsync(role.Name ?? string.Empty);
            if (usersInRole.Any())
                return RoleError.HasUsers;

            var result = await roleManager.DeleteAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                logger.LogError("Error deleting role: {Errors}", errors);
                return new Error("RoleError.DeleteFailed", errors);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting role {RoleId}", id);
            return Error.UnknownError;
        }
    }

    public async Task<Either<bool, Error>> RoleExistsAsync(string roleName)
    {
        try
        {
            var exists = await roleManager.RoleExistsAsync(roleName);
            return exists;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking if role exists {RoleName}", roleName);
            return Error.UnknownError;
        }
    }

    private RoleDTO ToDTO(IdentityRole role)
    {
        return new RoleDTO
        {
            Id = Guid.Parse(role.Id),
            Name = role.Name ?? string.Empty,
            NormalizedName = role.NormalizedName
        };
    }
}
