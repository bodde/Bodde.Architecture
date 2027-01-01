namespace Bodde.Architecture.Domain.Rules;

public class PutRuleContext<TRequestDto, TEntity>(
    TEntity originalEntity,
    TRequestDto request,
    TEntity updatedEntity
)
{
    public TEntity OriginalEntity { get; } = originalEntity;
    public TRequestDto Request { get; } = request;
    public TEntity UpdatedEntity { get; } = updatedEntity;
}
