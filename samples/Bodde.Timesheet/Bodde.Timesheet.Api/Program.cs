using Bodde.Architecture.Services.Mapster;
using Bodde.Timesheet.Api.Endpoints;
using Bodde.Timesheet.Application;
using Bodde.Timesheet.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
AddBoundaries(builder);
AddServices(builder.Services);

var app = builder.Build();
ConfigurePipeline(app);
ConfigureApiEndpoints(app);

await InitializeDatabaseAsync(app);



app.Run();


static void AddBoundaries(WebApplicationBuilder builder)
{
    builder.AddNpgsqlDbContext<TimesheetDbContext>("timesheetDb");
}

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

static async Task InitializeDatabaseAsync(WebApplication app)
{
    // temporary code to ensure the database is created when running the application in development mode
    // migration scripts should be used to create the database in production environments
    if (app.Environment.IsDevelopment())
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TimesheetDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
    }
}