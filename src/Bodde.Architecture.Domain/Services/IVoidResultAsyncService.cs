namespace Bodde.Architecture.Domain.Services;

public interface IVoidResultAsyncService<TRequest>
{
    Task ExecuteAsync(TRequest request, CancellationToken ct = default);
}
