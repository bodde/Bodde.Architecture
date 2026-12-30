using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;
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
            where TKey : notnull, IEquatable<TKey>
            => ruleBuilder
                .CustomAsync(CreateEntityExistsValidationRule<T, TProperty, TEntity, TKey>(repositoryService));
    }

    private static Func<TProperty, ValidationContext<T>, CancellationToken, Task> CreateEntityExistsValidationRule<T, TProperty, TEntity, TKey>(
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
                    ErrorCode = ErrorCodes.RelatedResourceNotFound,
                    ErrorMessage = $"{typeof(TEntity).Name} with key {propertyValueString ?? "<null>"} does not exists"
                };

                ctx.AddFailure(failure);       
            }
        };
}
