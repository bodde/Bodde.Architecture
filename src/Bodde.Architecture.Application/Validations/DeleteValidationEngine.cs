using Bodde.Architecture.Domain.Exceptions;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Validations;

public class DeleteValidationEngine<TEntity>(
    IEnumerable<IDeleteValidator<TEntity>> validators
)
: IDeleteValidationEngine<TEntity>
{
    public async Task<ValidationResult> ValidateAsync(TEntity entity, CancellationToken ct = default)
    {       
        var validationResult = new ValidationResult();
        foreach (var validator in validators)
        {
            // TODO logging and try/catch could be added here

            var result = await validator.ValidateDeleteAsync(entity, ct);
            validationResult.Errors.AddRange(result.Errors);
        }
        
        return validationResult;
    }

    public async Task ValidateOrThrowAsync(TEntity entity, CancellationToken ct = default)
    {
        var validationResult = await ValidateAsync(entity, ct);
        if(!validationResult.IsValid)
        {
            throw new ValidationException(validationResult);
        }
    }
}
