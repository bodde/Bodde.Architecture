using Bodde.Timesheet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bodde.Timesheet.Infrastructure;

internal class TimesheetDbContext(DbContextOptions<TimesheetDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Project> Projects => Set<Project>();    
    public DbSet<Entry> Entries => Set<Entry>();
}
