namespace Bodde.Architecture.Domain.Dto;

public record QueryResult<T>(T[] Items, int TotalCount);
