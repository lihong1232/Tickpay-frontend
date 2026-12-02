using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using templateAPI.Filter;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Services.User;

namespace templateAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [LogFilter]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private IConfiguration _config = null;
        private IUserService _userService;
        public UserController(ILogger<UserController> logger,
            IUserService brandService, IConfiguration config)
        {
            _config = config;
            _logger = logger;
            _userService = brandService;
        }

        [Route("GetUser")]
        [HttpGet]
        public async Task<ApiResult<PageObject<UserEntity>>> GetUser(
            int pageIndex, int pageSize, string ownerId, string userIdentity = "",
            string email = "", string userName = "")
        {
            return await _userService.Get(pageIndex, pageSize, userIdentity, email, userName, ownerId);
        }
        [Route("InsertUser")]
        [HttpPost]
        public async Task<ApiResult<UserEntity>> InsertUser(UserEntity entity, string ownerId = "")
        {
            return await _userService.Insert(entity, ownerId);
        }

        [Route("UpdatePayvalWithUserId")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdatePayvalWithUserId(string payValLink, string
           userIdentity)
        {
            return await _userService.UpdatePayvalWithUserId(payValLink, userIdentity);
        }

        [Route("DeleteUser")]
        [HttpPost]
        public async Task<ApiResult<bool>> DeleteUser(string
         userIdentity, string ownerId)
        {
            return await _userService.DeleteUser(userIdentity, ownerId);
        }

        [Route("UpdateUser")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdateUser(UserEntity entity, string ownerId)
        {
            var s = this.HttpContext.Request.Body;
            return await _userService.UpdateUser(entity, ownerId);
        }

        /// <summary>
        /// 检测Token信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public bool CheckUser()
        {

            var httpContext = HttpContext;

            // 从请求头中获取 Authorization 标头的值
            var authorizationHeader = httpContext.Request.Headers["Authorization"].FirstOrDefault();

            if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
            {
                // 提取令牌字符串（去除 "Bearer " 前缀）
                var token = authorizationHeader.Substring(7);

                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);

                // 获取 ClaimTypes.Name 的值
                var username = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "name")?.Value;

                // 在这里使用 username 进行其他操作

                return true;
            }

            return false;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<object> Login()
        {
            var secretKey = _config.GetSection($"SecretKey").Value;
            // 生成 JWT 令牌
            var tokenHandler = new JwtSecurityTokenHandler();

            var key = Encoding.ASCII.GetBytes(secretKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new List<Claim>
                {
                    new Claim(ClaimTypes.Name, "userName"),
                    new Claim(JwtRegisteredClaimNames.Jti,"userId"),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToString()),
                    new Claim(ClaimTypes.Expiration, DateTime.UtcNow.AddHours(10).ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(10),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = "ningissuer",
                Audience = "wr",

            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);


            // 返回 JWT 令牌
            return (new { token = "Bearer " + tokenString });
        }
    }
}