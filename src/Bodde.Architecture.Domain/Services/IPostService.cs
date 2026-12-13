namespace Bodde.Architecture.Domain.Services;

public interface IPostService<TEntity, TKey, TRequestDto, TResultDto> : IAsyncService<TRequestDto, TResultDto>
{

}
