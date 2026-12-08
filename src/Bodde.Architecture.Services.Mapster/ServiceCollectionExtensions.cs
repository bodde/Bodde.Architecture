
using Bodde.Architecture.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Architecture.Services.Mapster;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddMapsterServices()
        {
            services.AddSingleton<IMapperService, MapperService>();

            return services;
        }
    }
}