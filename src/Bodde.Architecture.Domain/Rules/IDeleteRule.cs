using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Domain.Rules;

public interface IDeleteRule<TEntity> 
    : IAsyncService<TEntity, TEntity>
    , IRule
{
}
