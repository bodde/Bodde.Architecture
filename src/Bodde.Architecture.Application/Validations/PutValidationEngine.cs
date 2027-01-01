using Bodde.Architecture.Domain.Exceptions;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Validations;

public class PutValidationEngine<TRequestDto, TEntity>(
    IEnumerable<IPutValidator<TRequestDto, TEntity>> validators
)
: IPutValidationEngine<TRequestDto, TEntity>
{
    public async Task<ValidationResult> ValidateAsync(TRequestDto dto, TEntity entity)
    {       
        var validationResult = new ValidationResult();
        foreach (var validator in validators)
        {
            // TODO logging and try/catch could be added here

            var result = await validator.ValidatePutAsync(dto, entity);
            validationResult.Errors.AddRange(result.Errors);
        }
        
        return validationResult;
    }

    public async Task ValidateOrThrowAsync(TRequestDto dto, TEntity entity)
    {
        var validationResult = await ValidateAsync(dto, entity);
        if(!validationResult.IsValid)
        {
            throw new ValidationException(validationResult);
        }
    }
}
