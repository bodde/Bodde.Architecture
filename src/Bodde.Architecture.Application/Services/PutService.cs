using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Domain.Validations;

namespace Bodde.Architecture.Application.Services;

public class PutService<TEntity, TKey, TRequestDto, TResultDto>(
    IRepositoryService<TEntity, TKey> repositoryService,
    IPutValidationEngine<TRequestDto, TEntity> validationEngine,
    IPutRuleEngine<TRequestDto, TEntity> ruleEngine,
    IMapperService mapper)
: IPutService<TEntity, TKey, TRequestDto, TResultDto>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
    where TRequestDto : notnull
{
    public async Task<TResultDto> ExecuteAsync(PutRequest<TKey, TRequestDto> request, CancellationToken ct = default)
    {
        var entity = await repositoryService.GetOrThrowAsync(request.Key, trackEntity: true, ct);

        await validationEngine.ValidateOrThrowAsync(request.Data, entity, ct);

        var updatedEntity = mapper.Map(entity, request.Data);

        var context = CreateRuleContext(request, entity, updatedEntity);
        updatedEntity = await ruleEngine.ExecuteAsync(context, ct);

        updatedEntity = await repositoryService.UpdateAsync(updatedEntity, ct);

        var result = await repositoryService.GetOrThrowAsync<TResultDto>(updatedEntity.Id, ct);
        return result;
    }

    private static PutRuleContext<TRequestDto, TEntity> CreateRuleContext(PutRequest<TKey, TRequestDto> request, TEntity entity, TEntity updatedEntity)
    {
        return new PutRuleContext<TRequestDto, TEntity>(
                    entity,
                    request.Data,
                    updatedEntity
                    );
    }
}
