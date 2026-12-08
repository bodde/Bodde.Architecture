using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Infrastructure.EFCore;
using Bodde.Timesheet.Domain.Entities;
using Bodde.Timesheet.Infrastructure.Customers;
using Microsoft.Extensions.DependencyInjection;

namespace Bodde.Timesheet.Infrastructure;

public static class ServiceCollectionExtensions
{
    extension<T>(T services) where T : IServiceCollection
    {
        public T AddInfrastructureServices()
        {
            services.AddArchitectureServices();

            services.AddScoped<IRepositoryService<Customer, long>, CustomerRepositoryService>();

            return services;
        }
    }
}
