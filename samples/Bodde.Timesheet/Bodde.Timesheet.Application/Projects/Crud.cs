using System.Security.Principal;
using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Services.FluentValidations;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Projects;

public record ListItem: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required long CustomerId { get; set; }

    public required string CustomerName { get; set; }
}

public record Detail: IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required Customers.Resource Customer { get; set;  }
}

public abstract record Upsert
{
    public string? Name { get; set; }

    public long? CustomerId { get; set; }
}

public record Create : Upsert {}
public record Update : Upsert {}


public class Crud(
    IRepositoryService<Customer, long> customerRepository,
    IRepositoryService<Entry, long> entryRepository
    ) 
    : IPostValidator<Create>
    , IPutValidator<Update, Project>
    , IDeleteValidator<Project>
{
    public Task<ValidationResult> ValidatePostAsync(Create requestDto, CancellationToken ct = default)
        => CreateUpsertValidator(requestDto).ValidateAsync(ct);

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Project entity, CancellationToken ct = default)
        => CreateUpsertValidator(requestDto).ValidateAsync(ct);

    public Task<ValidationResult> ValidateDeleteAsync(Project entity, CancellationToken ct = default)
        => CreateDeleteValidator(entity).ValidateAsync(ct);


    private FluentValidator<TDto> CreateUpsertValidator<TDto>(TDto requestDto) where TDto : Upsert
    {
        var validator = new FluentValidator<TDto>(requestDto, cfg =>
        {
            cfg.RuleFor(x => x.Name).NotEmpty().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.CustomerId).NotNull().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.CustomerId).EntityMustExistAsync(customerRepository);
        });

        return validator;
    }

    private FluentValidator<Project> CreateDeleteValidator(Project entity)
    {
        return new FluentValidator<Project>(entity, cfg =>
        {
            cfg.RuleFor(x => x.Id).RelatedEntitiesMustNotExistAsync(entryRepository, nameof(Entry.ProjectId));
        });
    }
}
