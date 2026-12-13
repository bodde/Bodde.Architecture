using Bodde.Architecture.Infrastructure.EFCore;
using Bodde.Timesheet.Domain;
using Bodde.Timesheet.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Bodde.Timesheet.Infrastructure;

public static class ServiceCollectionExtensions
{
    extension<T>(T applicationBuilder) where T : IHostApplicationBuilder
    {
        public T AddInfrastructureBoundaries()
        {        
            applicationBuilder.AddNpgsqlDbContext<TimesheetDbContext>(Constants.BoundaryNames.TimesheetDb);
            if(applicationBuilder.Environment.IsDevelopment())
            {
                applicationBuilder.Services.AddHostedService<DbResetService>();
            }

            return applicationBuilder;
        }
    }

    extension<T>(T services) where T : IServiceCollection
    {
        public T AddInfrastructureServices()
        {
            services.AddArchitectureServices();
            services.AddScoped<DbContext, TimesheetDbContext>();

            return services;
        }
    }
}
