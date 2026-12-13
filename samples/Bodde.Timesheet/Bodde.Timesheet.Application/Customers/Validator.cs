using System;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
using FluentValidation;

namespace Bodde.Timesheet.Application.Customers;

public class Validator : IPostValidator<Create>
{
    public Task<ValidationResult> ValidateAsync(Create requestDto, CancellationToken ct = default)
    {
        var validator = new FluentValidator<Create>(cfg =>
        {
            cfg.RuleFor(x => x.Name)
                .NotEmpty()
                .WithErrorCode(ErrorCodes.Required)
                ;
        });
        
        return Task.FromResult(validator.Validate(requestDto));
    }
}

