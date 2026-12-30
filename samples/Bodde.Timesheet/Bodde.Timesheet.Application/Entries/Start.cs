using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Entries.Common;
using Bodde.Timesheet.Application.Services;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Entries;

public record StartRequest(string Name, long ProjectId) {}

public class Start(
    CompletePendingEntriesService completePendingEntriesService
    )
    : IPostValidator<StartRequest>
    , IPostRule<StartRequest, Entry>
{
    public async Task<ValidationResult> ValidatePostAsync(StartRequest dto, CancellationToken ct = default)
    {        
        var validator = new FluentValidator<StartRequest>(cfg =>
        {
            cfg.RuleFor(x => x.Name).NotEmpty().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.ProjectId).NotNull().WithErrorCode(ErrorCodes.Required);
        });

        var validationResult = validator.Validate(dto);

        // TODO
        //await validateProjectRelationService.ExecuteAsync((dto.ProjectId, validationResult), ct);

        return validationResult;
    }

    public async Task<Entry> ExecuteAsync((StartRequest request, Entry entity) input, CancellationToken ct = default)
    {
        await completePendingEntriesService.ExecuteAsync(ct);

        input.entity.StartedOn = DateTime.UtcNow;
        
        return input.entity;
    }


}
