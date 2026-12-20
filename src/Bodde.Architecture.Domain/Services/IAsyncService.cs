namespace Bodde.Architecture.Domain.Services;

public interface IAsyncService<TRequest, TResult>
{
    Task<TResult> ExecuteAsync(TRequest request, CancellationToken ct = default);
}