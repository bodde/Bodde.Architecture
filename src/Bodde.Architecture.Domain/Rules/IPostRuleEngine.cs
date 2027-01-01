using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Domain.Rules;

public interface IPostRuleEngine<TRequestDto, TEntity> 
    : IAsyncService<(TRequestDto request, TEntity entity), TEntity>
{
}
