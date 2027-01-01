using Bodde.Architecture.Domain.Validations;
using FluentValidation;

namespace Bodde.Architecture.Services.FluentValidations;

public class FluentValidator<T> : AbstractValidator<T>
{
    private readonly T instance;

    public FluentValidator(T instance, Action<AbstractValidator<T>> configure)
    {
        configure(this);
        this.instance = instance;
    }

    public ValidationResult Validate() 
        => CreateValidationResult(Validate(instance));

    public async Task<ValidationResult> ValidateAsync(CancellationToken ct)
        => CreateValidationResult(await ValidateAsync(instance, ct).ConfigureAwait(false));
 
    private static ValidationResult CreateValidationResult(FluentValidation.Results.ValidationResult result) 
        => new() { Errors = result.Errors.Select(e => CreateValidationError(e)).ToList() };

    private static ValidationError CreateValidationError(FluentValidation.Results.ValidationFailure e) 
        => new(e.ErrorCode, e.ErrorMessage, [e.PropertyName]);
}
