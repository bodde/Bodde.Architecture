
using Bodde.Architecture.Application.Services;
using Bodde.Architecture.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Architecture.Application;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddArchitectureServices()
        {
            services.AddScoped(typeof(IGetManyService<,,>), typeof(GetManyService<,,>));
            services.AddScoped(typeof(IGetService<,,>), typeof(GetService<,,>));

            return services;
        }
    }
}