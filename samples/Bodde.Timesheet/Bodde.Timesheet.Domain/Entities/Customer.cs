using Bodde.Architecture.Domain.Entities;

namespace Bodde.Timesheet.Domain.Entities;

public class Customer : IEntity<long>
{
    public long Id { get; set; }
    
    public required string Name { get; set; }

    public ICollection<Project> Projects { get; set; } = [];
}
