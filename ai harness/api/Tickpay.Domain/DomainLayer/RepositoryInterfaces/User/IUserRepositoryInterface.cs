using Tickpay.Domain.Entities.User;


namespace Tickpay.Domain.RepositoryInterfaces.User
{
    public interface IUserRepositoryInterface:IBaseRepositoryInterface<UserEntity>
    {
        Task<bool> UpdatePayvalWithUserId(string payValLink, string
             userIdentity);
    }
}
