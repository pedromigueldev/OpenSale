using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.DTO;
using OpenSale.Model;
using OpenSale.Services;

namespace OpenSale.ViewModel;

public class RoleViewModel(IRoleService roleService) : IRoleViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new() { ItemsPerPage = 10 };

    public async Task<Either<RoleDTO, Error>> CreateAsync(RoleDTO dto)
    {
        return await roleService.CreateAsync(dto);
    }

    public async Task<Either<RoleDTO, Error>> EditAsync(RoleDTO dto)
    {
        return await roleService.UpdateAsync(dto);
    }

    public async Task<Either<IEnumerable<RoleDTO>, Error>> SearchAsync(QueryFilter filter)
    {
        return await roleService.GetAllAsync(filter);
    }

    public async Task<Either<bool, Error>> DeleteAsync(string id)
    {
        return await roleService.DeleteAsync(id);
    }

    public async Task<Either<RoleDTO, Error>> LoadAsync(string id)
    {
        return await roleService.GetByIdAsync(id);
    }

    public async Task<Either<bool, Error>> RoleExistsAsync(string roleName)
    {
        return await roleService.RoleExistsAsync(roleName);
    }
}