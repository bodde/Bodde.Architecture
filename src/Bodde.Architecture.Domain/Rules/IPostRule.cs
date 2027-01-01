using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Domain.Rules;

public interface IPostRule<TRequestDto, TEntity> 
    : IAsyncService<(TRequestDto request, TEntity entity), TEntity>
    , IRule
{
}
