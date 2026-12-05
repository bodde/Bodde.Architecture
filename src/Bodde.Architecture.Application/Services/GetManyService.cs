using Bodde.Architecture.Domain.Dto;
using Bodde.Architecture.Domain.Entities;
using Bodde.Architecture.Domain.Services;

namespace Bodde.Architecture.Application.Services;

internal class GetManyService<TEntity, TKey, TDto>()
    : IGetManyService<TEntity, TKey, TDto>
    where TEntity : class, IEntity<TKey>
    where TKey : notnull, IEquatable<TKey>
{
    public Task<ODataResult<TDto>> ExecuteAsync(ODataCriteria? request)
    {
        // TODO: Implement the logic to retrieve many entities based on the provided OData criteria and map them to DTOs.

        return Task.FromResult(new ODataResult<TDto>([], 0)); // Replace with actual mapping logic and count
    }
}
