using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Application.Services;

public class PostRuleEngine<TRequestDto, TEntity>(IEnumerable<IPostRule<TRequestDto, TEntity>> rules) 
    : IPostRuleEngine<TRequestDto, TEntity>
{
    public async Task<TEntity> ExecuteAsync((TRequestDto request, TEntity entity) request, CancellationToken ct = default)
    {        
        foreach (var rule in rules)
        {
            // TODO logging and try/catch could be added here
            
            request.entity = await rule.ExecuteAsync(request, ct).ConfigureAwait(false);
        }

        return request.entity;
    }
}
