using Bodde.Architecture.Domain.Dto;

namespace Bodde.Timesheet.Application.Customers;

public record ListItem: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }
}


public record Detail: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }
}

public abstract record UpsertRequest
{
    public string? Name { get; set; }
}

public record CreateRequest : UpsertRequest {}

public record CreateResponse : Detail {}

public record UpdateRequest : UpsertRequest {}

public record UpdateResponse : Detail {}