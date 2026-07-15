using Ecommerce.Application.contracts;
using Ecommerce.Application.Services;
using Ecommerce.Domain.Contracts;
using Ecommerce.infrastructure.Data;
using Ecommerce.infrastructure.Identity.Data;
using Ecommerce.infrastructure.Inspectors;
using Ecommerce.infrastructure.Repostory;
using Ecommerce.infrastructure.seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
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
            services.AddDbContext<DbIdentityContext>(option => option.UseSqlServer(configuration.GetConnectionString("IdentyConnection")));
            services.AddScoped<IDataSeeder, CataLogDataSeeder>();
            services.AddScoped<IUniteWork, UniteOfWork>();
            services.AddSingleton<IConnectionMultiplexer>
                (
                 Config =>
                 {
                     return ConnectionMultiplexer.Connect(configuration: configuration.GetConnectionString("RedisConnetion")!);
                 }
                );
            services.AddScoped<IBasketItem, BasketITem>();

            return services; 
             
        }
    }
}
