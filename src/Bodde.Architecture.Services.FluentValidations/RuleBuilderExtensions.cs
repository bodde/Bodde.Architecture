using System.Linq.Expressions;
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

        public IRuleBuilderOptionsConditions<T, TProperty> DependentEntitiesMustNotExistAsync<TEntity, TKey>(
                IRepositoryService<TEntity, TKey> repositoryService,
                string foreignKeyName
            )
            where TEntity : class, IEntity<TKey>
            where TKey : notnull, IEquatable<TKey> => ruleBuilder
                .CustomAsync(RelatedEntitiesMustNotExistValidationRule<T, TProperty, TEntity, TKey>(repositoryService, foreignKeyName));

        public IRuleBuilderOptionsConditions<T, TProperty> EnsureValueUniqueAsync<TEntity, TKey>(
                IRepositoryService<TEntity, TKey> repositoryService,
                Expression<Func<TEntity, TProperty>> propertyExpression,
                TKey? exceptEntityWithKey = null
            )
            where TEntity : class, IEntity<TKey>
            where TKey : struct, IEquatable<TKey> => ruleBuilder
                .CustomAsync(CreateEnsureValueUniqueValidationRule<T, TProperty, TEntity, TKey>(repositoryService, GetPropertyName(propertyExpression), exceptEntityWithKey));
    }

    private static string GetPropertyName<T, TProperty>(Expression<Func<T, TProperty>> propertyExpression)
        => propertyExpression.Body is MemberExpression memberExpression
            ? memberExpression.Member.Name
            : throw new ArgumentException("Invalid property expression", nameof(propertyExpression));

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

            var propertyValueForCriteria = GetPropertyValueForCriteria(propertyValue);
            var queryCriteria = new QueryCriteria(Filter: $"{foreignKeyName} eq {propertyValueForCriteria}");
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

    private static Func<TProperty, ValidationContext<T>, CancellationToken, Task> CreateEnsureValueUniqueValidationRule<T, TProperty, TEntity, TKey>(
        IRepositoryService<TEntity, TKey> repositoryService, string entityPropertyName, TKey? exceptEntityWithKey = null)
        where TEntity : class, IEntity<TKey>
        where TKey: struct, IEquatable<TKey>
        => async (propertyValue, ctx, ct) =>
        {
            ArgumentNullException.ThrowIfNull(repositoryService);

            var propertyValueForCriteria = GetPropertyValueForCriteria(propertyValue);
            var filter = exceptEntityWithKey.HasValue 
                ? $"{entityPropertyName} eq {propertyValueForCriteria} and Id ne {exceptEntityWithKey.Value}"
                : $"{entityPropertyName} eq {propertyValueForCriteria}";
                
            var queryCriteria = new QueryCriteria(filter);
            var entitiesExist = await repositoryService.ExistManyAsync(queryCriteria, ct);

            if(entitiesExist)
            {
                var failure = new ValidationFailure
                {
                    PropertyName = ctx.PropertyPath,
                    ErrorCode = ValidationErrorCodes.InvalidValue,
                    ErrorMessage = $"{typeof(TEntity).Name} with {entityPropertyName} {propertyValueForCriteria} already exists and prevent the requested operation."
                };

                ctx.AddFailure(failure);       
            }
        };

    private static string GetPropertyValueForCriteria<TProperty>(TProperty propertyValue)
    {
        if(propertyValue is null)
        {
            return "null";
        }

        if(propertyValue is string propertyValueString)
        {
            return propertyValueString.SingleQuote();
        }

        return propertyValue.ToString() ?? "null";;
    }
}
