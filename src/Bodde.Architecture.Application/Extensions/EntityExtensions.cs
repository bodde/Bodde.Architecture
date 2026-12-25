using Bodde.Architecture.Domain.Entities;

namespace Bodde.Architecture.Application.Extensions;

public static class EntityExtensions
{
    extension<TEntity, TKey>(IEnumerable<TEntity> entites)
        where TEntity : IEntity<TKey>
        where TKey : notnull, IEquatable<TKey>
    {
        public TKey[] GetKeys()
        {
            return entites.Select(e => e.Id).ToArray();
        }
    }

    extension<TEntity>(IEnumerable<TEntity> entites)
        where TEntity : IEntity<long>
    {
        public long[] GetKeys() => entites.GetKeys<TEntity, long>();
    }
}
