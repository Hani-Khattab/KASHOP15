
using KASHOP.BLL;
using KASHOP.BLL.Extensions;
using KASHOP.BLL.Settings;
using KASHOP.DAL.Data;
using KASHOP.DAL.Extensions;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using KASHOP.PL.Extenstions;
using KASHOP.PL.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Text;

namespace KASHOP.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDataAccessLayer(builder.Configuration);
            builder.Services.AddBussinessLogicLayer();
            builder.Services.AddAuthenticationConfig(builder.Configuration);
            builder.Services.AddLocalizationConfig();
            builder.Services.AddSeeders();

            var app = builder.Build();
            app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.UseStaticFiles();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                    var seeders = scope.ServiceProvider.GetServices<ISeedData>();
                        foreach(var seeder in seeders )
                         {
                          await seeder.DataSeed();
                         }
            }

            app.Run();
        }
    }
}
