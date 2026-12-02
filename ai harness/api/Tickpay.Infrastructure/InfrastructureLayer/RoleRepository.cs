using Domain.Infrastructure;
using SqlSugar;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using TickpayInfrastructure;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public class RoleRepository : BaseRepository<RoleEntity>, IRoleRepository
    {
        public RoleRepository() { }

        public async Task<PageObject<RoleEntity>> GetRoleList(int pageIndex, int pageSize,
            string roleIdentity, string roleName, string ownerId)
        {
            PageObject<RoleEntity> result = new PageObject<RoleEntity>();

            var realOwner = await ConnectionManager.ReadDb.Queryable<UserEntity>().Where(user => user.UserIdentity == ownerId).ToListAsync();
            if (realOwner == null || realOwner.Count < 1)
            {
                return result;
            }

            var exp = Expressionable.Create<RoleEntity>();

            exp.Or((r) => r.RoleOwnerId == realOwner.First().OwnerId);
            if (!string.IsNullOrEmpty(roleIdentity))
            {
                exp.Or((r) => r.RoleIdentity == roleIdentity);
            }
            if (!string.IsNullOrEmpty(roleName))
            {
                exp.Or((r) => r.RoleName == roleName);
            }
            if (!string.IsNullOrEmpty(ownerId))
            {
                exp.Or((r) => r.RoleOwnerId == ownerId);
            }

            RefAsync<int> totalCount = 0;
            var roleList = await ConnectionManager.ReadDb.Queryable<RoleEntity>()
    .Includes(x => x.Permissions).Where(exp.ToExpression())
                 
.OrderByDescending((r) => r.CreatedAt).ToPageListAsync(pageIndex, pageSize, totalCount);
            result.TotalCount = totalCount.Value;
            result.Items = roleList;
            return result;
        }

        public async Task<bool> DeleteRole(string
     roleIdentity, string ownerId)
        {
            return await ConnectionManager.WriteDb.Updateable<RoleEntity>()
  .SetColumns(user => user.IsDeleted == 1)
  .Where(user => user.RoleIdentity == roleIdentity && user.RoleOwnerId == ownerId)
  .ExecuteCommandAsync() > 0;
        }
    }
}