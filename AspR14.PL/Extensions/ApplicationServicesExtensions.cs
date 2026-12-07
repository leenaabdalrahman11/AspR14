using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspR14.BLL.Common;
using AspR14.BLL.Services;
using AspR14.DAL.Repositories;
using AspR14.PL.Utils;
using KASHOP.PL;
using Stripe;

namespace AspR14.PL.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServicesExtensions(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddScoped<IAuthenticationUserService, AuthenticationUserService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ISeedData, RoleSeedData>();
            services.AddScoped<ISeedData, UserSeedData>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<
                ICategoryService,
                CategoryService
            >();
            services.AddScoped<
                IProductService,
                BLL.Services.ProductService>();
            services.Configure<StripeSettings>(Configuration.GetSection("Stripe"));
            StripeConfiguration.ApiKey = Configuration["Stripe:SecretKey"];
            services.AddScoped<IFileService, BLL.Services.FileService>();
            services.AddProblemDetails();

            return services;
        }
    }
}