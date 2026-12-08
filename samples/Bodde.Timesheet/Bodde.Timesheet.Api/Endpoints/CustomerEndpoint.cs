
using Bodde.Architecture.Presentation.MinimalApi.Endpoints;
using Bodde.Timesheet.Application.Customers;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Api.Endpoints;

public static class CustomerEndpoints
{
    extension(IEndpointRouteBuilder routeBuilder)
    {
        public IEndpointRouteBuilder MapCustomerApi()
        {
            routeBuilder.MapEntityEndpoints(cfg => cfg
                .ForEntity<Customer, long>()                
                .AddGetMany<ListItem>()
                .AddGet<Detail>()
                .AddPost<CreateRequest, CreateResponse>()
                .AddPut<UpdateRequest, UpdateResponse>()
                .AddDelete()
                );

            return routeBuilder;
        }
    }
}
