using Scalar.Aspire;


var builder = DistributedApplication.CreateBuilder(args);

var api = builder
    .AddDotnetProject("apiservice", "../Bodde.Timesheet.Api/Bodde.Timesheet.Api.csproj");

var scalar = builder.AddScalarApiReference()
    .WithApiReference(api);

    
#pragma warning disable ASPIRERESOURCETRAITS001

api.WithTags("api");
scalar.WithTags("api");
    
#pragma warning restore ASPIRERESOURCETRAITS001

builder.Build().Run();
