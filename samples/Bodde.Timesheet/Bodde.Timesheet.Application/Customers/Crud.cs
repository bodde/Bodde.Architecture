using Bodde.Architecture.Application.Extensions;
using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Services;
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
    {
        var validator = CreateUpsertValidator<Create>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    public Task<ValidationResult> ValidatePutAsync(Update requestDto, Customer entity,  CancellationToken ct = default)
    {        
        var validator = CreateUpsertValidator<Update>();
        
        return Task.FromResult(validator.Validate(requestDto));
    }

    public async Task<ValidationResult> ValidateDeleteAsync(Customer entity, CancellationToken ct = default)
    {
        var validationResult = new ValidationResult();

        var projectsWithCustomerCriteria = CreateCustomerProjectsCriteria(entity);
        var customerProjects = await projectRepository.GetManyAsync(projectsWithCustomerCriteria);

        if (customerProjects.Count() > 0)
        {
            validationResult.Errors.Add(new ValidationErrorRelatedResourcesExist<long>(
                nameof(Project),
                customerProjects.GetKeys()
            ));
        }

        return validationResult;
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

    private static QueryCriteria CreateCustomerProjectsCriteria(Customer entity)
    {
        return new QueryCriteria(Filter: $"{nameof(Project.CustomerId)} eq {entity.Id}");
    }
}
