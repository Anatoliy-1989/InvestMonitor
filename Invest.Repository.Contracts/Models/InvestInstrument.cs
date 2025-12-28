using Invest.Data.Models.TradeModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Repository.Contracts.Models
{
    public class InvestInstrument
    {
        public string Name { get; set; }

        public string TBankUid { get; set; }

        public string Isin { get; set; }

        public Currencies Currency { get; set; }

        public double MinPriceIncrement { get; set; }
    }
}
