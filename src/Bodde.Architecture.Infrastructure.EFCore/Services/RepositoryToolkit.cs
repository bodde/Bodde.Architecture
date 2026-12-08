using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Bodde.Architecture.Infrastructure.EFCore.Services;

public class RepositoryToolkit<TEntity, TKey>(
    IMapperService mapperService,
    ILoggerFactory loggerFactory
    )
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    public IMapperService MapperService { get; } = mapperService;
    public ILoggerFactory LoggerFactory { get; } = loggerFactory;
}