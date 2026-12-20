using Bodde.Architecture.Domain.Entities;

namespace Bodde.Architecture.Domain.Services;

public interface IGetService<TEntity, TKey, TDto> 
    : IAsyncService<TKey, TDto>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
}