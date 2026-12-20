using Bodde.Architecture.Domain.Dto;

namespace Bodde.Timesheet.Application.Customers;

public record Resource: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }
}

public abstract record Upsert
{
    public string? Name { get; set; }
}

public record Create : Upsert {}
public record Update : Upsert {}