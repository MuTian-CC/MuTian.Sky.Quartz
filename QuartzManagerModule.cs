using Autofac;
using Quartz.Impl;

namespace MuTian.Sky.Quartz
{
    public class QuartzManagerModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<StdSchedulerFactory>()
             .AsSelf()
             .AsImplementedInterfaces()
             .SingleInstance()
             .PropertiesAutowired();
            builder.RegisterType<IOCServiceJobFactory>()
             .AsSelf()
             .AsImplementedInterfaces()
             .SingleInstance()
             .PropertiesAutowired();
        }
    }
}
