using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public interface IRoleRepository : IBaseRepositoryInterface<RoleEntity>
    {
        Task<PageObject<RoleEntity>> GetRoleList(int pageIndex, int pageSize,
              string roleIdentity, string roleName, string ownerId);

        Task<bool> DeleteRole(string roleIdentity, string ownerId);
    }
}
