using MuTian.Sky.Core.Dependency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Quartz.Interfaces
{
    public interface IJobManage : IDependencySingleton
    {
        Task AddJobAsync(Type jobType, string cron, string name, string group, bool isStartNow);
        Task SchedudlerShutdownAsync();
        Task SchedudlerStartAsync();
    }
}
