using System;
using Bodde.Architecture.Domain.Entities;

namespace Bodde.Architecture.Domain.Exceptions;

public class NotFoundException<TEntity, TKey>(TKey key)
    : ApplicationException($"The entity '{typeof(TEntity).Name}' with key '{key}' was not found.")
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
}
