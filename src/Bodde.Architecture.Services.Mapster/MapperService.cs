using Bodde.Architecture.Domain.Services;
using Mapster;

namespace Bodde.Architecture.Services.Mapster;

public class MapperService() : IMapperService
{
    public TDestination Map<TDestination>(object request)
    {
        return request.Adapt<TDestination>();
    }

    public TDestination Map<TDestination, TSource>(TDestination destination, TSource data)
    {
        return data.Adapt(destination);
    }

    public IQueryable<TDestination> Project<TDestination>(IQueryable source)
    {
        return source.ProjectToType<TDestination>();
    }
}
