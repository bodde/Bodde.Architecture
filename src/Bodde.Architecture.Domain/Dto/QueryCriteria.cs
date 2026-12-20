namespace Bodde.Architecture.Domain.Dto;

public record QueryCriteria(
    string? Filter = null, 
    string? OrderBy = null, 
    int? Skip = null,
    int? Top = null
);