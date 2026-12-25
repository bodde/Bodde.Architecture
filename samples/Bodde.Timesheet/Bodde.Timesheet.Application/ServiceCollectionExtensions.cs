using Bodde.Architecture.Application;
using Bodde.Architecture.Services.Mapster;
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

            services.AddValidators(cfg => cfg
                .Add<Customers.Validator>()
                .Add<Projects.Validator>()
                .Add<Entries.Validator>()
                );

            return services;
        }
    }
}