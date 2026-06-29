using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Domain.Entities
{
    public class Brand : BaseEntity<int>
    {
     
        
        public string Name { get; set; } = default!;
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }
}
