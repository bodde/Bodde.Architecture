using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Microsoft.AspNetCore.Routing;

public class TypedEntityEndpointsBuilder<TEntity, TKey>(IEndpointRouteBuilder routeBuilder)
            where TEntity : class, IEntity<TKey>
            where TKey : notnull, IEquatable<TKey>
    {
        public TypedEntityEndpointsBuilder<TEntity, TKey> AddGetMany<TResultDto>()
        {
            throw new NotImplementedException();
        }
        public TypedEntityEndpointsBuilder<TEntity, TKey> AddGet<TResultDto>()
        {
            throw new NotImplementedException();
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddPost<TRequestDto, TResultDto>(string? operationName = null)
            where TResultDto : IResourceDto<TKey>
        {
            throw new NotImplementedException();
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddPut<TRequestDto, TResultDto>(string? operationName = null)
        {
            throw new NotImplementedException();
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddDelete()
        {
            throw new NotImplementedException();
        }
    }
