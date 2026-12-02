using SqlSugar;
using Tickpay.Infrastructure.DomainLayer.Entities;
using Tickpay.Infrastructure.DomainLayer.Model;
using Tickpay.Infrastructure.InfrastructureLayer;
using Utility;

namespace Tickpay.Services.User
{
    public class UserService : IUserService
    {
        private IUserRepositoryInterface _userRepository;
        private ISystemLogRepositoryInterface _systemLogRepositoryInterface;

        public UserService(IUserRepositoryInterface userRepository,
           ISystemLogRepositoryInterface systemLogRepositoryInterface)
        {
            _userRepository = userRepository;
            _systemLogRepositoryInterface = systemLogRepositoryInterface;

        }
        public async Task<ApiResult<PageObject<UserEntity>>> Get(
            int pageIndex, int pageSize, string userIdentity,
            string email, string userName, string ownerId)
        {
            var realOwnerId = await _userRepository.GetUserOwner(ownerId);
            if (string.IsNullOrEmpty(realOwnerId))
            {
                return new ApiResult<PageObject<UserEntity>>()
                {
                    Value = new PageObject<UserEntity>()
                };
            }

            var result = await _userRepository.GetUserList(pageIndex, pageSize,
             userIdentity, email, userName, realOwnerId);
            return new ApiResult<PageObject<UserEntity>>()
            {
                Value = result
            };
        }

        public async Task<ApiResult<UserEntity>> Insert(UserEntity entity, string ownerId)
        {
            ApiResult<UserEntity> result = new ApiResult<UserEntity>();

            string message = string.Empty;
            if (string.IsNullOrEmpty(entity.UserName))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = Message.M2;
                return result;
            }
            if (!DataValidator.ValidateEmail(entity.UserEmail, out message))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = message;
                return result;
            }
            if (!DataValidator.ValidatePassWord(entity.UerPwd, out message))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = message;
                return result;
            }

            entity.UserIdentity = Guid.NewGuid().ToString();
            entity.OwnerId = string.IsNullOrEmpty(ownerId) ? entity.UserIdentity : ownerId;
            entity.UerPwd = Md5Helper.GetMd5(entity.UerPwd.Trim());

            using var tran = _userRepository.BeginTran();
            var existingUser = await _userRepository.Get(user => user.UserName == entity.UserName
        && user.UerPwd == entity.UerPwd).ConfigureAwait(false);

            if (existingUser == null || existingUser?.Count == 0)
            {
                _systemLogRepositoryInterface.Insert(new SystemLogEntity()
                {
                    UserIdentity = string.IsNullOrEmpty(ownerId) ? entity.UserIdentity : ownerId,
                    TracingId = Guid.NewGuid().ToString(),
                    ModuleId = (int)Module.User,
                    CreateAt = DateTime.UtcNow,
                    Type = (int)LogType.Information,
                    Text = $"新增了用户{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}"
                });

                result.Value = await _userRepository.Insert(entity).ConfigureAwait(false);

            }
            else
            {
                result.Code = ResultCode.Faild;
                result.Message = Message.M1;
                return result;
            }


            tran.CommitTran();

            return result;
        }

        public async Task<ApiResult<bool>> UpdatePayvalWithUserId(string payValLink, string
           userIdentity)
        {
            var realOwnerId = await _userRepository.GetUserOwner(userIdentity);

            var result = await _userRepository.UpdatePayvalWithUserId(
                payValLink, userIdentity, realOwnerId).ConfigureAwait(false);
            var apiResult = new ApiResult<bool>();

            apiResult.Value = result;
            return apiResult;
        }

        public async Task<ApiResult<bool>> DeleteUser(string
         userIdentity, string ownerId)
        {
            var realOwnerId = await _userRepository.GetUserOwner(ownerId);

            var result = await _userRepository.DeleteUser(
                userIdentity, realOwnerId).ConfigureAwait(false);
            var apiResult = new ApiResult<bool>();

            _systemLogRepositoryInterface.Insert(new SystemLogEntity()
            {
                UserIdentity = ownerId,
                TracingId = Guid.NewGuid().ToString(),
                ModuleId = (int)Module.User,
                CreateAt = DateTime.UtcNow,
                Type = (int)LogType.Information,
                Text = $"删除了用户{userIdentity},{ownerId}"
            });

            apiResult.Value = result;
            return apiResult;
        }

        public async Task<ApiResult<bool>> UpdateUser(UserEntity entity, string ownerId)
        {
            ApiResult<bool> result = new ApiResult<bool>();

            string message = string.Empty;
            if (string.IsNullOrEmpty(entity.UserName))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = Message.M2;
                return result;
            }
            if (!DataValidator.ValidateEmail(entity.UserEmail, out message))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = message;
                return result;
            }
            if (!DataValidator.ValidatePassWord(entity.UerPwd, out message))
            {
                result.Code = ResultCode.BadRequest;
                result.Message = message;
                return result;
            }
            entity.UerPwd = Md5Helper.GetMd5(entity.UerPwd.Trim());

            _systemLogRepositoryInterface.Insert(new SystemLogEntity()
            {
                UserIdentity = string.IsNullOrEmpty(ownerId) ? entity.UserIdentity : ownerId,
                TracingId = Guid.NewGuid().ToString(),
                ModuleId = (int)Module.User,
                CreateAt = DateTime.UtcNow,
                Type = (int)LogType.Information,
                Text = $"修改了用户{Newtonsoft.Json.JsonConvert.SerializeObject(entity)}"
            });

            var exp = Expressionable.Create<UserEntity>();
            exp.And(user => user.UserIdentity == entity.UserIdentity);
            exp.And(user => user.OwnerId == ownerId);

            var execute = await _userRepository.Update(entity, exp);
            result.Value = execute;
            return result;
        }
    }
}
