using Microsoft.AspNetCore.Routing;

namespace Bodde.Architecture.Presentation.MinimalApi.Endpoints;

public static class EndpointRouteBuilderExtensions
{
    extension<T>(T routeBuilder) where T : IEndpointRouteBuilder
    {
        public IEndpointRouteBuilder MapEntityEndpoints(Action<EntityEndpointsBuilder> configure)
        {
            var opt = new EntityEndpointsBuilder(routeBuilder);
            configure(opt);

            return routeBuilder;
        }
    }
}
