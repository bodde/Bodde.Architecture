namespace Bodde.Architecture.Domain.Services;

public interface IPostRuleEngine<TRequestDto, TEntity> 
    : IAsyncService<(TRequestDto request, TEntity entity), TEntity>
{
}
