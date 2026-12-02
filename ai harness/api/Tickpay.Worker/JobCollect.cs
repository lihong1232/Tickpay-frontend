using Quartz;
using Quartz.Impl;
using System.Globalization;
using templateWorker.Jobs.FirstGroup;

namespace templateWorker
{
    public class JobCollect
    {
        private static object _lock = new object();
        public async Task<bool> Start()
        {
            try
            {
                StdSchedulerFactory factory = new StdSchedulerFactory();
                //创建任务调度器
                IScheduler scheduler = await factory.GetScheduler();
               
                List<JobDetail> jobDetails = new List<JobDetail>();
                //每个组有一个任务调度器 添加job
                FirstGroupJobCollect.AddJobs(jobDetails);

                foreach (var jobDetail in jobDetails)
                {
                    if (jobDetail.JobType == JobType.FirstJob)
                    {
                        IJobDetail job = JobBuilder.Create<FirstJob>()
                        .WithIdentity(jobDetail.JobName, jobDetail.JobGroup)
                        .Build();
                        ITrigger trigger = null;
                        if (!string.IsNullOrEmpty(jobDetail.JobScheduler.Cron))
                        {
                           
                            CronScheduleBuilder scheduleBuilder = CronScheduleBuilder.CronSchedule(jobDetail.JobScheduler.Cron);
                            trigger = TriggerBuilder.Create()
                             .WithIdentity(jobDetail.JobName, jobDetail.JobGroup)
                             .WithSchedule(scheduleBuilder)
                             .Build();
                        }
                        else 
                        {
                            trigger = TriggerBuilder.Create()
                             .WithIdentity(jobDetail.JobName, jobDetail.JobGroup)
                             .WithSimpleSchedule(x =>
                             {
                                 x.WithIntervalInSeconds(jobDetail.JobScheduler.Interval).RepeatForever();
                             })
                             .Build();
                        }
                      
                        //将创建的任务和触发器条件添加到创建的任务调度器当中
                        await scheduler.ScheduleJob(job, trigger);
                    }
                }
                //启动任务调度器
                await scheduler.Start();

                return true;
            }
            catch (Exception ex)
            {
           
            }
            return false;
        }
    }
}
