namespace Bodde.Architecture.Domain.Dto;

public class PutRequest<TKey, TRequestDto>(
    TKey key,
    TRequestDto data
)
{
    public TKey Key { get; } = key;

    public TRequestDto Data { get; } = data;
}
