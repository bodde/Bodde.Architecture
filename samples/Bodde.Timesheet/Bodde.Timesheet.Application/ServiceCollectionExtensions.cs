using Bodde.Architecture.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Timesheet.Application;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddApplicationServices()
        {
            services.AddArchitectureServices();

            return services;
        }
    }
}