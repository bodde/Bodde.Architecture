using Bodde.Architecture.Domain.Models;
using FluentValidation;

namespace Bodde.Timesheet.Application.Services;

public class FluentValidator<T> : AbstractValidator<T>
{
    public FluentValidator(Action<AbstractValidator<T>> configure)
    {
        configure(this);
    }

    public new ValidationResult Validate(T instance)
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

    public new async Task<ValidationResult> ValidateAsync(T instance, CancellationToken ct)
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
