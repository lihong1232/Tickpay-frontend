namespace Tickpay.Infrastructure.DomainLayer.Model
{
    public class ApiResult<T>
    {
        public T Value { get; set; }
        public ResultCode Code { get; set; } = ResultCode.Success;
        public string Message { get; set; } = string.Empty;
    }

    public class PageObject<T>
    {
        public int PageIndex { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public List<T> Items { get; set; }
    }

    public enum ResultCode
    {
        Success = 1,
        Faild = 2,
        BadRequest = 3
    }
}
