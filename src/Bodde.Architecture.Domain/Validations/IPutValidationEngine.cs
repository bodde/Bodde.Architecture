namespace Bodde.Architecture.Domain.Validations;

public interface IPutValidationEngine<TRequestDto, TEntity>
{
    Task<ValidationResult> ValidateAsync(TRequestDto requestDto, TEntity entity, CancellationToken ct = default);

    Task ValidateOrThrowAsync(TRequestDto requestDto, TEntity entity, CancellationToken ct = default);
}
