namespace Bodde.Architecture.Domain.Dto;

public record ODataResult<T>(T[] Items, int TotalCount);
