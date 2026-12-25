using Bodde.Architecture.Domain.Dto;

namespace Bodde.Timesheet.Application.Entries;

public record ListItem : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public required long ProjectId { get; set; }

    public required string ProjectName { get; set; }

    public required long ProjectCustomerId { get; set; }

    public required string ProjectCustomerName { get; set; }

    public DateTimeOffset StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }
}

public record Detail : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public required Projects.Detail Project { get; set;  }

    public DateTimeOffset StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }
}

public abstract record Upsert
{
    public string? Title { get; set; }

    public DateTimeOffset? StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }

    public long? ProjectId { get; set; }
}

public record Create : Upsert { }
public record Update : Upsert { }