using Domain.Infrastructure;
using SqlSugar;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using TickpayInfrastructure;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public class UserRepository : BaseRepository<UserEntity>, IUserRepositoryInterface
    {
        public UserRepository() { }

        public async Task<string> GetUserOwner(string userIdentity)
        {
            var user = await ConnectionManager.ReadDb.Queryable<UserEntity>()
  .Where(user => user.UserIdentity == userIdentity).ToListAsync();
            if (user == null || user.Count < 1)
            {
                return null;
            }
            return user[0].OwnerId;
        }

        public async Task<bool> UpdatePayvalWithUserId(string payValLink, string
            userIdentity, string ownerId)
        {
            return await ConnectionManager.WriteDb.Updateable<UserEntity>()
  .SetColumns(user => user.PayValLink == payValLink)
  .Where(user => user.UserIdentity == userIdentity && user.OwnerId == ownerId)
  .ExecuteCommandAsync() > 0;
        }

        public async Task<bool> DeleteUser(string
          userIdentity, string ownerId)
        {
            return await ConnectionManager.WriteDb.Updateable<UserEntity>()
  .SetColumns(user => user.IsDeleted == 1)
  .Where(user => user.UserIdentity == userIdentity && user.OwnerId == ownerId)
  .ExecuteCommandAsync() > 0;
        }

        public async Task<PageObject<UserEntity>> GetUserList(int pageIndex, int pageSize,
            string userIdentity, string email, string userName,string ownerId)
        {
            var exp = Expressionable.Create<UserEntity>();

            if (!string.IsNullOrEmpty(userIdentity))
            {
                exp.Or(x => x.UserIdentity == userIdentity);
            }

            if (!string.IsNullOrEmpty(ownerId))
            {
                exp.Or(x => x.OwnerId == ownerId);
            }

            if (!string.IsNullOrEmpty(email))
            {
                exp.Or(x => x.UserEmail.Contains(email));
            }

            if (!string.IsNullOrEmpty(userName))
            {
                exp.Or(x => x.UserName.Contains(userName));
            }


            PageObject<UserEntity> result = new PageObject<UserEntity>();
            RefAsync<int> totalCount = 0;
            var userList = await ConnectionManager.ReadDb.Queryable<UserEntity>().Where(exp.ToExpression())
.OrderByDescending(user => user.CreatedAt).ToPageListAsync(pageIndex, pageSize, totalCount);
            result.TotalCount = totalCount.Value;
            result.Items = userList;
            return result;
        }


    }
}