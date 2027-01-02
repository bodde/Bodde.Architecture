using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;
using Bodde.Architecture.Services.FluentValidations;
using Bodde.Timesheet.Domain.Entities;
using FluentValidation;

namespace Bodde.Timesheet.Application.Projects;

public record ListItem : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required long CustomerId { get; set; }

    public required string CustomerName { get; set; }
}

public record Detail : IResourceDto<long>
{
    public long Id { get; set; }

    public required string Name { get; set; }

    public required Customers.Resource Customer { get; set; }
}

public abstract record Upsert
{
    public string? Name { get; set; }

    public long? CustomerId { get; set; }
}

public record Create : Upsert { }
public record Update : Upsert { }


public class Crud(
    IRepositoryService<Customer, long> customerRepository,
    IRepositoryService<Project, long> projectRepository,
    IRepositoryService<Entry, long> entryRepository
    )
    : IPostValidator<Create>
    , IPutValidator<Update, Project>
    , IDeleteValidator<Project>
{
    public Task<ValidationResult> ValidatePostAsync(Create requestDto, CancellationToken ct = default)
        => CreateUpsertValidator(requestDto).ValidateAsync(ct);

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Project entity, CancellationToken ct = default)
        => CreateUpsertValidator(requestDto, entityId: entity.Id).ValidateAsync(ct);

    public Task<ValidationResult> ValidateDeleteAsync(Project entity, CancellationToken ct = default)
        => CreateDeleteValidator(entity).ValidateAsync(ct);

    private FluentValidator<TDto> CreateUpsertValidator<TDto>(TDto requestDto, long? entityId = null) where TDto : Upsert
        => new(requestDto, cfg =>
        {
            cfg.RuleFor(dto => dto.Name).NotEmpty().WithErrorCode(ValidationErrorCodes.Required);
            cfg.RuleFor(dto => dto.CustomerId).NotNull().WithErrorCode(ValidationErrorCodes.Required);
            cfg.RuleFor(dto => dto.CustomerId).EntityMustExistAsync(customerRepository);
            cfg.RuleFor(dto => dto.Name).EntityWithValuesMustBeUniqueAsync(
                projectRepository, 
                entity => entity.Name, 
                otherExpressions: [(entity => entity.CustomerId, dto => dto.CustomerId!)],
                exceptEntityWithKey: entityId);
        });

    private FluentValidator<Project> CreateDeleteValidator(Project entity)
        => new(entity, cfg =>
        {
            cfg.RuleFor(dto => dto.Id).DependentEntitiesMustNotExistAsync(entryRepository, nameof(Entry.ProjectId));
        });
}
