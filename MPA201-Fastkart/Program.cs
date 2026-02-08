using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using MPA201_Fastkart.Contexts;
using MPA201_Fastkart.Hubs;
using MPA201_Fastkart.Models;
using MPA201_Fastkart.Services.Abstractions;
using MPA201_Fastkart.Services.Implementations;
using MPA201_Fastkart.Validators.CategoryLanguageValidators;
using System.Globalization;

namespace MPA201_Fastkart
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            builder.Services.AddSignalR();
            builder.Services.AddFluentValidationAutoValidation();

            builder.Services.AddValidatorsFromAssemblyContaining<CategoryLanguageCreateVMValidator>();

            builder.Services.AddAutoMapper(_ => { }, typeof(Program).Assembly);

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ILanguageService, LanguageService>();

            builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

            builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.AddLocalization(opt => opt.ResourcesPath = "Resources");

            var app = builder.Build();


            var cultures = new[] { "az", "en", "ru" }.Select(x => new CultureInfo(x)).ToList();

            var options = new RequestLocalizationOptions()
                .SetDefaultCulture("en")
                .AddSupportedCultures(cultures.Select(c => c.Name).ToArray())
                .AddSupportedUICultures(cultures.Select(c => c.Name).ToArray());


            options.RequestCultureProviders = new List<IRequestCultureProvider>
        {
            new CookieRequestCultureProvider(), // az ,
            new AcceptLanguageHeaderRequestCultureProvider(),//Accepted-Language
            new QueryStringRequestCultureProvider() //?culture=az
        };

            app.UseRequestLocalization(options);

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.MapHub<ChatHub>("/chatHub");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
              name: "areas",
              pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
