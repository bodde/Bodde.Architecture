using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Exceptions;
using Bodde.Architecture.Domain.Services;
using Bodde.Architecture.Infrastructure.EFCore.Extensions;
using Bodde.Common.Extensions;
using Bodde.Query.OData;
using Microsoft.EntityFrameworkCore;

namespace Bodde.Architecture.Infrastructure.EFCore.Services;

public class RepositoryService<TEntity, TKey>(
    DbContext dbContext, 
    IMapperService mapper
    )
    : IRepositoryService<TEntity, TKey>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{    
    protected DbSet<TEntity> DbSet => dbContext.Set<TEntity>();

    public async Task<TEntity[]> GetManyAsync(QueryCriteria? criteria = null, bool trackEntities = true, CancellationToken ct = default)
    {        
        var query = trackEntities ? DbSet : DbSet.AsNoTracking();   

        query = criteria != null 
            ? query.Apply(criteria.ToODataCriteria()) 
            : query; 

        if(criteria == null || criteria.OrderBy.IsNullOrEmpty())
        {
            query = query.OrderBy(e => e.Id);
        }

        return await query.ToArrayAsync(ct).ConfigureAwait(false);
    }

    public async Task<QueryResult<TProjected>> GetManyAsync<TProjected>(QueryCriteria? criteria = null, CancellationToken ct = default)
    {       
        var query = criteria is null 
            ? DbSet.AsNoTracking().OrderBy(e => e.Id)
            : DbSet.AsNoTracking();
        
        if(criteria == null || criteria.OrderBy.IsNullOrEmpty())
        {
            query = query.OrderBy(e => e.Id);
        }

        var projectedQuery = mapper.Project<TProjected>(query);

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

    public virtual Task<TEntity?> GetOrDefaultAsync(
        TKey key, 
        bool trackEntity = true,
        CancellationToken ct = default
        )
    {
        var query = trackEntity 
            ? DbSet.FindAsync(key, ct).AsTask() 
            : DbSet.AsNoTracking().SingleOrDefaultAsync(e => e.Id.Equals(key), ct);

        return query;
    }

     public async Task<TEntity> GetOrThrowAsync(
        TKey key, 
        bool trackEntity = true,
        CancellationToken ct = default
        )
    {
        var entity = await GetOrDefaultAsync(key, trackEntity, ct).ConfigureAwait(false) 
            ?? throw new NotFoundException<TEntity, TKey>(key);

        return entity;
    }

    public Task<TProjected?> GetOrDefaultAsync<TProjected>(TKey key, CancellationToken ct = default)
    {
        var query = DbSet.AsNoTracking().Where(e => e.Id.Equals(key));
        var projectedQuery = mapper.Project<TProjected>(query);

        return projectedQuery.SingleOrDefaultAsync(ct);
    }

    public async Task<TProjected> GetOrThrowAsync<TProjected>(TKey key, CancellationToken ct = default)
    {
        var dto = await GetOrDefaultAsync<TProjected>(key, ct).ConfigureAwait(false) 
            ?? throw new NotFoundException<TEntity, TKey>(key);
            
        return dto;
    }

    public Task<bool> ExistsAsync(TKey key, CancellationToken ct = default)
        => DbSet.AnyAsync(_ => _.Id.Equals(key), ct);
    
    public Task<bool> ExistManyAsync(QueryCriteria? criteria = null, CancellationToken ct = default)
    {        
        var query = DbSet.AsNoTracking();   

        query = criteria != null 
            ? query.Apply(criteria.ToODataCriteria()) 
            : query; 

        return query.AnyAsync(ct);
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken ct = default)
    {       
        DbSet.Add(entity);

        await dbContext.SaveChangesAsync(ct).ConfigureAwait(false);

        return entity;
    }

    public async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        DbSet.Update(entity);

        await dbContext.SaveChangesAsync(ct).ConfigureAwait(false);

        return entity;
    }

    public async Task DeleteAsync(TEntity entity, CancellationToken ct = default)
    {        
        dbContext.Remove(entity);

        await dbContext.SaveChangesAsync(ct).ConfigureAwait(false);
    }

}
