using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public interface ICustomerRepository : IBaseRepositoryInterface<CustomerEntity>
    {
        Task<PageObject<CustomerEntity>> GetCustomerList(int pageIndex, int pageSize,
             string customerIdentity, string email, string customerName, string ownerId);
        Task<bool> DeleteCustomer(string
          customerIdentity, string ownerId);
    }
}
