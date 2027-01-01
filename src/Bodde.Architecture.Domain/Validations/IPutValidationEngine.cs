using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Validations;

public interface IPutValidationEngine<TRequestDto, TEntity>
{
    Task<ValidationResult> ValidateAsync(TRequestDto requestDto, TEntity entity);

    Task ValidateOrThrowAsync(TRequestDto requestDto, TEntity entity);
}
