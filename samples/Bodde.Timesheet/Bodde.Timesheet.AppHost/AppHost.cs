var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Bodde_Timesheet_Api>("api");

builder.Build().Run();
