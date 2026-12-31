using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;

namespace Bodde.Architecture.Domain.Services;

public interface IRepositoryService<TEntity, TKey> 
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    Task<TEntity[]> GetManyAsync(QueryCriteria? criteria = null, bool trackEntities = true, CancellationToken ct = default);
    Task<QueryResult<TProjected>> GetManyAsync<TProjected>(QueryCriteria? criteria = null, CancellationToken ct = default);
    
    Task<TEntity?> GetOrDefaultAsync(TKey key, bool trackEntity = true, CancellationToken ct = default);
    Task<TEntity> GetOrThrowAsync(TKey key, bool trackEntity = true, CancellationToken ct = default);

    Task<bool> ExistsAsync(TKey key, CancellationToken ct = default);
    Task<bool> ExistManyAsync(QueryCriteria? queryCriteria = null, CancellationToken ct = default);

    Task<TProjected?> GetOrDefaultAsync<TProjected>(TKey key, CancellationToken ct = default);
    Task<TProjected> GetOrThrowAsync<TProjected>(TKey key, CancellationToken ct = default);

    Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default);
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default);
    Task DeleteAsync(TEntity entity, CancellationToken ct = default);
}
