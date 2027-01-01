using System;
using Bodde.Architecture.Domain.Rules;

namespace Bodde.Architecture.Domain.Services;

public interface IPutRuleEngine<TRequestDto, TEntity> 
    : IAsyncService<PutRuleContext<TRequestDto ,TEntity>, TEntity>
{
}
