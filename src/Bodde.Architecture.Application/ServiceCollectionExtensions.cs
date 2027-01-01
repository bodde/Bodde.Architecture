
using Bodde.Architecture.Application.Rules;
using Bodde.Architecture.Application.Services;
using Bodde.Architecture.Application.Validations;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;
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

            services.AddScoped(typeof(IPutValidationEngine<,>), typeof(PutValidationEngine<,>));
            services.AddScoped(typeof(IPutRuleEngine<,>), typeof(PutRuleEngine<,>));
            services.AddScoped(typeof(IPutService<,,,>), typeof(PutService<,,,>));

            services.AddScoped(typeof(IDeleteValidationEngine<>), typeof(DeleteValidationEngine<>));
            services.AddScoped(typeof(IDeleteRuleEngine<>), typeof(DeleteRuleEngine<>));
            services.AddScoped(typeof(IDeleteService<,>), typeof(DeleteService<,>));

            return services;
        }

        public T AddFeatures(Action<FeatureBuilder> configureFeatures)
        {
            var validatorBuilderInstance = new FeatureBuilder(services);
            configureFeatures(validatorBuilderInstance);

            return services;
        }
    }

    public class FeatureBuilder
    {
        private IServiceCollection services;

        public FeatureBuilder(IServiceCollection services)
        {
            this.services = services;
        }

        public FeatureBuilder Add<TFeature>()
        {
            var featureType = typeof(TFeature);

            var featureInterfaces = featureType
                .GetInterfaces()
                .Where(i => 
                    i.IsAssignableTo(typeof(IValidator))
                    || i.IsAssignableTo(typeof(IRule))
                )
                .ToList();
           
            featureInterfaces.ForEach(i => services.AddScoped(i, featureType));

            return this;
        }
    }
}