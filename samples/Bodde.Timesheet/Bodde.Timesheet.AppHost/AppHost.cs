var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("apiservice", "../Bodde.Timesheet.Api/Bodde.Timesheet.Api.csproj");

builder.Build().Run();
