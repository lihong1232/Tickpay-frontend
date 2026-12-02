using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace templateWorker.Jobs.FirstGroup
{
    public class FirstGroupJobCollect
    {
        private const string FirstGroup = "First";
        public static void AddJobs(List<JobDetail> jobs)
        {
            jobs.Add(new JobDetail()
            {
                JobType = JobType.FirstJob,
                JobGroup = FirstGroup,
                JobName = "FirstJob",
                JobScheduler = new JobScheduler()
                {
                    Interval = 3
                }
            });
        }
    }
}
