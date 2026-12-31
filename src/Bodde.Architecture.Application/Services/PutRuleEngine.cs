using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Application.Services;

public class PutRuleEngine<TRequestDto, TEntity>(IEnumerable<IPutRule<TRequestDto, TEntity>> rules) 
    : IPutRuleEngine<TRequestDto, TEntity>
{
    public async Task<TEntity> ExecuteAsync(PutRuleContext<TRequestDto, TEntity> request, CancellationToken ct = default)
    {
        var updatedEntity = request.UpdatedEntity;

        foreach (var rule in rules)
        {
            // TODO logging and try/catch could be added here
            
            var context = new PutRuleContext<TRequestDto, TEntity>(
                request.OriginalEntity,
                request.Request,
                updatedEntity);

            updatedEntity = await rule.ExecuteAsync(context, ct);
        }

        return updatedEntity;
    }
}
