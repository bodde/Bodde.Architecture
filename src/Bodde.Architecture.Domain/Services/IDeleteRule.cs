namespace Bodde.Architecture.Domain.Services;

public interface IDeleteRule<TEntity> 
    : IAsyncService<TEntity, TEntity>
    , IRule
{
}
