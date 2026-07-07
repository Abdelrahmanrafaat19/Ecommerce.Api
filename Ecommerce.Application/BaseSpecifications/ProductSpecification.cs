using Ecommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.BaseSpecifications
{
    public class ProductSpecification :BaseSpecifications<Product,int>
    {
        public ProductSpecification(int? typeId,int? brandId, string? nameOfProduct)
            :base
            (
                 p=>(!brandId.HasValue||p.BrandId==brandId) && (!typeId.HasValue||p.TypeId==typeId) && (string.IsNullOrEmpty(nameOfProduct) || p.Name.ToLower().Contains(nameOfProduct.ToLower()))
            )
        {
            AddInclude(x => x.Type);
            AddInclude(x => x.Brand);
        }
        public ProductSpecification(int id):base(x=>x.Id==id)
        {
            AddInclude(x => x.Type);
            AddInclude(x => x.Brand);
        }
    }
}
