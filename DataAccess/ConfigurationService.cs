using DataAccess.EFCore;
using DataAccess.Repositories.Abstract;
using DataAccess.Repositories.Concrete.EFCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess
{
    public static class ConfigurationService
    {
        public static IServiceCollection AddDataAccessConfiguations(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            services.AddScoped<IProductRepository, EFProductRepository>();
            return services;
        }
    }
}