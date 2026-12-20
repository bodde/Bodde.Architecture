namespace Bodde.Architecture.Domain.Services;

public interface IMapperService
{
    TDestination Map<TDestination>(object source);

    TDestination Map<TDestination, TSource>(TDestination destination, TSource data);

    IQueryable<TDestination> Project<TDestination>(IQueryable source);
}
