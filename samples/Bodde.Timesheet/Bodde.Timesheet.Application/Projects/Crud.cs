using Bodde.Architecture.Application.Extensions;
using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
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


public class Crud(IRepositoryService<Entry, long> entryRepository) : 
    IPostValidator<Create>, 
    IPutValidator<Update, Project>,
    IDeleteValidator<Project>
{
    public Task<ValidationResult> ValidatePostAsync(Create requestDto, CancellationToken ct = default)
    {
        var validator = CreateUpsertValidator<Create>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Project entity, CancellationToken ct = default)
    {        
        var validator = CreateUpsertValidator<Update>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    public async Task<ValidationResult> ValidateDeleteAsync(Project entity, CancellationToken ct = default)
    {
        var validationResult = new ValidationResult();

        var projectEntriesCriteria = CreateProjectEntriesCriteria(entity);
        var projectEntries = await entryRepository.GetManyAsync(projectEntriesCriteria);

        if (projectEntries.Count() > 0)
        {
            validationResult.Errors.Add(new ValidationErrorRelatedResourcesExist<long>(
                nameof(Entry),
                projectEntries.GetKeys()
            ));
        }

        return validationResult;
    }

    private FluentValidator<TDto> CreateUpsertValidator<TDto>() where TDto : Upsert
    {
        var validator = new FluentValidator<TDto>(cfg =>
        {
            cfg.RuleFor(x => x.Name).NotEmpty().WithErrorCode(ErrorCodes.Required);
            cfg.RuleFor(x => x.CustomerId).NotNull().WithErrorCode(ErrorCodes.Required);
        });

        return validator;
    }

    private static QueryCriteria CreateProjectEntriesCriteria(Project entity)
    {
        return new QueryCriteria(Filter: $"{nameof(Entry.ProjectId)} eq {entity.Id}");
    }
}
