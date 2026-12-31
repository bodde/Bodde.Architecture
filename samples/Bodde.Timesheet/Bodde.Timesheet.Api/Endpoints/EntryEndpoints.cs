
using Bodde.Architecture.Presentation.MinimalApi.Endpoints;
using Bodde.Timesheet.Application.Entries;
using Bodde.Timesheet.Application.Entries.Common;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Api.Endpoints;

public static class EntryEndpoints
{
    extension(IEndpointRouteBuilder routeBuilder)
    {
        public IEndpointRouteBuilder MapEntries()
        {
            routeBuilder.MapEntityEndpoints(cfg => cfg
                .ForEntity<Entry, long>()                
                .AddGetMany<ListItem>()
                .AddGet<Detail>()
                .AddPost<Create, Detail>()
                .AddPut<Update, Detail>()
                .AddDelete()
                .AddPost<StartRequest, Detail>("start")
                .AddPost<StopRequest, Detail>("stop")
                .AddPost<RestartRequest, Detail>("restart")
                );

            return routeBuilder;
        }
    }
}
