using SqlSugar;
using System.Linq.Expressions;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Infrastructure.InfrastructureLayer;

namespace Tickpay.Services.User
{

    public class RolePermissionService : IRolePermissionService
    {

        private IRolePermissionRepository _rolePermissionRepository;

        public RolePermissionService(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
        }

        public async Task<ApiResult<RolePermissionEntity>> Insert(RolePermissionEntity entity, string ownerId)
        {
            ApiResult<RolePermissionEntity> result = new ApiResult<RolePermissionEntity>();

            result.Value = await _rolePermissionRepository.Insert(entity).ConfigureAwait(false);
           
            return result;
        }

        public async Task<ApiResult<bool>> DeleteRolePermission(string
         roleId, string permissionId, string ownerId)
        {
            var apiResult = new ApiResult<bool>();

            var exp = Expressionable.Create<RolePermissionEntity>();
            exp.And(user => user.RoleId == roleId);
            if (!string.IsNullOrEmpty(permissionId))
                exp.And(user => user.PermissionId == permissionId);

            var result = await _rolePermissionRepository.Delete(new RolePermissionEntity()
            {
                RoleId = roleId,
                PermissionId = permissionId
            }, exp).ConfigureAwait(false);

            apiResult.Value = result;
            return apiResult;
        }

        public async Task<ApiResult<PageObject<RolePermissionEntity>>> GetRolePermissionList(string roleId, int pageSize, int pageIndex)
        {
            var exp = Expressionable.Create<RolePermissionEntity>();

            if (!string.IsNullOrEmpty(roleId))
            {
                exp.Or(x => x.RoleId == roleId);
            }

            Expression<Func<RolePermissionEntity, object>> orderEx = u => u.RoleId == roleId;

            var result = await _rolePermissionRepository.GetPageList(pageIndex, pageSize,
             exp.ToExpression(), orderEx);

            return new ApiResult<PageObject<RolePermissionEntity>>()
            {
                Value = result
            };

        }

    }
}
