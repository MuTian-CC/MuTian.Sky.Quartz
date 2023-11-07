
using Autofac;
using Autofac.Extensions.DependencyInjection;
using MuTian.Sky.Core;
using MuTian.Sky.Core.Extensions;
using MuTian.Sky.Quartz.Extensions;

namespace MuTian.Sky.Quartz.API.Test
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
            {
                //containerBuilder.RegisterModule<QuartzManagerModule>();
                containerBuilder.RegisterModule<MuTianAutomaticInjectionModule>();
                containerBuilder.RegisterModule<MuTianQuartzModule>();
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            await app.RegisterSysQuartzJobs();

            app.MapControllers();

            app.Run();
        }
    }
}