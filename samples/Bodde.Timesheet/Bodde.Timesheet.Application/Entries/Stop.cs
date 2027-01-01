using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Application.Entries;

public record StopRequest {}

public class Stop
    : IPutValidator<StopRequest, Entry>
    , IPutRule<StopRequest, Entry>
{    
    public Task<ValidationResult> ValidatePutAsync(StopRequest requestDto, Entry entity, CancellationToken ct = default)
    {
        var validationResult = new ValidationResult();

        if (entity.CompletedOn.HasValue)
        {
            var validationError = new ValidationErrorInvalidOperation("The entry is already stopped.");
            validationResult.Errors.Add(validationError);
        }

        return Task.FromResult(validationResult);
    }
    
    public Task<Entry> ExecuteAsync(PutRuleContext<StopRequest, Entry> context, CancellationToken ct = default)
    {
        context.UpdatedEntity.CompletedOn = DateTime.UtcNow;

        return Task.FromResult(context.UpdatedEntity);
    }
}
