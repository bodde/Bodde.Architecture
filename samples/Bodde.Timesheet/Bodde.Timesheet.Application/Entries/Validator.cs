using Bodde.Architecture.Application.Extensions;
using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Entries;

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
