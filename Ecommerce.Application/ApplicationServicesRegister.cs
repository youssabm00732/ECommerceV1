using Ecommerce.Application.Contracts;
using Ecommerce.Application.Profiles;
using Ecommerce.Application.Services;
using Ecommerce.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application
{
    public static class ApplicationServicesRegister
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // make object from mapper 
            services.AddAutoMapper(c => c.AddProfile(new ProudactsProfile()));
            // make object from IProudactServices 
            services.AddScoped<IProudactServices, ProudactServices>();
            return services;
        }
    }
}
