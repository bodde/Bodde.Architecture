using System;
using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IPutRule<TRequestDto, TEntity> 
    : IAsyncService<PutRuleContext<TRequestDto ,TEntity>, TEntity>
    , IRule
{
}
