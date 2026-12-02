using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;


namespace Tickpay.Services.User
{
    public interface ICustomerService
    {
        Task<ApiResult<PageObject<CustomerEntity>>> Get(
                    int pageIndex, int pageSize, string customerIdentity,
                    string email, string customerName, string ownerId);
        Task<ApiResult<CustomerEntity>> Insert(CustomerEntity entity, string ownerId);

        Task<ApiResult<bool>> DeleteCustomer(string
         customerIdentity, string ownerId);

        Task<ApiResult<bool>> UpdateCustomer(CustomerEntity entity, string ownerId);
    }
}
