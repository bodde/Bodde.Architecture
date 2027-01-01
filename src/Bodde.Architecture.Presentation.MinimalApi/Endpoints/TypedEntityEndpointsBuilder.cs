using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Common.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;
using Bodde.Architecture.Domain.Services;
using Microsoft.Extensions.Logging;
using Bodde.Architecture.Domain.Exceptions;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Presentation.MinimalApi.Endpoints;

public class TypedEntityEndpointsBuilder<TEntity, TKey>(IEndpointRouteBuilder routeBuilder)
            where TEntity : class, IEntity<TKey>
            where TKey : notnull, IEquatable<TKey>
{
#pragma warning disable RDG011 // Type parameters not supported

    public TypedEntityEndpointsBuilder<TEntity, TKey> AddGetMany<TResultDto>()
    {
        var endpointUrl = GetManyEndpointUrl();
        var endpointName = GetManyEndpointName();
        routeBuilder
            .MapGet(endpointUrl, CreateHandleGetMany<TResultDto>())
            .WithName(endpointName)
            .WithTags(typeof(TEntity).Name.Pluralize())
            .Produces<QueryResult<TResultDto>>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest);

        return this;
    }

    public TypedEntityEndpointsBuilder<TEntity, TKey> AddGet<TResultDto>()
    {
        var endpointUrl = GetEndpointUrl();
        var endpointName = GetEndpointName();

        routeBuilder
            .MapGet(endpointUrl, CreateHandleGet<TResultDto>())
            .WithName(endpointName)
            .WithTags(typeof(TEntity).Name.Pluralize())
            .Produces<TResultDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            ;

        return this;
    }

    public TypedEntityEndpointsBuilder<TEntity, TKey> AddPost<TRequestDto, TResultDto>(string? operationName = null)
        where TResultDto : IResourceDto<TKey>
    {
        var endpointUrl = PostEndpointUrl(operationName);
        var endpointName = PostEndpointName(operationName);
        routeBuilder
            .MapPost(endpointUrl, CreateHandlePost<TRequestDto, TResultDto>(operationName))
            .WithName(endpointName)
            .WithTags(typeof(TEntity).Name.Pluralize())
            .Produces<TResultDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            ;

        return this;
    }

    public TypedEntityEndpointsBuilder<TEntity, TKey> AddPut<TRequestDto, TResultDto>(string? operationName = null)
    {
        var endpoint = PutEndpointUrl(operationName);
        var putEndpointName = PutEndpointName(operationName);
        routeBuilder
            .MapPut(endpoint, CreateHandlePut<TRequestDto, TResultDto>(operationName))
            .WithName(putEndpointName)
            .WithTags(typeof(TEntity).Name.Pluralize())
            .Produces<TResultDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            ;

        return this;
    }

    public TypedEntityEndpointsBuilder<TEntity, TKey> AddDelete()
    {
            var endpoint = DeleteEndpointUrl();
            var deleteEndpointName = DeleteEndpointName();
            routeBuilder
                .MapDelete(endpoint, CreateHandleDelete())
                .WithName(deleteEndpointName)
                .WithTags(typeof(TEntity).Name.Pluralize())
                .Produces(StatusCodes.Status204NoContent)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status400BadRequest)
                ;

            return this;
    }

#pragma warning restore RDG011 // Type parameters not supported

    private string GetManyEndpointUrl() => "/";
    private string GetManyEndpointName() => $"GetMany{typeof(TEntity).Name.Pluralize()}";

    private string GetEndpointUrl() => "/{id}";
    private string GetEndpointName() => $"Get{typeof(TEntity).Name}";

    private string PostEndpointUrl(string? operationName) => $"/{operationName?.Hyphenize()}";
    private string PostEndpointName(string? operationName) => $"Post{operationName?.Dehyphenize()?.Capitalize()}{typeof(TEntity).Name}";

    private string PutEndpointUrl(string? operationName) => $"/{{id}}/{operationName?.Hyphenize()}";
    private string PutEndpointName(string? operationName) => $"Put{operationName?.Dehyphenize()?.Capitalize()}{typeof(TEntity).Name}";

    private string DeleteEndpointUrl() => "/{id}";
    private string DeleteEndpointName() => $"Delete{typeof(TEntity).Name}";

    private Delegate CreateHandleGetMany<TDto>() => async (
        [AsParameters] QueryCriteria queryCriteriaParameters,
        IGetManyService<TEntity, TKey, TDto> getManyService,
        CancellationToken ct
    ) =>
    {
        var result = await getManyService.ExecuteAsync(queryCriteriaParameters, ct);
        return Results.Ok(result);
    };

    private Delegate CreateHandleGet<TDto>() => async (
        string id,
        IGetService<TEntity, TKey, TDto> getService,
        ILoggerFactory loggerFactory,
        CancellationToken ct
    ) =>
    {        
        var logger = loggerFactory.CreateLogger(GetEndpointName());
        try
        {
            var key = ConvertToKeyTypeOrThrow(id);

            var result = await getService.ExecuteAsync(key, ct);
            return Results.Ok(result);
        }
        catch (NotFoundException<TEntity, TKey> ex)
        {
            return HandleError(logger, ex);
        }
        catch (ValidationException ex)
        {
            return HandleError(logger, ex);
        }
    };

    private Delegate CreateHandlePost<TRequestDto, TResultDto>(string? operationName = null) where TResultDto : IResourceDto<TKey> => async (
        TRequestDto request,
        IPostService<TEntity, TKey, TRequestDto, TResultDto> postService,
        ILoggerFactory loggerFactory,
        CancellationToken ct
     ) =>
    {
        var logger = loggerFactory.CreateLogger(PostEndpointName(operationName));

        try
        {
            var result = await postService.ExecuteAsync(request, ct);
            return Results.CreatedAtRoute<TResultDto>(GetEndpointName(), new { id = result.Id }, result);
        }
        catch (ValidationException ex)
        {
            return HandleError(logger, ex);
        }
    };

    private Delegate CreateHandlePut<TRequestDto, TResultDto>(string? operationName = null) => async (
        string id,
        TRequestDto request,
        IPutService<TEntity, TKey, TRequestDto, TResultDto> putService,
        ILoggerFactory loggerFactory,
        CancellationToken ct
    ) =>
    {
        var logger = loggerFactory.CreateLogger(PutEndpointName(operationName));

        try
        {
            var key = ConvertToKeyTypeOrThrow(id);

            var putRequest = new PutRequest<TKey, TRequestDto>(key, request);

            var result = await putService.ExecuteAsync(putRequest, ct);

            return Results.Ok(result);
        }
        catch (NotFoundException<TEntity, TKey> ex)
        {
            return HandleError(logger, ex);
        }
        catch (ValidationException ex)
        {
            return HandleError(logger, ex);
        }
    };  

    private Delegate CreateHandleDelete() => async (
        string id,
        IDeleteService<TEntity, TKey> deleteService,
        ILoggerFactory loggerFactory
    ) =>
    {
        var logger = loggerFactory.CreateLogger(DeleteEndpointName());

        try
        {
            var key = ConvertToKeyTypeOrThrow(id);

            await deleteService.ExecuteAsync(key);

            return Results.NoContent();
        }
        catch (NotFoundException<TEntity, TKey> ex)
        {
            return HandleError(logger, ex);
        }
        catch (ValidationException ex)
        {
            return HandleError(logger, ex);
        }
    };

    private static IResult HandleError(ILogger logger, ValidationException ex)
    {
        logger.LogWarning("Validation failed: {Message}", ex.Message);

        var validationErrors = CreateValidationErrors(ex);

        return Results.ValidationProblem(
            validationErrors,
            title: "Validation Failed",
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest
            );
    }

    private static IResult HandleError(ILogger logger, NotFoundException<TEntity, TKey> ex)
    {
        logger.LogWarning("Entity not found: {Message}", ex.Message);

        return Results.Problem(ex.Message, statusCode: StatusCodes.Status404NotFound);
    }

    private TKey ConvertToKeyTypeOrThrow(string id)
    {
        try
        {
            return id.ConvertTo<TKey>();
        }
        catch (FormatException ex)
        {
            var validationResult = new ValidationResult
            {
                Errors =
                [
                    new ValidationError(
                            ValidationErrorCodes.InvalidFormat,
                            ex.Message,
                            [nameof(id)]
                        )
                ]
            };
            throw new ValidationException(validationResult);
        }
    }

    private static Dictionary<string, string[]> CreateValidationErrors(ValidationException ex)
    {
        return ex.Errors
                .SelectMany(e => e.Errors)
                .SelectMany(e => e.PropertyNames.Select(pn => new { PropertyName = pn, ErrorMessage = e.ToString() }))
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );
    }
}
