using Quartz;
using Tickpay.Infrastructure.InfrastructureLayer;
using Utility;

namespace templateWorker.Jobs.LogGroup
{
    // 清理超过保留月数的 system_log 和 error_log
    public class LogCleanupJob : IJob
    {
        private const int DefaultMonths = 2;

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                DateTime deadline = DateTime.Now.AddMonths(-GetRetentionMonths());

                int systemLogCount = await new SystemLogRepository().DeleteBefore(deadline);
                int errorLogCount = await new ErrorLogRepository().DeleteBefore(deadline);

                Console.WriteLine($"{DateTime.Now}: 清理日志完成，截止 {deadline}，system_log 删除 {systemLogCount} 条，error_log 删除 {errorLogCount} 条");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateTime.Now}: 清理日志失败 {ex}");
            }
        }

        private int GetRetentionMonths()
        {
            int months;
            if (int.TryParse(Appsettings.GetVal("LogRetention", "Months"), out months) && months > 0)
            {
                return months;
            }
            return DefaultMonths;
        }
    }
}
