using System;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Application.Services;

public class DeleteRuleEngine<TEntity>(IEnumerable<IDeleteRule<TEntity>> rules) 
    : IDeleteRuleEngine<TEntity>
{
    public async Task<TEntity> ExecuteAsync(TEntity entity, CancellationToken ct = default)
    {        
        foreach (var rule in rules)
        {
            // TODO logging and try/catch could be added here
            
            entity = await rule.ExecuteAsync(entity, ct);
        }

        return entity;
    }
}
