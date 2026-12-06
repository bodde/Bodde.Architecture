using System;
using Bodde.Architecture.Domain.Dto;
using Bodde.Query.OData;

namespace Bodde.Architecture.Infrastructure.EFCore.Extensions;

internal static class ODataCriteriaExtensions
{
    extension(ODataCriteria criteria)
    {
        public bool HasPaging()
        {
            if (criteria is null)
            {
                return false;
            }

            return criteria.Skip.HasValue || criteria.Top.HasValue;
        }

        public ODataCriteria ForTotalCount()
        {
            if (criteria is null)
            {
                return new ODataCriteria();
            }

            return new ODataCriteria(criteria.Filter);
        }
    }
}
