using Bodde.Architecture.Domain.Models;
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
    {
        var result = base.Validate(instance);

        return new ValidationResult
        {
            Errors = result.Errors
                .Select(e => new ValidationError(
                    e.ErrorCode,
                    e.ErrorMessage,
                    [ e.PropertyName ]
                ))  
                .ToList()
        };
    }

    public async Task<ValidationResult> ValidateAsync(CancellationToken ct)
    {
        var result = await base.ValidateAsync(instance, ct).ConfigureAwait(false);

        return new ValidationResult
        {
            Errors = result.Errors
                .Select(e => new ValidationError(
                    e.ErrorCode,
                    e.ErrorMessage,
                    [ e.PropertyName ]
                ))  
                .ToList()
        };
    }
}
