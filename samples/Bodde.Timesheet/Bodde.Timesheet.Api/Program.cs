using Bodde.Architecture.Services.Mapster;
using Bodde.Timesheet.Api.Endpoints;
using Bodde.Timesheet.Application;
using Bodde.Timesheet.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddInfrastructureBoundaries();
AddServices(builder.Services);

var app = builder.Build();
ConfigurePipeline(app);
ConfigureApiEndpoints(app);

app.Run();


static void AddServices(IServiceCollection services)
{
    services.AddMapsterServices();
    services.AddInfrastructureServices();
    services.AddApplicationServices();

    services.AddProblemDetails();
    services.AddOpenApi();  // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
    api.MapCustomerApi();
}