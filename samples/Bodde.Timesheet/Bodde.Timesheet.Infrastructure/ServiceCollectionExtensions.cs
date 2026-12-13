using Bodde.Architecture.Infrastructure.EFCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Bodde.Timesheet.Infrastructure;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddInfrastructureServices()
        {
            services.AddArchitectureServices();
            services.AddScoped<DbContext, TimesheetDbContext>();

            return services;
        }
    }

    extension<T>(T applicationBuilder) where T : IHostApplicationBuilder
    {
        public T AddInfrastructureBoundaries()
        {        
            applicationBuilder.AddNpgsqlDbContext<TimesheetDbContext>("timesheetDb");

            return applicationBuilder;
        }
    }
}
