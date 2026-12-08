using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Bodde.Architecture.Application.Services;

internal class GetManyService<TEntity, TKey, TDto>(
    IRepositoryService<TEntity, TKey> repositoryService,
    ILogger<GetManyService<TEntity, TKey, TDto>> logger
    )
    : IGetManyService<TEntity, TKey, TDto>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    public async Task<QueryResult<TDto>> ExecuteAsync(QueryCriteria? queryCriteria, CancellationToken ct = default)
    {
        logger.LogTrace(
            "Executing GetManyService for entity {EntityType} with criteria {@QueryCriteria}"
            , typeof(TEntity).Name
            , queryCriteria
            );

        var result = await repositoryService.GetManyAsync<TDto>(queryCriteria, ct);

        return result;
    }
}
