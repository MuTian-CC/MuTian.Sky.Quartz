using Quartz.Spi;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MuTian.Sky.Quartz.Interfaces;

namespace MuTian.Sky.Quartz
{
    public class JobManage : IJobManage
    {
        private ISchedulerFactory _schedulerFactory;
        private IScheduler _scheduler;
        private IJobFactory _IOCServiceJobFactory;
        public JobManage(ISchedulerFactory schedulerFactory, IJobFactory jobFactory)
        {
            _schedulerFactory = schedulerFactory;
            _IOCServiceJobFactory = jobFactory;
            _scheduler = _schedulerFactory.GetScheduler().Result;
            _scheduler.JobFactory = _IOCServiceJobFactory;
        }

        public async Task SchedudlerStartAsync()
        {
            if (!_scheduler.IsStarted)
            {
                await _scheduler.Start();
            }
        }

        public async Task SchedudlerShutdownAsync()
        {
            if (!_scheduler.IsShutdown)
            {
                await _scheduler.Shutdown();
            }
        }


        public async Task AddJobAsync(Type jobType, string cron, string name, string group, bool isStartNow)
        {
            var job = JobBuilder.Create(jobType).Build();
            var triggerBuild = TriggerBuilder.Create();
            if (isStartNow)
            {
                triggerBuild.StartNow();
            }
            if (!string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(group))
            {
                triggerBuild.WithIdentity(name);
            }
            else if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(group))
            {
                triggerBuild.WithIdentity(name, group);
            }
            var trigger = triggerBuild.WithCronSchedule(cron).Build();
            await _scheduler.ScheduleJob(job, trigger);
        }
    }
}
