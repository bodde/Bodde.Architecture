using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
using Bodde.Timesheet.Domain.Entities;
using Bodde.Architecture.Services.FluentValidations;
using FluentValidation;

namespace Bodde.Timesheet.Application.Entries;

public abstract record Upsert
{
    public string? Title { get; set; }

    public DateTimeOffset? StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }

    public long? ProjectId { get; set; }
}

public record Create : Upsert { }
public record Update : Upsert { }


public class Crud(
        IRepositoryService<Project, long> projectRepositoryService
    ) 
    : IPostValidator<Create>
    , IPutValidator<Update, Entry>
{
    public Task<ValidationResult> ValidatePostAsync(Create requestDto, CancellationToken ct = default)
    {
        var validator = CreateUpsertValidator<Create>();
        return validator.ValidateAsync(requestDto, ct);
    }

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Entry entity,  CancellationToken ct = default)
    {        
        var validator = CreateUpsertValidator<Update>();
        return validator.ValidateAsync(requestDto, ct);
    }

    private FluentValidator<TDto> CreateUpsertValidator<TDto>()
        where TDto : Upsert
    {
        var validator = new FluentValidator<TDto>(cfg =>
        {
            cfg.RuleFor(x => x.Title).NotEmpty().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.ProjectId).NotNull().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.ProjectId).EntityMustExistAsync(projectRepositoryService);
            cfg.RuleFor(x => x.StartedOn).NotEmpty().WithErrorCode(ErrorCodes.Required);
        });

        return validator;
    }


}
