using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;

namespace InvestMonitor.DependencyInjection
{
    internal static class ServiceProvider
    {
        private static IServiceProvider service;

        public static IServiceProvider Service 
        {
            get 
            {
                if (service == null)
                {
                    throw new Exception("Call Build from ServiceProvider");
                }

                return service;
            } 
        }

        public static void Build(IConfiguration configuration)
        {
            service = DependencyInitializer.GetServicePrivider(configuration);
        }

        public static T GetService<T>()
        {
            return Service.GetRequiredService<T>();
        }
    }
}
