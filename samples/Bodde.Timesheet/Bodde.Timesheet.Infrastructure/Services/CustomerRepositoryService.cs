using Bodde.Architecture.Infrastructure.EFCore.Services;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Infrastructure.Services;

public class CustomerRepositoryService(
    TimesheetDbContext dbContext, 
    RepositoryToolkit<CustomerRepositoryService, Customer, long> toolkit
    ) : RepositoryService<CustomerRepositoryService, Customer, long>(dbContext, toolkit)
{
}
