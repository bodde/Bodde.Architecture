namespace Bodde.Architecture.Domain.Services;

public interface IPostRule<TRequestDto, TEntity> 
    : IAsyncService<(TRequestDto request, TEntity entity), TEntity>
    , IRule
{
}
