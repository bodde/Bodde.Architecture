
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

            services.AddScoped(typeof(IPutValidationEngine<,>), typeof(PutValidationEngine<,>));
            services.AddScoped(typeof(IPutRuleEngine<,>), typeof(PutRuleEngine<,>));
            services.AddScoped(typeof(IPutService<,,,>), typeof(PutService<,,,>));

            services.AddScoped(typeof(IDeleteValidationEngine<>), typeof(DeleteValidationEngine<>));
            services.AddScoped(typeof(IDeleteRuleEngine<>), typeof(DeleteRuleEngine<>));
            services.AddScoped(typeof(IDeleteService<,>), typeof(DeleteService<,>));

            return services;
        }

        public T AddValidators(Action<ValidatorBuilder> addValidators)
        {
            var validatorBuilderInstance = new ValidatorBuilder(services);
            addValidators(validatorBuilderInstance);

            return services;
        }
    }

    public class ValidatorBuilder
    {
        private IServiceCollection services;

        public ValidatorBuilder(IServiceCollection services)
        {
            this.services = services;
        }

        public ValidatorBuilder Add<TValidator>()
            where TValidator : class, IValidator
        {
            var validatorType = typeof(TValidator);

            var validatorInterfaces = validatorType
                .GetInterfaces()
                .Where(i => i.IsGenericType && i.IsAssignableTo(typeof(IValidator)))
                .ToList();
           
            validatorInterfaces.ForEach(i => services.AddScoped(i, validatorType));

            return this;
        }
    }
}