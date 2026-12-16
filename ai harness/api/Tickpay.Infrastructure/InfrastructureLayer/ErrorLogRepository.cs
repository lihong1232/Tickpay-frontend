using Domain.Infrastructure;
using Tickpay.Infrastructure.DomainLayer.Entities;
using TickpayInfrastructure;

namespace Tickpay.Infrastructure.InfrastructureLayer
{
    public class ErrorLogRepository : BaseRepository<ErrorLogEntity>, IErrorLogRepositoryInterface
    {
        public ErrorLogRepository() { }

        public async Task<int> DeleteBefore(DateTime time)
        {
            return await ConnectionManager.WriteDb.Deleteable<ErrorLogEntity>()
                .Where(log => log.CreateAt < time)
                .ExecuteCommandAsync().ConfigureAwait(false);
        }
    }
}
