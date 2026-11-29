var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddDotnetProject("apiservice", "../Bodde.Timesheet.Api/Bodde.Timesheet.Api.csproj");

builder.Build().Run();
