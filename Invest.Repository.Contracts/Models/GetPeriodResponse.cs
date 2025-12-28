using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Repository.Contracts.Models
{
    public class GetPeriodResponse
    {
        public bool IsCovering { get; set; }
        public IEnumerable<InvestDataPoint> Points { get; set; }
        public IEnumerable<DateRange> MissingRanges { get; set; }
    }
}
