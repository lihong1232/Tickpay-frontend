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
    public class RoleController : ControllerBase
    {
        private IRoleService _roleService;
        public RoleController(
            IRoleService roleService)
        {
            _roleService = roleService;
        }

        [Route("GetRole")]
        [HttpGet]
        public async Task<ApiResult<PageObject<RoleEntity>>> GetRole(
           int pageIndex, int pageSize, string ownerId,
                 string roleIdentity = "", string roleName = "")
        {
            return await _roleService.Get(pageIndex, pageSize, roleIdentity, roleName, ownerId);
        }

        [Route("InsertRole")]
        [HttpPost]
        public async Task<ApiResult<RoleEntity>> InsertRole(RoleEntity entity, string ownerId = "")
        {
            return await _roleService.Insert(entity, ownerId);
        }

        [Route("DeleteRole")]
        [HttpPost]
        public async Task<ApiResult<bool>> DeleteRole(string
    roleIdentity, string ownerId)
        {
            return await _roleService.DeleteRole(roleIdentity, ownerId);
        }

        [Route("UpdateRole")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdateRole(RoleEntity entity, string ownerId)
        {
            var s = this.HttpContext.Request.Body;
            return await _roleService.UpdateRole(entity, ownerId);
        }
    }
}