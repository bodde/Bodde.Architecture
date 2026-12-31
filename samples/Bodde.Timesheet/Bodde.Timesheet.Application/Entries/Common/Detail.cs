using Bodde.Architecture.Domain.Dto;

namespace Bodde.Timesheet.Application.Entries.Common;

public record Detail : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public required Projects.Detail Project { get; set;  }

    public DateTimeOffset StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }
}