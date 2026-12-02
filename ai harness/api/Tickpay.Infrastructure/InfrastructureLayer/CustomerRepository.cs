using Domain.Infrastructure;
using SqlSugar;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using TickpayInfrastructure;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public class CustomerRepository : BaseRepository<CustomerEntity>, ICustomerRepository
    {
        public CustomerRepository() { }

        public async Task<bool> DeleteCustomer(string
          customerIdentity, string ownerId)
        {
            return await ConnectionManager.WriteDb.Updateable<CustomerEntity>()
  .SetColumns(customer => customer.IsDeleted == 1)
  .Where(customer => customer.CustomerIdentity == customerIdentity && customer.OwnerId == ownerId)
  .ExecuteCommandAsync() > 0;
        }

        public async Task<PageObject<CustomerEntity>> GetCustomerList(int pageIndex, int pageSize,
            string customerIdentity, string email, string customerName, string ownerId)
        {
            PageObject<CustomerEntity> result = new PageObject<CustomerEntity>();

            var exp = Expressionable.Create<CustomerEntity>();
            var owner = await ConnectionManager.ReadDb.Queryable<UserEntity>().Where(user => user.UserIdentity == ownerId).ToListAsync();
            if (owner == null || owner.Count < 1)
            {
                return result;
            }
            exp.Or(x => x.OwnerId ==  owner.First().OwnerId);
            if (!string.IsNullOrEmpty(customerIdentity))
            {
                exp.Or(x => x.CustomerIdentity == customerIdentity);
            }

            if (!string.IsNullOrEmpty(email))
            {
                exp.Or(x => x.CustomerName.Contains(email));
            }

            if (!string.IsNullOrEmpty(customerName))
            {
                exp.Or(x => x.CustomerName.Contains(customerName));
            }

       
            RefAsync<int> totalCount = 0;
            var userList = await ConnectionManager.ReadDb.Queryable<CustomerEntity>().Where(exp.ToExpression())
.OrderByDescending(user => user.CreatedAt).ToPageListAsync(pageIndex, pageSize, totalCount);
            result.TotalCount = totalCount.Value;
            result.Items = userList;
            return result;
        }


    }
}