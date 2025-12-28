using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Repository.Contracts.Models
{
    public class AddPeriodRequest
    {
        public InvestShare Instrument { get; set; }
        public List<InvestDataPoint> Points { get; set; }
        public DateRange Range { get; set; }
    }
}
