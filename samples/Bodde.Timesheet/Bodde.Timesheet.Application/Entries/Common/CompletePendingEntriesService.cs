using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Application.Entries.Common;

public class CompletePendingEntriesService(
    IRepositoryService<Entry, long> repositoryService
    ) 
    : IVoidRequestAsyncService<Entry[]>
{
    public async Task<Entry[]> ExecuteAsync(CancellationToken ct = default)
    {        
        var queryCriteria = new QueryCriteria($"{nameof(Entry.CompletedOn)} eq null");
        var activeEntries = await repositoryService.GetManyAsync(queryCriteria, trackEntities: true, ct);
        
        activeEntries.ToList().ForEach(entry => entry.CompletedOn = DateTime.UtcNow);

        return activeEntries;
    }
}
