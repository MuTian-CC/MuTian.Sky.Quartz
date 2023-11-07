using Autofac;
using Autofac.Core;
using MuTian.Sky.Quartz.Interfaces;
using Quartz.Impl;
using Quartz.Spi;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Quartz
{
    public class MuTianQuartzModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<StdSchedulerFactory>().As<ISchedulerFactory>().SingleInstance().PropertiesAutowired();
            builder.RegisterType<IOCServiceJobFactory>().As<IJobFactory>().SingleInstance().PropertiesAutowired();
            builder.RegisterType<JobManage>().As<IJobManage>().SingleInstance().PropertiesAutowired();
        }
    }
}
