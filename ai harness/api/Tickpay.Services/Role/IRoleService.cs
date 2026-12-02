using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;


namespace Tickpay.Services.User
{
    public interface IRoleService
    {
        Task<ApiResult<PageObject<RoleEntity>>> Get(
               int pageIndex, int pageSize,
                 string roleIdentity, string roleName, string ownerId);

        Task<ApiResult<RoleEntity>> Insert(RoleEntity entity, string ownerId);

        Task<ApiResult<bool>> DeleteRole(string
          customerIdentity, string ownerId);

        Task<ApiResult<bool>> UpdateRole(RoleEntity entity, string ownerId);
        
    }
}
