using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IDeleteValidationEngine<TEntity>
{
    Task<ValidationResult> ValidateAsync(TEntity entity, CancellationToken ct = default);

    Task ValidateOrThrowAsync(TEntity entity, CancellationToken ct = default);
}
