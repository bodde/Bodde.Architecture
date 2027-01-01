
using Bodde.Architecture.Domain.Rules;
using Bodde.Architecture.Domain.Services;
using Bodde.Timesheet.Application.Entries.Common;
using Bodde.Timesheet.Domain.Entities;

namespace Bodde.Timesheet.Application.Entries;

public record RestartRequest
{
   public long EntryToRestartId { get; set; }
}

public class Restart(
    CompletePendingEntriesService completePendingEntriesAction,
    IRepositoryService<Entry, long> repositoryService
    ) 
    : IPostRule<RestartRequest, Entry>
{

    public async Task<Entry> ExecuteAsync((RestartRequest request, Entry entity) input, CancellationToken ct = default)
    {
        var originalEntity = await repositoryService.GetOrThrowAsync(
            input.request.EntryToRestartId, 
            trackEntity: false, 
            ct);

        input.entity.Title = originalEntity.Title;
        input.entity.StartedOn = DateTime.UtcNow;

        await completePendingEntriesAction.ExecuteAsync(ct);

        return input.entity;
    }
}
