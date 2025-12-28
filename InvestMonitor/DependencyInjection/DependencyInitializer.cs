using Autofac;
using Autofac.Extensions.DependencyInjection;
using Invest.Repository.Contracts;
using Invest.Repository.EntityFramework;
using Invest.Repository.EntityFramework.Data;
using InvestMonitor.Api.Contracts;
using InvestMonitor.Api.TBank;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace InvestMonitor.DependencyInjection
{
    internal class DependencyInitializer
    {
        public static IServiceProvider GetServicePrivider(IConfiguration configuration)
        {
            var serviceCollection = new ServiceCollection();
            var containerBuilder = new ContainerBuilder();

            // Once you've registered everything in the ServiceCollection, call
            // Populate to bring those registrations into Autofac. This is
            // just like a foreach over the list of things in the collection
            // to add them to Autofac.
            containerBuilder.Populate(serviceCollection);

            // Make your Autofac registrations. Order is important!
            // If you make them BEFORE you call Populate, then the
            // registrations in the ServiceCollection will override Autofac
            // registrations; if you make them AFTER Populate, the Autofac
            // registrations will override. You can make registrations
            // before or after Populate, however you choose.
            containerBuilder
                .RegisterType<InvestlDbContext>()
                .WithParameter("options", DbContextOptionsFactory.Get(configuration))
                .InstancePerLifetimeScope();
            containerBuilder.RegisterType<EntityFrameworkRepository>().As<IRepository>();
            containerBuilder.RegisterType<TBankDataProvider>().As<IDataProvider>();
            
            // Creating a new AutofacServiceProvider makes the container
            // available to your app using the Microsoft IServiceProvider
            // interface so you can use those abstractions rather than
            // binding directly to Autofac.
            var container = containerBuilder.Build();
            return new AutofacServiceProvider(container);
        }
    }
}
