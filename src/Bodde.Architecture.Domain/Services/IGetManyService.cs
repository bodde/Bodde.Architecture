using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;

namespace Bodde.Architecture.Domain.Services;

public interface IGetManyService<TEntity, TKey, TDto> 
    : IAsyncService<QueryCriteria?, QueryResult<TDto>>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
}