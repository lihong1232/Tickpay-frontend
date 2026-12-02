using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public interface IUserRepositoryInterface:IBaseRepositoryInterface<UserEntity>
    {
        Task<bool> UpdatePayvalWithUserId(string payValLink, string
             userIdentity,string ownerId);

        Task<bool> DeleteUser(string
         userIdentity, string ownerId);
        Task<PageObject<UserEntity>> GetUserList(int pageIndex, int pageSize,
                    string userIdentity, string email, string userName,string ownerId);

        Task<string> GetUserOwner(string userIdentity);
    }
}
