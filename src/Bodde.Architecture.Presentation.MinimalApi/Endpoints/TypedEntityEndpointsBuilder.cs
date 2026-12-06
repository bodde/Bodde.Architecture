using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Common.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Presentation.MinimalApi.Endpoints;

public class TypedEntityEndpointsBuilder<TEntity, TKey>(IEndpointRouteBuilder routeBuilder)
            where TEntity : class, IEntity<TKey>
            where TKey : notnull, IEquatable<TKey>
    {
        public TypedEntityEndpointsBuilder<TEntity, TKey> AddGetMany<TResultDto>()
        {            
            var endpointName = GetManyEndpointName();
#pragma warning disable RDG011 // Type parameters not supported
        routeBuilder
                .MapGet("/", (
                    [AsParameters]QueryCriteria queryCriteriaParameters, 
                    [FromServices]IGetManyService<TEntity, TKey, TResultDto> getManyService
                    ) => HandleGetMany(getManyService, queryCriteriaParameters))
#pragma warning restore RDG011 // Type parameters not supported
                .WithName(endpointName)
                .WithTags(typeof(TEntity).Name.Pluralize())
                .Produces<QueryResult<TResultDto>>(StatusCodes.Status200OK)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        return this;
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddGet<TResultDto>()
        {
            return this;
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddPost<TRequestDto, TResultDto>(string? operationName = null)
            where TResultDto : IResourceDto<TKey>
        {
            return this;
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddPut<TRequestDto, TResultDto>(string? operationName = null)
        {
            return this;
        }

        public TypedEntityEndpointsBuilder<TEntity, TKey> AddDelete()
        {
            return this;
        }

        private string GetManyEndpointName() => $"GetMany{typeof(TEntity).Name.Pluralize()}";

        private async Task<IResult> HandleGetMany<TDto>(
            IGetManyService<TEntity, TKey, TDto> getManyService,
            QueryCriteria queryCriteriaParameters
            )
        {
            var result = await getManyService.ExecuteAsync(queryCriteriaParameters);
            return Results.Ok(result);
        }
    }
