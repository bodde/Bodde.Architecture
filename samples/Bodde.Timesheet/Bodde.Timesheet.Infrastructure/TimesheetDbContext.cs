using Bodde.Timesheet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bodde.Timesheet.Infrastructure;

public class TimesheetDbContext : DbContext
{
    public TimesheetDbContext(DbContextOptions<TimesheetDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
}
