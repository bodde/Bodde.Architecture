using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Infrastructure.EFCore.Extensions;
using Bodde.Query.OData;
using Microsoft.EntityFrameworkCore;

namespace Bodde.Architecture.Infrastructure.EFCore.Services;

public abstract class RepositoryService<TRepository, TEntity, TKey>(
    DbContext dbContext, 
    RepositoryToolkit<TRepository, TEntity, TKey> toolkit
    )
    : IRepositoryService<TEntity, TKey>
    where TRepository : IRepositoryService<TEntity, TKey>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    protected DbSet<TEntity> DbSet => dbContext.Set<TEntity>();

    public  async Task<TEntity[]> GetManyAsync(QueryCriteria? criteria = null, bool trackEntities = true, CancellationToken ct = default)
    {        
        var query = trackEntities ? DbSet : DbSet.AsNoTracking();   

        query = criteria != null 
            ? query.Apply(criteria.ToODataCriteria()) 
            : query.OrderBy(e => e.Id); 

        return await query.ToArrayAsync(ct).ConfigureAwait(false);
    }

    public async Task<QueryResult<TProjected>> GetManyAsync<TProjected>(QueryCriteria? criteria = null, CancellationToken ct = default)
    {       
        var query = criteria is null 
            ? DbSet.AsNoTracking().OrderBy(e => e.Id)
            : DbSet.AsNoTracking();

        var projectedQuery = toolkit.MapperService.Project<TProjected>(query);

        var odataCriteria = criteria?.ToODataCriteria();
        
        var projectedQueryWithCriteria = odataCriteria != null 
            ? projectedQuery.Apply(odataCriteria) 
            : projectedQuery; 

        var items = await projectedQueryWithCriteria.ToArrayAsync(ct).ConfigureAwait(false);

        var totalCount =  odataCriteria != null && odataCriteria.HasPaging() 
            ? await projectedQuery.Apply(odataCriteria.ForTotalCount()).CountAsync(ct).ConfigureAwait(false)
            : items.Length;

        return new QueryResult<TProjected>(items, totalCount);
    }
}
