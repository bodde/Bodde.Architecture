using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Validations;

public class PutValidationEngine<TRequestDto, TEntity>(
    IEnumerable<IPutValidator<TRequestDto, TEntity>> validators
)
: IPutValidationEngine<TRequestDto, TEntity>
{
    public async Task<ValidationResult> ValidateAsync(TRequestDto dto, TEntity entity, CancellationToken ct = default)
    {       
        var validationResult = new ValidationResult();
        foreach (var validator in validators)
        {
            // TODO logging and try/catch could be added here

            var result = await validator.ValidatePutAsync(dto, entity, ct);
            validationResult.Errors.AddRange(result.Errors);
        }
        
        return validationResult;
    }

    public async Task ValidateOrThrowAsync(TRequestDto dto, TEntity entity, CancellationToken ct = default)
    {
        var validationResult = await ValidateAsync(dto, entity, ct);
        if(!validationResult.IsValid)
        {
            throw new ValidationException(validationResult);
        }
    }
}
