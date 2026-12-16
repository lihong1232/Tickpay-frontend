using Domain.Infrastructure;
using Tickpay.Infrastructure.DomainLayer.Entities;
using TickpayInfrastructure;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public class SystemLogRepository : BaseRepository<SystemLogEntity>, ISystemLogRepositoryInterface
    {
        public SystemLogRepository() { }

        public async Task<int> DeleteBefore(DateTime time)
        {
            return await ConnectionManager.WriteDb.Deleteable<SystemLogEntity>()
                .Where(log => log.CreateAt < time)
                .ExecuteCommandAsync().ConfigureAwait(false);
        }

        

    }
}