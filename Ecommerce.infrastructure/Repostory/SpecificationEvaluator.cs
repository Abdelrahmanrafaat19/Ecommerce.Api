using Ecommerce.Domain.Contracts.Specification;
using Ecommerce.Domain.Entities;
using Ecommerce.infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.infrastructure.Repostory
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> GetQueryable<TEntity, Tkey>
            (
            IQueryable<TEntity> inputQuery,
            ISpecification<TEntity, Tkey> specifications) where TEntity : BaseEntity<Tkey>
        {
            var query = inputQuery;

            if (specifications.Includes.Count()>0)
            {
                query = specifications.Includes.Aggregate(query, (current, nextExpression) => current.Include(nextExpression));

            }

            if(specifications.Criteria is not null)
            {
                query=query.Where(specifications.Criteria);
            }
            
            return query;
        }
    }
}
