using Tickpay.Infrastructure.DomainLayer.Entities;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public interface IErrorLogRepositoryInterface : IBaseRepositoryInterface<ErrorLogEntity>
    {
        Task<int> DeleteBefore(DateTime time);
    }
}
