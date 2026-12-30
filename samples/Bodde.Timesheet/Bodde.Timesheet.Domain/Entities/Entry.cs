using Bodde.Architecture.Domain.Entities;

namespace Bodde.Timesheet.Domain.Entities;

public class Entry : IEntity<long>
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public long ProjectId { get; set; }

    public Project? Project { get; set; }

    public DateTimeOffset StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }
}
