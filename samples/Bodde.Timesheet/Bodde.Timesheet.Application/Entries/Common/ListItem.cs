using Bodde.Architecture.Domain.Dto;

namespace Bodde.Timesheet.Application.Entries.Common;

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