using Bodde.Architecture.Application.Extensions;
using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;
using Bodde.Architecture.Services.FluentValidations;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Customers;

public record Resource: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }
}

public abstract record Upsert
{
    public string? Name { get; set; }
}

public record Create : Upsert {}
public record Update : Upsert {}


public class Crud(IRepositoryService<Project, long> projectRepository) : 
    IPostValidator<Create>, 
    IPutValidator<Update, Customer>,
    IDeleteValidator<Customer>
{
    public Task<ValidationResult> ValidatePostAsync(Create requestDto, CancellationToken ct = default)
        => CreateUpsertValidator(requestDto).ValidateAsync(ct);

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Customer entity,  CancellationToken ct = default)
        => CreateUpsertValidator(requestDto).ValidateAsync(ct);

    public Task<ValidationResult> ValidateDeleteAsync(Customer entity, CancellationToken ct = default)
        => CreateDeleteValidator(entity).ValidateAsync(ct);

    // private FluentValidator<TDto> CreateUpsertValidator<TDto>(TDto dto)
    //     where TDto : Upsert
    // {
    //     var validator = new FluentValidator<TDto>(dto, cfg =>
    //     {
    //         cfg.RuleFor(x => x.Name)
    //             .NotEmpty()
    //             .WithErrorCode(ErrorCodes.Required)
    //             ;
    //     });

    //     return validator;
    // }

    // private FluentValidator<Customer> CreateDeleteValidator(Customer entity)
    // {
    //     return new FluentValidator<Customer>(entity, cfg =>
    //     {
    //         cfg.RuleFor(x => x.Id).RelatedEntitiesMustNotExistAsync(projectRepository, nameof(Project.CustomerId));
    //     });
    // }

    private FluentValidator<TDto> CreateUpsertValidator<TDto>(TDto requestDto) where TDto : Upsert
        => new(requestDto, cfg => cfg.RuleFor(x => x.Name).NotEmpty().WithErrorCode(ErrorCodes.Required));

    private FluentValidator<Customer> CreateDeleteValidator(Customer entity)
        => new(entity, cfg => cfg.RuleFor(x => x.Id).RelatedEntitiesMustNotExistAsync(projectRepository, nameof(Project.CustomerId)));
}
