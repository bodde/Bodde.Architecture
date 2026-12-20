using Bodde.Timesheet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bodde.Timesheet.Infrastructure;

internal class TimesheetDbContext : DbContext
{
    public TimesheetDbContext(DbContextOptions<TimesheetDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Project> Projects => Set<Project>();
}
