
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
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Configure connection strings
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection") ??
                    "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews(options => {
                    // Client validation is enabled by default in Core
                });

                // Configure JSON serialization with Newtonsoft.Json
                builder.Services.AddControllers()
                    .AddNewtonsoftJson(options => {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register area services
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add global filters if needed
                    });

                // Add bundling services
                // WebOptimizer services are not configured

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                builder.Logging.AddEventSourceLogger();

                // Add application settings
                builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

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

                // Configure global error handling
                app.UseExceptionHandler(errorApp => {
                    errorApp.Run(async context => {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        logger.LogError(exception, "Unhandled exception");

                        context.Response.StatusCode = 500;
                        await context.Response.WriteAsync("An error occurred. Please try again later.");
                    });
                });

                app.UseHttpsRedirection();
                app.UseStaticFiles();
                // app.UseWebOptimizer(); // WebOptimizer not configured

                app.UseRouting();

                app.UseAuthorization();

                app.UseEndpoints(endpoints => {
                    // Register routes similar to RouteConfig.RegisterRoutes
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class AppSettings
        {
            public string Environment { get; set; }
            public string ClientValidationEnabled { get; set; } = "true";

            public ServiceSettings Services { get; set; }
            public AuthenticationSettings Authentication { get; set; }
            public FileSettings Files { get; set; }
        }

        public class ServiceSettings
        {
            public string Authentication { get; set; }
            public string Database { get; set; }
            public string FileService { get; set; }
            public string ImageValidationService { get; set; }
            public string LoggingService { get; set; }
        }

        public class AuthenticationSettings
        {
            public CognitoSettings Cognito { get; set; }
        }

        public class CognitoSettings
        {
            public string LocalClientId { get; set; }
            public string AppRunnerClientId { get; set; }
            public string MetadataAddress { get; set; }
            public string CognitoDomain { get; set; }
        }

        public class FileSettings
        {
            public string BucketName { get; set; }
            public string CloudFrontDomain { get; set; }
        }
    }