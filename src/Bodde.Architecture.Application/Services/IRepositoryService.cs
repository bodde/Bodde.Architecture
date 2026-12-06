using System;
using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;

namespace Bodde.Architecture.Application.Services;

public interface IRepositoryService<TEntity, TKey> 
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    Task<TEntity[]> GetManyAsync(QueryCriteria? queryCriteria = null, bool trackEntities = true, CancellationToken ct = default);
    Task<QueryResult<TProjected>> GetManyAsync<TProjected>(QueryCriteria? queryCriteria = null, CancellationToken ct = default);
}
