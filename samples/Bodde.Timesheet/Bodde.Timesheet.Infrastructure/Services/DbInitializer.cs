using Bodde.Timesheet.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Bodde.Timesheet.Infrastructure.Services;

internal class DbInitializer : IHostedService
{
    private readonly IServiceProvider serviceProvider;

    public DbInitializer(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {   
        // temporary code to ensure the database is created and initialized when running the application in development mode
        // migration scripts should be used to create the database in production environments

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TimesheetDbContext>();
        
        await dbContext.Database.EnsureDeletedAsync(cancellationToken);
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        await SeedDataAsync(dbContext, cancellationToken);
    }

    private async Task SeedDataAsync(TimesheetDbContext dbContext, CancellationToken cancellationToken)
    {
        var customers = SeedCustomers(dbContext);
        var projects = SeedProjects(dbContext, customers);
        SeedEntries(dbContext, projects);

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

    private static Project[] SeedProjects(TimesheetDbContext dbContext, Customer[] customers)
    {
        var projectNames = new[]
        {
            "Customer Portal Modernization",
            "Data Analytics Platform",
            "Cloud Infrastructure Migration",
            "Mobile Workforce Application",
            "Inventory Management System",
            "E-commerce Platform Upgrade",
            "Cybersecurity Assessment",
            "Business Process Automation",
            "Reporting Dashboard Implementation",
            "Supply Chain Optimization",
            "Customer Relationship Management Rollout",
            "Workforce Scheduling Solution",
            "Digital Document Management",
            "Payment Processing Integration",
            "Predictive Maintenance Program",
            "Brand and Website Refresh",
            "Quality Management System",
            "Smart Facility Monitoring",
            "Cloud-Based Collaboration Platform"
        };

        var projects = customers
            .SelectMany((customer, customerIndex) => Enumerable.Range(0, 3).Select(projectIndex => new Project
            {
                Name = projectNames[(customerIndex * 3 + projectIndex) % projectNames.Length],
                Customer = customer
            }))
            .ToArray();

        dbContext.Projects.AddRange(projects);

        return projects;
    }

    private void SeedEntries(TimesheetDbContext dbContext, Project[] projects)
    {
        var entryNames = new[]
        {
            "Requirements workshop",
            "Project planning",
            "Architecture review",
            "Database schema design",
            "API endpoint implementation",
            "Frontend development",
            "Integration testing",
            "Bug investigation",
            "Code review",
            "Deployment preparation",
            "Customer feedback review",
            "Documentation update",
            "Performance analysis",
            "Security assessment",
            "User interface refinement",
            "Data migration",
            "Automated test development",
            "Production issue resolution",
            "Sprint planning",
            "Release verification"
        };

        var entryStartTimes = new[]
        {
            new DateTimeOffset(2026, 11, 2, 9, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 4, 10, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 6, 13, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 9, 9, 30, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 11, 11, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 13, 14, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 16, 9, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 18, 10, 30, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 20, 13, 0, 0, TimeSpan.Zero),
            new DateTimeOffset(2026, 11, 23, 9, 0, 0, TimeSpan.Zero)
        };

        var entries = projects.SelectMany(project => entryStartTimes.Select(startedOn => new Entry
        {
            Title = entryNames[Random.Shared.Next(entryNames.Length)],
            Project = project,
            StartedOn = startedOn,
            CompletedOn = startedOn.AddHours(3)
        }));

        dbContext.Entries.AddRange(entries);
    }


    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}