using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Domain.Rules;

public interface IDeleteRuleEngine<TEntity>: IAsyncService<TEntity, TEntity>
{
}
