using Bodde.Architecture.Domain.Models;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Domain.Rules;

public interface IPutRule<TRequestDto, TEntity> 
    : IAsyncService<PutRuleContext<TRequestDto ,TEntity>, TEntity>
    , IRule
{
}
