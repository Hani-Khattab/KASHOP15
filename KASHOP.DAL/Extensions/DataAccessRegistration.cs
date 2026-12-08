using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.DAL.Extensions
{
    public static class DataAccessRegistration
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services , IConfiguration config)
        {

            services.AddDbContext<ApplicationDbContext>(options =>
              options.UseSqlServer(config.GetConnectionString("DeafultConnection")));

            services.AddHttpContextAccessor();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }

    }
}
