using Autofac;
using Autofac.Extensions.DependencyInjection;
using Invest.Repository.EntityFramework.Data;
using InvestMonitor.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection.Metadata;

namespace InvestMonitor
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            

            // Create the host and configure services
            var builder = CreateHostBuilder();
            var host = builder.Build();
            ServiceProvider = host.Services;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DependencyInjection.ServiceProvider.Build(configuration);

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Main());

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        static IHostBuilder CreateHostBuilder()
        {
            // Для миграций

            var builder = Host.CreateDefaultBuilder();

            var builderResult = builder.ConfigureServices((context, services) =>
            {
                // Retrieve connection string from configuration (e.g., appsettings.json)
                var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

                // Register the DbContext using AddDbContext
                services.AddDbContext<InvestlDbContext>(options =>
                    options.UseNpgsql(connectionString)); // Use appropriate provider

                // Register your Form as a Transient service so it can be created by DI
                services.AddTransient<Main>();
                // Register other services/repositories here if needed
                // services.AddScoped<IMyRepo, MyRepo>();
            });

            return builderResult;
        }
    }
}