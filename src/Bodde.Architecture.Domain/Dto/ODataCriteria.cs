namespace Bodde.Architecture.Domain.Dto;

public record ODataCriteria(
    string? Filter = null, 
    string? OrderBy = null, 
    int? Skip = null,
    int? Top = null
);