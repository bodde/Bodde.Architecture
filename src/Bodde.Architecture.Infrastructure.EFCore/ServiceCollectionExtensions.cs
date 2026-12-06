
using Bodde.Architecture.Infrastructure.EFCore.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Architecture.Infrastructure.EFCore;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddArchitectureServices()
        {
            services.AddScoped(typeof(RepositoryToolkit<,,>));

            return services;
        }
    }
}