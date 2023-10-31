using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Quartz.Extensions
{
    public static class QuartzServiceCollectionExtension
    {
        public static IServiceCollection AddMuTianQuartz(this IServiceCollection services) {
            services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();
            services.AddSingleton<IJobFactory, IOCServiceJobFactory>();
            return services;
        }
    }
}
