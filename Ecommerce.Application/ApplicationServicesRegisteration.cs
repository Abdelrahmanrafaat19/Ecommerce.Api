using Ecommerce.Application.contracts;
using Ecommerce.Application.Profiles;
using Ecommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application
{
    public static class ApplicationServicesRegisteration
    {
        public static IServiceCollection AddApplicationServiceRegistration(this IServiceCollection services)
        {
            services.AddAutoMapper(option => option.AddProfile(new ProductProfile()));
            services.AddScoped<IProductService, ProductServices>();
            return services;
        }
    }
}
