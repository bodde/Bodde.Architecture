using Bodde.Architecture.Application;
using Bodde.Architecture.Services.Mapster;
using Bodde.Timesheet.Application.Entries.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Timesheet.Application;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddApplicationServices()
        {
            services.AddArchitectureServices();
            services.AddMapsterServices();

            services.AddFeatures(cfg => cfg
                .Add<Customers.Crud>()
                .Add<Projects.Crud>()
                .Add<Entries.Crud>()
                .Add<Entries.Start>()
                .Add<Entries.Stop>()
                .Add<Entries.Restart>()
                );

            services.AddScoped<CompletePendingEntriesService>();

            return services;
        }
    }
}