using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Validations;

public interface IPutValidator<TRequestDto, TEntity> : IValidator
{
    Task<ValidationResult> ValidatePutAsync(TRequestDto requestDto, TEntity entity, CancellationToken ct = default);
}
