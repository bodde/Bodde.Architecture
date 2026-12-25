using Bodde.Timesheet.Api.Endpoints;
using Bodde.Timesheet.Application;
using Bodde.Timesheet.Infrastructure;
using Microsoft.AspNetCore.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddInfrastructureBoundaries();
AddServices(builder.Services);

var app = builder.Build();
ConfigurePipeline(app);
ConfigureApiEndpoints(app);

app.Run();


static void AddServices(IServiceCollection services)
{
    services.AddInfrastructureServices();
    services.AddApplicationServices();

    services.AddProblemDetails();

    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    services.AddOpenApi(options =>
    {
        var namespacePrefix = "Bodde.Timesheet.Application."; 
        options.CreateSchemaReferenceId = typeInfo =>
        {
            var type = typeInfo.Type;

            if (type.Namespace?.StartsWith(namespacePrefix) == true)
            {
                return $"{type.Namespace[namespacePrefix.Length..]}.{type.Name}";
            }

            return OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);
        };
    });
}

static void ConfigurePipeline(WebApplication app)
{
    app.UseExceptionHandler();
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }
}

static void ConfigureApiEndpoints(WebApplication app)
{
    var api = app.MapGroup("/api");

    api.MapCustomers();
    api.MapProjects();
    api.MapEntries();
}