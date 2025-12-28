using Invest.Repository.EntityFramework.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvestMonitor.DependencyInjection
{
    public class DbContextOptionsFactory
    {
        public static DbContextOptions<InvestlDbContext> Get(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var contextBuilder = new DbContextOptionsBuilder<InvestlDbContext>();
            Configure(
                contextBuilder,
                connectionString);

            return contextBuilder.Options;
        }

        public static void Configure(
        DbContextOptionsBuilder<InvestlDbContext> builder,
        string connectionString)
        {
            builder.UseNpgsql(connectionString);
        }
    }
}
