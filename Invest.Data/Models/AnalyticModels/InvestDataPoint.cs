using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Data.Models.AnalyticModels
{
    public class InvestDataPoint
    {
        public DateTime XDateTime; 
        public double YPrice;

        public override string ToString()
        {
            return $"{YPrice} | {XDateTime.ToString("dd.MM.yyyy HH:mm:ss")}";
        }
    }
}
