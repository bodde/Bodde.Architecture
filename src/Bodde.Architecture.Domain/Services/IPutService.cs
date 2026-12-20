using System;
using Bodde.Architecture.Domain.Dto;

namespace Bodde.Architecture.Domain.Services;

public interface IPutService<TEntity, TKey, TRequestDto, TResultDto> : IAsyncService<PutRequest<TKey, TRequestDto>, TResultDto>
{

}
