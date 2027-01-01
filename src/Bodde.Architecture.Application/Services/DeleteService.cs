using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Services;

public class DeleteService<TEntity, TKey>(
    IRepositoryService<TEntity, TKey> repositoryService,
    IDeleteValidationEngine<TEntity> validationEngine,
    IDeleteRuleEngine<TEntity> ruleEngine
    )
    : IDeleteService<TEntity,TKey>
        where TEntity : class, IEntity<TKey>
        where TKey : notnull, IEquatable<TKey>
{
    public async Task ExecuteAsync(TKey key, CancellationToken ct = default)
    {
        var entity = await repositoryService.GetOrThrowAsync(key, trackEntity: true, ct);

        await validationEngine.ValidateOrThrowAsync(entity, ct);    
        entity = await ruleEngine.ExecuteAsync(entity, ct);
        
        await repositoryService.DeleteAsync(entity, ct);
    }
}
