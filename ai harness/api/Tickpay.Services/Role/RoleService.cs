using SqlSugar;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Infrastructure.InfrastructureLayer;
using Utility;

namespace Tickpay.Services.User
{
    public class RoleService : IRoleService
    {
        private IRoleRepository _roleRepository;
        private IUserRepositoryInterface _userRepositoryInterface;
        private ISystemLogRepositoryInterface _systemLogRepositoryInterface;
        private IRolePermissionRepository _rolePermissionRepository;

        public RoleService(IRoleRepository roleRepository,
            IRolePermissionRepository rolePermissionRepository,
           ISystemLogRepositoryInterface systemLogRepositoryInterface,
           IUserRepositoryInterface userRepositoryInterface)
        {
            _rolePermissionRepository = rolePermissionRepository;
            _roleRepository = roleRepository;
            _systemLogRepositoryInterface = systemLogRepositoryInterface;
            _userRepositoryInterface = userRepositoryInterface;
        }
    

        public async Task<ApiResult<RoleEntity>> Insert(RoleEntity entity, string ownerId)
        {
            ApiResult<RoleEntity> result = new ApiResult<RoleEntity>();

            string message = string.Empty;
            if (string.IsNullOrEmpty(entity.RoleName))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = Message.M7;
                return result;
            }

            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            entity.RoleIdentity = Guid.NewGuid().ToString();
            entity.RoleOwnerId = realOwnerId;
            foreach (var item in entity.Permissions)
            {
                item.RoleId = entity.RoleIdentity;
            }
            var existingRole = await _roleRepository.Get(user => user.RoleName == entity.RoleName
            && user.IsDeleted == 0).ConfigureAwait(false);
            if (existingRole != null && existingRole?.Count > 0)
            {
                result.Code = ResultCode.Faild;
                result.Message = Message.M8;
                return result;
            }

            using (var tran = _roleRepository.BeginTran())
            {
                _ = _systemLogRepositoryInterface.Insert(new SystemLogEntity()
                {
                    UserIdentity = ownerId,
                    TracingId = Guid.NewGuid().ToString(),
                    ModuleId = (int)Module.Customer,
                    CreateAt = DateTime.UtcNow,
                    Type = (int)LogType.Information,
                    Text = $"新增了角色{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}"
                });

                result.Value = await _roleRepository.Insert(entity).ConfigureAwait(false);

                if (entity.Permissions != null)
                {
                    foreach (var rolePermission in entity.Permissions)
                    {
                        await _rolePermissionRepository.Insert(rolePermission);
                    }
                }
                tran.CommitTran();

            }

            return result;
        }

        public async Task<ApiResult<bool>> DeleteRole(string
         roleIdentity, string ownerId)
        {
            var apiResult = new ApiResult<bool>();

            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            if (string.IsNullOrEmpty(realOwnerId))
            {
                apiResult.Value = false;
                apiResult.Message = Message.M9;
                return apiResult;
            }
            using (var tran = _roleRepository.BeginTran())
            {
                var result = await _roleRepository.DeleteRole(
                roleIdentity, realOwnerId).ConfigureAwait(false);

                var deleteExp = Expressionable.Create<RolePermissionEntity>();
                deleteExp.And(role => role.RoleId == roleIdentity);

                await _rolePermissionRepository.Delete(null, deleteExp);

                _ = _systemLogRepositoryInterface.Insert(new SystemLogEntity()
                {
                    UserIdentity = ownerId,
                    TracingId = Guid.NewGuid().ToString(),
                    ModuleId = (int)Module.Customer,
                    CreateAt = DateTime.UtcNow,
                    Type = (int)LogType.Information,
                    Text = $"删除了角色{roleIdentity}"
                });

                apiResult.Value = result;

                tran.CommitTran();
            }
            return apiResult;
        }

        public async Task<ApiResult<bool>> UpdateRole(RoleEntity entity, string ownerId)
        {
            ApiResult<bool> result = new ApiResult<bool>();

            string message = string.Empty;
            if (string.IsNullOrEmpty(entity.RoleName))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = Message.M7;
                return result;
            }

            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            if (string.IsNullOrEmpty(realOwnerId) || realOwnerId != entity.RoleOwnerId)
            {
                result.Value = false;
                result.Message = Message.M9;
                return result;
            }

            var existingRole = await _roleRepository.Get(user => user.RoleName == entity.RoleName
        && user.IsDeleted == 0).ConfigureAwait(false);
            if (existingRole != null && existingRole?.Count > 0)
            {
                result.Code = ResultCode.Faild;
                result.Message = Message.M8;
                return result;
            }

            using (var tran = _roleRepository.BeginTran())
            {
                _ = _systemLogRepositoryInterface.Insert(new SystemLogEntity()
                {
                    UserIdentity = ownerId,
                    TracingId = Guid.NewGuid().ToString(),
                    ModuleId = (int)Module.Customer,
                    CreateAt = DateTime.UtcNow,
                    Type = (int)LogType.Information,
                    Text = $"修改了角色{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}"
                });

                var exp = Expressionable.Create<RoleEntity>();
                exp.And(user => user.RoleIdentity == entity.RoleIdentity);
                exp.And(user => user.RoleOwnerId == realOwnerId);

                result.Value = await _roleRepository.Update(entity, exp).ConfigureAwait(false);

                var deleteExp = Expressionable.Create<RolePermissionEntity>();
                deleteExp.And(role => role.RoleId == entity.RoleIdentity);
          
                await _rolePermissionRepository.Delete(null,deleteExp);

                if (entity.Permissions != null)
                {
                    foreach (var rolePermission in entity.Permissions)
                    {
                        await _rolePermissionRepository.Insert(rolePermission);
                    }
                }

                tran.CommitTran();

            }

            return result;
        }

        public async Task<ApiResult<PageObject<RoleEntity>>> Get(
        int pageIndex, int pageSize,
          string roleIdentity, string roleName, string ownerId)
        {
            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            if (string.IsNullOrEmpty(realOwnerId))
            {
                return new ApiResult<PageObject<RoleEntity>>()
                {
                    Value = new PageObject<RoleEntity>()
                };
            }

            var result = await _roleRepository.GetRoleList(pageIndex, pageSize,
             roleIdentity, roleName, realOwnerId);
            return new ApiResult<PageObject<RoleEntity>>()
            {
                Value = result
            };
        }
    }
}
