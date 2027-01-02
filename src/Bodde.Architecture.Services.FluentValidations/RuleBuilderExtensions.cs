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

        public IRuleBuilderOptionsConditions<T, TProperty> EntityWithValuesMustBeUniqueAsync<TEntity, TKey>(
                IRepositoryService<TEntity, TKey> repositoryService,
                Expression<Func<TEntity, TProperty>> propertyExpression,
                (Expression<Func<TEntity, object>> entityExpression, Expression<Func<T, object>> validatingExpression)[]? otherExpressions = null,
                TKey? exceptEntityWithKey = null
            )
            where TEntity : class, IEntity<TKey>
            where TKey : struct, IEquatable<TKey> => ruleBuilder
                .CustomAsync(CreateEnsureValueUniqueValidationRule(repositoryService, propertyExpression, otherExpressions, exceptEntityWithKey));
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
        IRepositoryService<TEntity, TKey> repositoryService,                 
        Expression<Func<TEntity, TProperty>> propertyExpression,
        (Expression<Func<TEntity, object>> entityExpression, Expression<Func<T, object>> validatingExpression)[]? otherExpressions = null, 
        TKey? exceptEntityWithKey = null)
        where TEntity : class, IEntity<TKey>
        where TKey: struct, IEquatable<TKey>
        => async (propertyValue, ctx, ct) =>
        {
            ArgumentNullException.ThrowIfNull(repositoryService);

            List<(string name, string value)> conditions = [];

            conditions.Add(new (GetPropertyName(propertyExpression), GetPropertyValueForCriteria(propertyValue)));

            if(otherExpressions is not null)
            {
                foreach(var (entityExpression, validatingExpression) in otherExpressions)
                {
                    var entityPropertyNameOther = GetPropertyName(entityExpression);
                    var validatingPropertyValueForCriteria = GetPropertyValueForCriteria(ctx.InstanceToValidate, validatingExpression);

                    conditions.Add(new (entityPropertyNameOther, validatingPropertyValueForCriteria));
                }       
            }

            var conditionsForCriteria = string.Join(" and ", conditions.Select(c => $"{c.name} eq {c.value}"));

            var filter = exceptEntityWithKey is not null 
                ? $"{conditionsForCriteria} and Id ne {exceptEntityWithKey}"
                : conditionsForCriteria;
              
            var queryCriteria = new QueryCriteria(filter);
            var entitiesExist = await repositoryService.ExistManyAsync(queryCriteria, ct);

            if(entitiesExist)
            {
                var conditionsForErrorMessage = conditions.Count == 1 
                    ? $"{conditions[0].name}: {conditions[0].value}" 
                    : conditions.ToCsv(c => $"{c.name}: {c.value}", ", ").Parenthesize();

                var failure = new ValidationFailure
                {
                    PropertyName = ctx.PropertyPath,
                    ErrorCode = ValidationErrorCodes.InvalidValue,
                    ErrorMessage = $"{typeof(TEntity).Name} with {conditionsForErrorMessage} already exists and prevent the requested operation."
                };

                ctx.AddFailure(failure);       
            }
        };

    private static string GetPropertyName<T, TProperty>(Expression<Func<T, TProperty>> propertyExpression)
    {
        if(propertyExpression.Body is MemberExpression memberExpression)
        {
            return memberExpression.Member.Name;
        }

        if(propertyExpression.Body is UnaryExpression unaryExpression && unaryExpression.Operand is MemberExpression memberOperand)
        {
            return memberOperand.Member.Name;
        }

        throw new ArgumentException("Invalid property expression", nameof(propertyExpression));
    }

    private static string GetPropertyValueForCriteria<T>(T instanceToValidate, Expression<Func<T, object>> validatingExpression)
    {
        var compiledExpression = validatingExpression.Compile();
        var propertyValue = compiledExpression(instanceToValidate);

        return GetPropertyValueForCriteria(propertyValue);
    }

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
