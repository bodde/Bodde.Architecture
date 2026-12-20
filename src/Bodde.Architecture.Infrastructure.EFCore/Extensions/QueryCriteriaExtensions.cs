using System;
using Bodde.Architecture.Domain.Dto;
using Bodde.Query.OData;

namespace Bodde.Architecture.Infrastructure.EFCore.Extensions;

internal static class QueryCriteriaExtensions
{
    extension(QueryCriteria criteria)
    {
        public ODataCriteria ToODataCriteria()
        {
            if (criteria is null)
            {
                return new ODataCriteria();
            }

            return new ODataCriteria(criteria.Filter, criteria.OrderBy, criteria.Skip, criteria.Top);
        }
    }
}
