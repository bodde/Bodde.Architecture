namespace Bodde.Architecture.Domain.Services;

public interface IVoidRequestAsyncService<TResult>
{
    Task<TResult> ExecuteAsync(CancellationToken ct = default);
}
