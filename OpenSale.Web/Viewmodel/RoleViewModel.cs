using Microsoft.FluentUI.AspNetCore.Components;
using OpenSale.Web.DTO;
using OpenSale.Web.Model;
using OpenSale.Web.Services;

namespace OpenSale.Web.ViewModel;

public class RoleViewModel(IRoleService roleService) : IRoleViewModel
{
    public string SearchString { get; set; } = string.Empty;
    public PaginationState Pagination { get; set; } = new() { ItemsPerPage = 10 };

    public async Task<Either<RoleDTO, ErrorDomain>> CreateAsync(RoleDTO dto)
    {
        return await roleService.CreateAsync(dto);
    }

    public async Task<Either<RoleDTO, ErrorDomain>> EditAsync(RoleDTO dto)
    {
        return await roleService.UpdateAsync(dto);
    }

    public async Task<Either<IEnumerable<RoleDTO>, ErrorDomain>> SearchAsync(QueryFilter filter)
    {
        return await roleService.GetAllAsync(filter);
    }

    public async Task<Either<bool, ErrorDomain>> DeleteAsync(string id)
    {
        return await roleService.DeleteAsync(id);
    }

    public async Task<Either<RoleDTO, ErrorDomain>> LoadAsync(string id)
    {
        return await roleService.GetByIdAsync(id);
    }

    public async Task<Either<bool, ErrorDomain>> RoleExistsAsync(string roleName)
    {
        return await roleService.RoleExistsAsync(roleName);
    }
}