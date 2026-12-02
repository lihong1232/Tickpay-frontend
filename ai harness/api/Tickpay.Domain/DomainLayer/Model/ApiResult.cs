namespace Tickpay.Domain.DomainLayer.Model
{
    public class ApiResult<T>
    {
        public T Value { get; set; }
        public ResultCode Code { get; set; } = ResultCode.Success;
        public string Message { get; set; } = string.Empty;
    }

    public enum ResultCode
    {
        Success = 1,
        Faild = 2,
        BadRequest = 3
    }
}
