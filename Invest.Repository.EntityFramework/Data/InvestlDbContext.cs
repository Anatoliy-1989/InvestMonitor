using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using Invest.Repository.Contracts.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Repository.EntityFramework.Data
{
    public class InvestlDbContext : DbContext
    {
        public DbSet<InvestInstrument> Instruments { get; set; }
        public DbSet<InstrumentPrice> InstrumentPrices { get; set; }
        public DbSet<InstrumentDateRange> InstrumentRanges { get; set; }

        public InvestlDbContext() : base() { }

        public InvestlDbContext(DbContextOptions<InvestlDbContext> options) : base(options) {
            
            ApplyMigrations(this);
        }

        private static void ApplyMigrations(DbContext context)
        {
            
            // Check and apply pending migrations
            var pendingMigrations = context.Database.GetPendingMigrations();
            if (pendingMigrations.Any())
            {
                Console.WriteLine("Applying pending migrations...");
                context.Database.Migrate();
                Console.WriteLine("Migrations applied successfully.");
            }
            else
            {
                Console.WriteLine("No pending migrations found.");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvestInstrument>()
                .HasKey(s => s.Isin);

            modelBuilder.Entity<InstrumentDateRange>()
                .HasKey(p => new { p.Isin, p.From });

            modelBuilder.Entity<InstrumentPrice>()
                .HasKey(p => new { p.InstrumentIsin, p.DateTime});
        }
    }
}
