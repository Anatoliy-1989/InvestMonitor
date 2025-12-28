using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Data.Models.TradeModels
{
    public class InvestShare
    {
        public string Name { get; set; }

        public string Uid { get; set; }

        public string Isin { get; set; }

        public Currencies Currency { get; set; }

        public double MinPriceIncrement { get; set; }
    }
}
