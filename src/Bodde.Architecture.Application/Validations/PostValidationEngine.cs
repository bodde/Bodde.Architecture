using Bodde.Architecture.Domain.Exceptions;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Validations;

public class PostValidationEngine<TRequestDto>(
    IEnumerable<IPostValidator<TRequestDto>> validators
)
: IPostValidationEngine<TRequestDto>
{
    public async Task<ValidationResult> ValidateAsync(TRequestDto dto, CancellationToken ct = default)
    {       
        var validationResult = new ValidationResult();
        foreach (var validator in validators)
        {
            // TODO logging and try/catch could be added here

            var result = await validator.ValidatePostAsync(dto, ct).ConfigureAwait(false);
            validationResult.Errors.AddRange(result.Errors);
        }
        
        return validationResult;
    }

    public async Task ValidateOrThrowAsync(TRequestDto dto, CancellationToken ct = default)
    {
        var validationResult = await ValidateAsync(dto, ct).ConfigureAwait(false);
        if(!validationResult.IsValid)
        {
            throw new ValidationException(validationResult);
        }
    }
}
