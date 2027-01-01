using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;
using Bodde.Common.Extensions;
using FluentValidation;
using FluentValidation.Results;

namespace Bodde.Architecture.Services.FluentValidations;

public static class RuleBuilderExtensions
{
    extension<T, TProperty>(IRuleBuilder<T, TProperty> ruleBuilder)
    {
        public IRuleBuilderOptionsConditions<T, TProperty> EntityMustExistAsync<TEntity, TKey>(
                IRepositoryService<TEntity, TKey> repositoryService
            )
            where TEntity : class, IEntity<TKey>
            where TKey : notnull, IEquatable<TKey> => ruleBuilder
                .CustomAsync(CreateEntityMustExistsValidationRule<T, TProperty, TEntity, TKey>(repositoryService));

        public IRuleBuilderOptionsConditions<T, TProperty> RelatedEntitiesMustNotExistAsync<TEntity, TKey>(
                IRepositoryService<TEntity, TKey> repositoryService,
                string foreignKeyName
            )
            where TEntity : class, IEntity<TKey>
            where TKey : notnull, IEquatable<TKey> => ruleBuilder
                .CustomAsync(RelatedEntitiesMustNotExistValidationRule<T, TProperty, TEntity, TKey>(repositoryService, foreignKeyName));
    }

    private static Func<TProperty, ValidationContext<T>, CancellationToken, Task> CreateEntityMustExistsValidationRule<T, TProperty, TEntity, TKey>(
        IRepositoryService<TEntity, TKey> repositoryService
        )
        where TEntity : class, IEntity<TKey>
        where TKey: notnull, IEquatable<TKey>
        => async (propertyValue, ctx, ct) =>
        {
            ArgumentNullException.ThrowIfNull(repositoryService);

            var propertyValueString = propertyValue?.ToString();

            var entityExists = propertyValueString != null 
                && await repositoryService.ExistsAsync(propertyValueString.ConvertTo<TKey>(), ct);

            if(!entityExists)
            {
                var failure = new ValidationFailure
                {
                    PropertyName = ctx.PropertyPath,
                    ErrorCode = ValidationErrorCodes.RelatedResourceNotFound,
                    ErrorMessage = $"{typeof(TEntity).Name} with key {propertyValueString ?? "<null>"} does not exists"
                };

                ctx.AddFailure(failure);       
            }
        };


    private static Func<TProperty, ValidationContext<T>, CancellationToken, Task> RelatedEntitiesMustNotExistValidationRule<T, TProperty, TEntity, TKey>(
        IRepositoryService<TEntity, TKey> repositoryService, string foreignKeyName)
        where TEntity : class, IEntity<TKey>
        where TKey: notnull, IEquatable<TKey>
        => async (propertyValue, ctx, ct) =>
        {
            ArgumentNullException.ThrowIfNull(repositoryService);

            var queryCriteria = new QueryCriteria(Filter: $"{foreignKeyName} eq {propertyValue}");
            var entitiesExist = await repositoryService.ExistManyAsync(queryCriteria, ct);

            if(entitiesExist)
            {
                var failure = new ValidationFailure
                {
                    PropertyName = ctx.PropertyPath,
                    ErrorCode = ValidationErrorCodes.RelatedResourcesExist,
                    ErrorMessage = $"{typeof(TEntity).Name.Pluralize()} related to {typeof(T).Name} exist and prevent the requested operation."
                };

                ctx.AddFailure(failure);       
            }
        };
}
