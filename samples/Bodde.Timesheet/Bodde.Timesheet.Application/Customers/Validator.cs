using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Customers;

public class Validator : 
    IPostValidator<Create>, 
    IPutValidator<Update, Customer>
{
    public Task<ValidationResult> ValidateAsync(Create requestDto, CancellationToken ct = default)
    {
        var validator = CreateUpsertValidator<Create>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    public Task<ValidationResult> ValidateAsync(Update requestDto, Customer entity)
    {        
        var validator = CreateUpsertValidator<Update>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    private FluentValidator<TDto> CreateUpsertValidator<TDto>()
        where TDto : Upsert
    {
        var validator = new FluentValidator<TDto>(cfg =>
        {
            cfg.RuleFor(x => x.Name)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.Required)
                ;
        });

        return validator;
    }
}
