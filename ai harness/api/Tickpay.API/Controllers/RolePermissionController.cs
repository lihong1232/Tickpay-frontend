using Microsoft.AspNetCore.Mvc;
using templateAPI.Filter;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Services.User;

namespace templateAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [LogFilter]
    public class RolePermissionController : ControllerBase
    {
        private IRolePermissionService _rolePermissionService;
        public RolePermissionController(
            IRolePermissionService rolePermissionService)
        {
            _rolePermissionService = rolePermissionService;
        }

        [Route("InsertRolePermission")]
        [HttpPost]
        public async Task<ApiResult<RolePermissionEntity>> InsertRolePermission(RolePermissionEntity entity, string ownerId)
        {
            return await _rolePermissionService.Insert(entity, ownerId);
        }

        [Route("DeleteRolePermission")]
        [HttpPost]
        public async Task<ApiResult<bool>> DeleteRolePermission(string
    roleId, string ownerId)
        {
            return await _rolePermissionService.DeleteRolePermission(roleId, string.Empty, ownerId);
        }

        [Route("GetRole")]
        [HttpGet]
        public async Task<ApiResult<PageObject<RolePermissionEntity>>> GetRole(
         int pageIndex, int pageSize, string ownerId,
               string roleId = "")
        {
            return await _rolePermissionService.GetRolePermissionList(roleId, pageIndex, pageSize);
        }

    }
}