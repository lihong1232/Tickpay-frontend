using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;


namespace Tickpay.Services.User
{
    public interface IUserService
    {
        Task<ApiResult<PageObject<UserEntity>>> Get(
                    int pageIndex, int pageSize, string userIdentity,
                    string email, string userName,string realOwnerId);
        Task<ApiResult<UserEntity>> Insert(UserEntity entity, string ownerId);

        Task<ApiResult<bool>> UpdatePayvalWithUserId(string payValLink, string
           userIdentity);

        Task<ApiResult<bool>> DeleteUser(string
         userIdentity, string ownerId);

        Task<ApiResult<bool>> UpdateUser(UserEntity entity, string ownerId);
    }
}
