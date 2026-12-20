using Bodde.Timesheet.Domain;
using Scalar.Aspire;


var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres")
    .WithPgWeb();

var timesheetDb = postgres
    .AddDatabase(Constants.BoundaryNames.TimesheetDb, "Timesheet");

var api = builder
    .AddDotnetProject("apiservice", "../Bodde.Timesheet.Api/Bodde.Timesheet.Api.csproj")
    .WithReference(timesheetDb);

var scalar = builder.AddScalarApiReference()
    .WithApiReference(api);

#pragma warning disable ASPIRERESOURCETRAITS001

postgres.WithTags("database");
timesheetDb.WithTags("database");

api.WithTags("api");
scalar.WithTags("api");
    
#pragma warning restore ASPIRERESOURCETRAITS001

builder.Build().Run();
