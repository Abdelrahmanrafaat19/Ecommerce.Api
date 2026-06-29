using Ecommerce.Domain.Contracts;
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
    public class GenericRepositor<TEntity, Tkey> (StoreDbContext context): IGenericRpeo<TEntity, Tkey>
        where TEntity : BaseEntity<Tkey>
    {
        public void AddAsync(TEntity entity, CancellationToken Ct)
        {
            context.Set<TEntity>().AddAsync(entity, Ct);
        }

        public void DeleteAsync(TEntity entity, CancellationToken Ct)
        {
           context.Set<TEntity>().Remove(entity);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken Ct)
        {
           return await context.Set<TEntity>().AsNoTracking().ToListAsync(Ct);
        }

        public async Task<TEntity> GetById(Tkey id, CancellationToken Ct)
        {
            return await context.Set<TEntity>().FindAsync(id, Ct);
        }

        public void UpdateAsync(TEntity entity, CancellationToken Ct)
        {
           context.Set<TEntity>().Update(entity);
        }
    }
}
