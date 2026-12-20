using Bodde.Architecture.Domain.Models;


namespace Bodde.Architecture.Domain.Services;

public interface IDeleteValidator<TEntity> : IValidator
{
    Task<ValidationResult> ValidateAsync(TEntity entity, CancellationToken ct = default);
}
