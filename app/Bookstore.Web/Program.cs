
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string from Web.config
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Configure connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection")
                ?? "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

            // Register DbContext for Entity Framework 6
            builder.Services.AddScoped<DbContext>(provider =>
            {
// Create a new DbContext using the connection string
                // This assumes your DbContext has a constructor that takes a connection string
                // Adjust according to your actual DbContext implementation
                return new DbContext(connectionString);
            });

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });

            // Add app settings from Web.config
            builder.Services.Configure<AppSettings>(options =>
            {
                options.Environment = builder.Configuration["Environment"] ?? "Development";
                options.ClientValidationEnabled = bool.Parse(builder.Configuration["ClientValidationEnabled"] ?? "true");
                options.ServicesAuthentication = builder.Configuration["Services/Authentication"] ?? "local";
                options.ServicesDatabase = builder.Configuration["Services/Database"] ?? "local";
                options.ServicesFileService = builder.Configuration["Services/FileService"] ?? "local";
                options.ServicesImageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                options.ServicesLoggingService = builder.Configuration["Services/LoggingService"] ?? "local";
            });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options => {
                    // Add any global filters here if needed
                });

            // Add bundling and minification
            // In .NET Core, this is typically handled by other mechanisms like WebOptimizer or Bundler & Minifier

            builder.Services.AddLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.AddDebug();
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Register area routes if needed
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }

    public class AppSettings
    {
        public string Environment { get; set; }
        public bool ClientValidationEnabled { get; set; }
        public string ServicesAuthentication { get; set; }
        public string ServicesDatabase { get; set; }
        public string ServicesFileService { get; set; }
        public string ServicesImageValidationService { get; set; }
        public string ServicesLoggingService { get; set; }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Static classes to replace the old ASP.NET configuration classes
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // This method is now handled by builder.Services.AddMvc().AddMvcOptions() in Program.cs
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // This method is now handled by app.MapControllerRoute() in Program.cs
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // This method is now handled by other mechanisms in ASP.NET Core
        }
    }

    // These classes are needed to prevent compilation errors in the migrated code
    public class GlobalFilterCollection : List<object> { }
    public class RouteCollection { }
    public class BundleCollection { }
}