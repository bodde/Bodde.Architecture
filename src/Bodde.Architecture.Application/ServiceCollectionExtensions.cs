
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


            services.AddScoped(typeof(IPostValidationEngine<>), typeof(PostValidationEngine<>));
            services.AddScoped(typeof(IPostRuleEngine<,>), typeof(PostRuleEngine<,>));
            services.AddScoped(typeof(IPostService<,,,>), typeof(PostService<,,,>));

            return services;
        }
    }
}