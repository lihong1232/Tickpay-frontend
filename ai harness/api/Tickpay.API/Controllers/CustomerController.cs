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
    public class CustomerController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private IConfiguration _config = null;
        private ICustomerService _customerService;
        public CustomerController(ILogger<UserController> logger,
            ICustomerService brandService, IConfiguration config)
        {
            _config = config;
            _logger = logger;
            _customerService = brandService;
        }

        [Route("GetCustomer")]
        [HttpGet]
        public async Task<ApiResult<PageObject<CustomerEntity>>> GetCustomer(
             int pageIndex, int pageSize, string ownerId, string customerIdentity = "",
             string email = "", string customerName = "")
        {
            return await _customerService.Get(pageIndex, pageSize, customerIdentity, email, customerName,ownerId);
        }
        [Route("InsertCustomer")]
        [HttpPost]
        public async Task<ApiResult<CustomerEntity>> InsertCustomer(CustomerEntity entity, string ownerId = "")
        {
            return await _customerService.Insert(entity, ownerId);
        }

        [Route("DeleteCustomer")]
        [HttpPost]
        public async Task<ApiResult<bool>> DeleteCustomer(string
    customerIdentity, string ownerId)
        {
            return await _customerService.DeleteCustomer(customerIdentity, ownerId);
        }

        [Route("UpdateCustomer")]
        [HttpPost]
        public async Task<ApiResult<bool>> UpdateCustomer(CustomerEntity entity, string ownerId)
        {
            var s = this.HttpContext.Request.Body;
            return await _customerService.UpdateCustomer(entity, ownerId);
        }
    }
}