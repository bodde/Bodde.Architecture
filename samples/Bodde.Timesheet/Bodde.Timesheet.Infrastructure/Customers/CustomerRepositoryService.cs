using Bodde.Architecture.Infrastructure.EFCore.Services;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Infrastructure.Customers;

internal class CustomerRepositoryService(
    TimesheetDbContext dbContext, 
    RepositoryToolkit<Customer, long> toolkit
    ) : RepositoryService<Customer, long>(dbContext, toolkit)
{
}
