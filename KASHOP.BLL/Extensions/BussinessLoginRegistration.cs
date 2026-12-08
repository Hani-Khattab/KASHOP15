using KASHOP.BLL.Settings;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace KASHOP.BLL.Extensions
{
    public static class BussinessLoginRegistration
    {
        public static IServiceCollection AddBussinessLogicLayer(this IServiceCollection service) 
        {
            service.AddScoped<ICategoryService, CategoryService>();
            service.AddScoped<IFileService, FileService>();
            service.AddScoped<IProductService, ProductService>();
            service.AddScoped<IAuthService, AuthService>();
            service.AddScoped<ITokenService, TokenService>();
            service.AddScoped<IEmailService, EmailService>();

            MapsterConfig.RegisterMappings();

            return service;
        }
    }
}
