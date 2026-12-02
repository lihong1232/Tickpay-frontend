using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;


namespace Tickpay.Services.User
{
    public interface IRolePermissionService
    {
        Task<ApiResult<RolePermissionEntity>> Insert(RolePermissionEntity entity, string ownerId);

        Task<ApiResult<bool>> DeleteRolePermission(string
          roleId, string permissionId, string ownerId);

        Task<ApiResult<PageObject<RolePermissionEntity>>> GetRolePermissionList(string roleId, int pageSize, int pageIndex);
    }
}
