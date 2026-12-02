namespace templateWorker
{
    public class JobDetail
    {
        public JobScheduler JobScheduler { get; set; }
        public string JobGroup { get; set; }

        public string JobName { get; set; }
        public JobType JobType { get; set; }
        public object JobData { get; set; }//job如果有需要的初始化数据，可以配置在数据库表里

    }

    public class JobScheduler
    {
        public string Cron { get; set; }//优先级第一
        public int Interval { get; set; }//单位是秒
    }
}
