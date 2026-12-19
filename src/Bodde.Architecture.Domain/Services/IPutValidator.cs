using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IPutValidator<TRequestDto, TEntity> : IValidator
{
    Task<ValidationResult> ValidateAsync(TRequestDto requestDto, TEntity entity);
}
