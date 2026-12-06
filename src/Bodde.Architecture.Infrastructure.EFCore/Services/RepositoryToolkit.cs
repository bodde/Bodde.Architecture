using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Bodde.Architecture.Infrastructure.EFCore.Services;

public class RepositoryToolkit<TRepository, TEntity, TKey>(
    IMapperService mapperService,
    ILogger<TRepository> logger
    )
    where TRepository : IRepositoryService<TEntity, TKey>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    public IMapperService MapperService { get; } = mapperService;
    public ILogger<TRepository> Logger { get; } = logger;
}