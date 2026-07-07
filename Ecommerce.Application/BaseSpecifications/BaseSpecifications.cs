using Ecommerce.Domain.Contracts.Specification;
using Ecommerce.Domain.Entities;
using System.Linq.Expressions;

namespace Ecommerce.Application.BaseSpecifications
{
    public class BaseSpecifications<TEntity, Tkey> : ISpecification<TEntity, Tkey> where TEntity : BaseEntity<Tkey>
    {
        public List<Expression<Func<TEntity, object>>> Includes { get; private set; } = [];



        public void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }


        #region Criteria
        public Expression<Func<TEntity, bool>> Criteria { get; private set; }
        protected BaseSpecifications(Expression<Func<TEntity, bool>>? criteria = null)
        {
            Criteria = criteria;
        } 
        #endregion


        public Expression<Func<TEntity, object>> OrderBy => throw new NotImplementedException();

        public Expression<Func<TEntity, object>> OrderByDecending => throw new NotImplementedException();

        public int Skip => throw new NotImplementedException();

        public int Take => throw new NotImplementedException();

        public bool IsPagingEnabled => throw new NotImplementedException();
    }
}
