
using Bodde.Architecture.Presentation.MinimalApi.Endpoints;
using Bodde.Timesheet.Application.Projects;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Api.Endpoints;

public static class ProjectEndpoints
{
    extension(IEndpointRouteBuilder routeBuilder)
    {
        public IEndpointRouteBuilder MapProjects()
        {
            routeBuilder.MapEntityEndpoints(cfg => cfg
                .ForEntity<Project, long>()                
                .AddGetMany<ListItem>()
                .AddGet<Detail>()
                .AddPost<Create, Detail>()
                .AddPut<Update, Detail>()
                .AddDelete()
                );

            return routeBuilder;
        }
    }
}
