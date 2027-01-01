using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Services;

public class PostService<TEntity, TKey, TRequestDto, TResultDto>(
    IRepositoryService<TEntity, TKey> repositoryService,
    IPostValidationEngine<TRequestDto> validationEngine,
    IPostRuleEngine<TRequestDto, TEntity> ruleEngine,
    IMapperService mapper
)
: IPostService<TEntity, TKey, TRequestDto, TResultDto>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
    where TRequestDto : notnull
    where TResultDto : IResourceDto<TKey>
{
    public async Task<TResultDto> ExecuteAsync(TRequestDto request, CancellationToken ct = default)
    {
        await validationEngine.ValidateOrThrowAsync(request, ct);

        var entity = mapper.Map<TEntity>(request);

        entity = await ruleEngine.ExecuteAsync((request, entity), ct);

        entity = await repositoryService.AddAsync(entity, ct);

        var result = await repositoryService.GetOrThrowAsync<TResultDto>(entity.Id, ct);

        return result;
    }
}
