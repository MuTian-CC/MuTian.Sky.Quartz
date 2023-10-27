using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using MuTian.Sky.Quartz.Attributes;
using MuTian.Sky.Quartz.Interfaces;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Quartz.Extensions
{
    public static class QuartzApplicationBuilderExtension
    {
        public static async Task<IApplicationBuilder> RegisterSysQuartzJobs(this IApplicationBuilder app)
        {
            var jobManager = app.ApplicationServices.GetRequiredService<IJobManage>();
            var compilationLibrarys = DependencyContext
            .Default
            .RuntimeLibraries
            .Where(c => !c.Serviceable && c.Type != "package" && c.Type == "project");

            foreach (var lib in compilationLibrarys)
            {
                var types = AssemblyLoadContext.Default
                   .LoadFromAssemblyName(new AssemblyName(lib.Name))
                   .GetTypes()
                   .Where(x => x.GetTypeInfo().BaseType != null && !x.IsAbstract && x.IsAssignableTo(typeof(IJob)))
                   .ToList();
                foreach (var type in types)
                {
                    var attribute = type.GetCustomAttribute(typeof(QuartzJobConfigAttribute));
                    if (attribute != null)
                    {
                        var quartzJobConfigAttribute = (QuartzJobConfigAttribute)attribute;
                        await jobManager.AddJobAsync(type,
                            quartzJobConfigAttribute.Cron,
                            quartzJobConfigAttribute.Name,
                            quartzJobConfigAttribute.Group,
                            quartzJobConfigAttribute.IsStartNow);
                    }
                }
            }
            await jobManager.SchedudlerStartAsync();
            return app;
        }
    }
}
