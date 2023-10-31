using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Spi;
using MuTian.Sky.Core.Dependency;

namespace MuTian.Sky.Quartz
{
    public class IOCServiceJobFactory : IJobFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public IOCServiceJobFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public IJob NewJob(TriggerFiredBundle bundle, IScheduler scheduler)
        {
            var scope = _serviceProvider.CreateScope();
            return scope.ServiceProvider.GetRequiredService(bundle.JobDetail.JobType) as IJob;
        }

        public void ReturnJob(IJob job)
        {
            var disposable = job as IDisposable;
            disposable?.Dispose();
        }
    }
}
