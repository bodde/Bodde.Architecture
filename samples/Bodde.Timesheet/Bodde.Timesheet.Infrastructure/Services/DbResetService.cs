using Bodde.Timesheet.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Bodde.Timesheet.Infrastructure.Services;

// temporary code to ensure the database is created and initialized when running the application in development mode
// migration scripts should be used to create the database in production environments
internal class DbResetService : IHostedService
{
    private readonly IServiceProvider serviceProvider;

    public DbResetService(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {   
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TimesheetDbContext>();
        
        await dbContext.Database.EnsureDeletedAsync(cancellationToken);
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        await SeedDataAsync(dbContext, cancellationToken);
    }

    private async Task SeedDataAsync(TimesheetDbContext dbContext, CancellationToken cancellationToken)
    {
        var customers = SeedCustomers(dbContext);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static Customer[] SeedCustomers(TimesheetDbContext dbContext)
    {
        var customerNames = new[]
        {
            "Acme Solutions",
            "BrightPath Consulting",
            "Cedar Ridge Technologies",
            "Clearwater Logistics",
            "Evergreen Design Group",
            "Fairview Manufacturing",
            "Frostline Energy",
            "Golden Harbor Media",
            "Horizon Analytics",
            "Ironwood Engineering",
            "Juniper Health Systems",
            "Kingswell Foods",
            "Lighthouse Creative",
            "Maple Creek Software",
            "Northstar Properties",
            "Oakstone Financial",
            "Pinecrest Communications",
            "Redwood Retail Group",
            "Silverline Transport",
            "Westbridge Services"
        };

        var customers = customerNames.Select(name => new Customer { Name = name }).ToArray();
        dbContext.Customers.AddRange(customers);

        return customers;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}