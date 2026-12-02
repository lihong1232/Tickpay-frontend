using SqlSugar;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Infrastructure.InfrastructureLayer;
using Utility;

namespace Tickpay.Services.User
{
    public class CustomerService : ICustomerService
    {
        private ICustomerRepository _customerRepository;
        private IUserRepositoryInterface _userRepositoryInterface;
        private ISystemLogRepositoryInterface _systemLogRepositoryInterface;

        public CustomerService(ICustomerRepository customerRepository,
           ISystemLogRepositoryInterface systemLogRepositoryInterface,
           IUserRepositoryInterface userRepositoryInterface)
        {
            _customerRepository = customerRepository;
            _systemLogRepositoryInterface = systemLogRepositoryInterface;
            _userRepositoryInterface = userRepositoryInterface;
        }
        public async Task<ApiResult<PageObject<CustomerEntity>>> Get(
            int pageIndex, int pageSize, string customerIdentity,
            string email, string customerName, string ownerId)
        {
            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            if (string.IsNullOrEmpty(realOwnerId))
            {
                return new ApiResult<PageObject<CustomerEntity>>()
                {
                    Value = new PageObject<CustomerEntity>()
                };
            }

            var result = await _customerRepository.GetCustomerList(pageIndex, pageSize,
             customerIdentity, email, customerName, realOwnerId);
            return new ApiResult<PageObject<CustomerEntity>>()
            {
                Value = result
            };
        }

        public async Task<ApiResult<CustomerEntity>> Insert(CustomerEntity entity, string ownerId)
        {
            ApiResult<CustomerEntity> result = new ApiResult<CustomerEntity>();

            string message = string.Empty;
            if (string.IsNullOrEmpty(entity.CustomerName))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = Message.M5;
                return result;
            }
            if (!DataValidator.ValidateEmail(entity.Email, out message))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = message;
                return result;
            }

            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            entity.CustomerIdentity = Guid.NewGuid().ToString();
            entity.OwnerId = realOwnerId;

            var existingCustomer = await _customerRepository.Get(user => user.CustomerName == entity.CustomerName
            && user.OwnerId == entity.OwnerId).ConfigureAwait(false);
            if (existingCustomer != null && existingCustomer?.Count > 0)
            {
                result.Code = ResultCode.Faild;
                result.Message = Message.M6;
                return result;
            }
            _systemLogRepositoryInterface.Insert(new SystemLogEntity()
            {
                UserIdentity = ownerId,
                TracingId = Guid.NewGuid().ToString(),
                ModuleId = (int)Module.Customer,
                CreateAt = DateTime.UtcNow,
                Type = (int)LogType.Information,
                Text = $"新增了客户{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}"
            });
            result.Value = await _customerRepository.Insert(entity).ConfigureAwait(false);

            return result;
        }

        public async Task<ApiResult<bool>> DeleteCustomer(string
         customerIdentity, string ownerId)
        {
            var apiResult = new ApiResult<bool>();

            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            if(string.IsNullOrEmpty(realOwnerId))
            {
                apiResult.Value = false;
                apiResult.Message = Message.M9;
                return apiResult;
            }
            var result = await _customerRepository.DeleteCustomer(
                customerIdentity, realOwnerId).ConfigureAwait(false);

            _systemLogRepositoryInterface.Insert(new SystemLogEntity()
            {
                UserIdentity = ownerId,
                TracingId = Guid.NewGuid().ToString(),
                ModuleId = (int)Module.Customer,
                CreateAt = DateTime.UtcNow,
                Type = (int)LogType.Information,
                Text = $"删除了客户{customerIdentity}"
            });

            apiResult.Value = result;
            return apiResult;
        }

        public async Task<ApiResult<bool>> UpdateCustomer(CustomerEntity entity, string ownerId)
        {
            ApiResult<bool> result = new ApiResult<bool>();

            string message = string.Empty;
            if (string.IsNullOrEmpty(entity.CustomerName))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = Message.M5;
                return result;
            }
            if (!DataValidator.ValidateEmail(entity.Email, out message))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = message;
                return result;
            }

            var realOwnerId = await _userRepositoryInterface.GetUserOwner(ownerId);
            if (string.IsNullOrEmpty(realOwnerId))
            {
                result.Value = false;
                result.Message = Message.M6;
                return result;
            }

            _systemLogRepositoryInterface.Insert(new SystemLogEntity()
            {
                UserIdentity = ownerId,
                TracingId = Guid.NewGuid().ToString(),
                ModuleId = (int)Module.Customer,
                CreateAt = DateTime.UtcNow,
                Type = (int)LogType.Information,
                Text = $"修改了客户{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}"
            });

            var exp = Expressionable.Create<CustomerEntity>();
            exp.And(user => user.CustomerIdentity == entity.CustomerIdentity);
            exp.And(user => user.OwnerId == realOwnerId);

            result.Value = await _customerRepository.Update(entity, exp).ConfigureAwait(false);

            return result;
        }
    }
}
