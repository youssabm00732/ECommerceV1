using Azure.Core;
using Ecommerce.Domain.Contracts;
using Ecommerce.Infrastructure.Data;
using Ecommerce.Infrastructure.Repositories;
using Ecommerce.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure
{
    public static class InfrastrucrureServicesRegistrations
    {
        // h3ml Function tkon as extention method ll Service Container aly mwgod fel DI Container 
        // y3ne 3ayz fel Program -> Builder.Services.al Function bta3te() 
        // al Function de htrg3 nfs al type aly 48aln beh fel DI Container -> IServiceCollection (m4 fahmha awe)
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(Options =>
            {
                //Options.UseSqlServer(builder.Configuration.GetConnectionString("StoreDbConnection"));
                Options.UseSqlServer(configuration.GetConnectionString("StoreDbConnection"));
            });

            // kml ba2i al Services bta3t al Infrastructure Layer 
            // services.AddScoped<IDataSeeder, CatalogDataSeeder>(); // bghz object of Data Seeding 
            services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services; // lma y return nfs la type aly DI Container btst5dmo s3tha a2dr a3ml kda .. Builder.Services.AddInfrastructureServices() in main program
        }

        #region Summary 
        // fa kda ana 3mlt bra fel main program in DI Container : 
        //  builder.Services.AddInfrastructureServices(builder.Configuration);
        // fa y5o4 gwa hna del Class y3ml 7agten .. y7dr object mn al Context .. y7dr object mn al Data Seeding 
        // for Dependancy Injection 
        #endregion
    }
}
