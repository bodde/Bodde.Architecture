namespace Bodde.Architecture.Domain.Dto;

public interface IResourceDto<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    public TKey Id { get; }
}
