using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Application.Services;

public class GetService<TEntity, TKey, TDto>(
    IRepositoryService<TEntity, TKey> repositoryService
    )
    : IGetService<TEntity, TKey, TDto>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{    
    public async Task<TDto> ExecuteAsync(TKey request, CancellationToken ct = default)
    {        
        var result = await repositoryService.GetOrThrowAsync<TDto>(request, ct);

        return result;
    }
}
