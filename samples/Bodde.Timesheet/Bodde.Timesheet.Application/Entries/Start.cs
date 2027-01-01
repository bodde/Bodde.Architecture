using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;
using Bodde.Architecture.Services.FluentValidations;
using Bodde.Timesheet.Application.Entries.Common;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Entries;

public record StartRequest(string Name, long ProjectId) {}

public class Start(
    CompletePendingEntriesService completePendingEntriesService,
    IRepositoryService<Project, long> projectRepository
    )
    : IPostValidator<StartRequest>
    , IPostRule<StartRequest, Entry>
{
    public Task<ValidationResult> ValidatePostAsync(StartRequest dto, CancellationToken ct = default)
    {        
        var validator = new FluentValidator<StartRequest>(dto, cfg =>
        {
            cfg.RuleFor(x => x.Name).NotEmpty().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.ProjectId).NotNull().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.ProjectId).EntityMustExistAsync(projectRepository);
        });

        return validator.ValidateAsync(ct);
    }

    public async Task<Entry> ExecuteAsync((StartRequest request, Entry entity) input, CancellationToken ct = default)
    {
        await completePendingEntriesService.ExecuteAsync(ct);

        input.entity.StartedOn = DateTime.UtcNow;
        
        return input.entity;
    }


}
