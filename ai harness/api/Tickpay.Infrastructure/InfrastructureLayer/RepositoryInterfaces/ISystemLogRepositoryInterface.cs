using Tickpay.Infrastructure.DomainLayer.Entities;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public interface ISystemLogRepositoryInterface : IBaseRepositoryInterface<SystemLogEntity>
    {
        Task<int> DeleteBefore(DateTime time);
    }
}




