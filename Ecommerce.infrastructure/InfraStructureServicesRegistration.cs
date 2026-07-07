using Ecommerce.Application.contracts;
using Ecommerce.Application.Services;
using Ecommerce.Domain.Contracts;
using Ecommerce.infrastructure.Data;
using Ecommerce.infrastructure.Inspectors;
using Ecommerce.infrastructure.Repostory;
using Ecommerce.infrastructure.seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.infrastructure
{
    public static class InfraStructureServicesRegistration
    {
        public static IServiceCollection AddInFrastructureService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(opetion => opetion.UseSqlServer(configuration.GetConnectionString("DefaultConnection")).AddInterceptors(new SoftDeleteInspector()));
            services.AddScoped<IDataSeeder, CataLogDataSeeder>();
            services.AddScoped<IUniteWork, UniteOfWork>();
            
            return services; 
             
        }
    }
}
