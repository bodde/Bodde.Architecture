
using Bodde.Architecture.Presentation.MinimalApi.Endpoints;
using Bodde.Timesheet.Application.Customers;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Api.Endpoints;

public static class CustomerEndpoints
{
    extension(IEndpointRouteBuilder routeBuilder)
    {
        public IEndpointRouteBuilder MapCustomers()
        {
            routeBuilder.MapEntityEndpoints(cfg => cfg
                .ForEntity<Customer, long>()                
                .AddGetMany<Resource>()
                .AddGet<Resource>()
                .AddPost<Create, Resource>()
                .AddPut<Update, Resource>()
                .AddDelete()
                );

            return routeBuilder;
        }
    }
}
