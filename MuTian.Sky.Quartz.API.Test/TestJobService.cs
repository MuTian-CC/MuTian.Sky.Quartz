using MuTian.Sky.Core.Dependency;
using MuTian.Sky.Quartz.Attributes;
using Quartz;

namespace MuTian.Sky.Quartz.API.Test
{
    [DisallowConcurrentExecution]
    [QuartzJobConfig(Cron = "0/5 * * * * ?")]
    public class TestJobService : IJob, IDependencyTransient
    {
        public TestJobService()
        {
            
        }

        public Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("任务已经执行"+Thread.CurrentThread.Name);
            return Task.CompletedTask;
        }
    }
}
