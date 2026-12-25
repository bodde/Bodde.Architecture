using Bodde.Architecture.Domain.Entities;

namespace Bodde.Timesheet.Domain.Entities;

public class Project : IEntity<long>
{
    public long Id { get; set; }
    
    public required string Name { get; set; }

    public long CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public ICollection<Entry> Entries { get; set; } = [];
}
