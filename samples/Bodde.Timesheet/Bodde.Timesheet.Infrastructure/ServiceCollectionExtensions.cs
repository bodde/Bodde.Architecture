using Bodde.Architecture.Infrastructure.EFCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Timesheet.Infrastructure;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddInfrastructureServices()
        {
            services.AddArchitectureServices();

            return services;
        }
    }
}