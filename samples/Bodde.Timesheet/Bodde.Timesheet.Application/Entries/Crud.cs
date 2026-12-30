using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;


namespace Bodde.Timesheet.Application.Entries;

public record ListItem : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public required long ProjectId { get; set; }

    public required string ProjectName { get; set; }

    public required long ProjectCustomerId { get; set; }

    public required string ProjectCustomerName { get; set; }

    public DateTimeOffset StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }
}

public record Detail : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public required Projects.Detail Project { get; set;  }

    public DateTimeOffset StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }
}

public abstract record Upsert
{
    public string? Title { get; set; }

    public DateTimeOffset? StartedOn { get; set; }

    public DateTimeOffset? CompletedOn { get; set; }

    public long? ProjectId { get; set; }
}

public record Create : Upsert { }
public record Update : Upsert { }


public class Validator() : 
    IPostValidator<Create>, 
    IPutValidator<Update, Entry>
{
    public Task<ValidationResult> ValidatePostAsync(Create requestDto, CancellationToken ct = default)
    {
        var validator = CreateUpsertValidator<Create>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Entry entity)
    {        
        var validator = CreateUpsertValidator<Update>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    private FluentValidator<TDto> CreateUpsertValidator<TDto>()
        where TDto : Upsert
    {
        var validator = new FluentValidator<TDto>(cfg =>
        {
            cfg.RuleFor(x => x.Title).NotEmpty().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.ProjectId).NotNull().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.StartedOn).NotEmpty().WithErrorCode(ErrorCodes.Required);
        });

        return validator;
    }
}
