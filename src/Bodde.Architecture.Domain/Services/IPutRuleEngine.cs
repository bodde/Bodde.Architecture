using System;
using Bodde.Architecture.Domain.Models;

namespace Bodde.Architecture.Domain.Services;

public interface IPutRuleEngine<TRequestDto, TEntity> 
    : IAsyncService<PutRuleContext<TRequestDto ,TEntity>, TEntity>
{
}
