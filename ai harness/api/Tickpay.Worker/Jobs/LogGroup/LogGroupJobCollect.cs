namespace templateWorker.Jobs.LogGroup
{
    public class LogGroupJobCollect
    {
        private const string LogGroup = "Log";
        public static void AddJobs(List<JobDetail> jobs)
        {
            jobs.Add(new JobDetail()
            {
                JobType = JobType.LogCleanupJob,
                JobGroup = LogGroup,
                JobName = "LogCleanupJob",
                JobScheduler = new JobScheduler()
                {
                    Cron = "0 0 2 * * ?" // 每天凌晨 2 点
                }
            });
        }
    }
}
