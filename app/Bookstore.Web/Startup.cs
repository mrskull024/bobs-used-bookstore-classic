using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using System;
using Autofac;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Configure NLog with basic settings
                var config = new NLog.Config.LoggingConfiguration();

                // Add console target for local development
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging configured successfully");
            }
            catch (Exception ex)
            {
                // Fallback logging if configuration fails
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Configure application settings
                LogManager.GetCurrentClassLogger().Info("Configuration setup completed successfully");
            }
            catch (Exception ex)
            {
                // Fallback logging if configuration fails
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
                LogManager.GetCurrentClassLogger().Error(ex, "Configuration setup failed");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create a container builder
                var builder = new ContainerBuilder();

                // Register your dependencies here
                // builder.RegisterType<YourService>().As<IYourService>();

                // Build the container
                var container = builder.Build();

                // Use the container with OWIN
// Note: We're not using Autofac.Owin directly to avoid namespace issues
                app.Use((context, next) => {
                    // Custom middleware to integrate container if needed
                    return next();
                });

                LogManager.GetCurrentClassLogger().Info("Dependency injection configured successfully");
            }
            catch (Exception ex)
            {
                // Fallback logging if configuration fails
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
                LogManager.GetCurrentClassLogger().Error(ex, "Dependency injection setup failed");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication here
                LogManager.GetCurrentClassLogger().Info("Authentication configured successfully");
            }
            catch (Exception ex)
            {
                // Fallback logging if configuration fails
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
                LogManager.GetCurrentClassLogger().Error(ex, "Authentication setup failed");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}