using Bodde.Architecture.Domain.Entities;
using Bodde.Common.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Bodde.Architecture.Presentation.MinimalApi.Endpoints;

public class EntityEndpointsBuilder(IEndpointRouteBuilder routeBuilder)
{
    public TypedEntityEndpointsBuilder<TEntity, TKey> ForEntity<TEntity, TKey>(string? groupName = null)
        where TEntity : class, IEntity<TKey>
        where TKey : notnull, IEquatable<TKey>
    {
        groupName ??= typeof(TEntity).Name.Pluralize().Hyphenize();
        var group = routeBuilder.MapGroup($"/{groupName}");

        return new TypedEntityEndpointsBuilder<TEntity, TKey>(group);
    }
}