using Bodde.Timesheet.Api.Endpoints;
using Bodde.Timesheet.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddApplicationServices();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();  // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Configure API endpoints
var api = app.MapGroup("/api");

api.MapCustomerApi();

app.Run();

