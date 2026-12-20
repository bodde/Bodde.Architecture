using Bodde.Architecture.Domain.Dto;

namespace Bodde.Timesheet.Application.Projects;

public record ListItem: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required long CustomerId { get; set; }

    public required string CustomerName { get; set; }
}

public record Detail: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required Customers.Resource Customer { get; set;  }
}

public abstract record Upsert
{
    public string? Name { get; set; }

    public long? CustomerId { get; set; }
}

public record Create : Upsert {}
public record Update : Upsert {}