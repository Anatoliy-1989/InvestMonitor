using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Data.Models.AnalyticModels
{
    public class InvestLine
    {
        public InvestDataPoint BeginPoint { get; set; }
        public InvestDataPoint EndPoint { get; set; }

        public LineDirection Direction 
        { 
            get 
            {
                switch (BeginPoint.YPrice)
                {
                    case var price when price < EndPoint.YPrice:
                        return LineDirection.Up;
                    case var price when price > EndPoint.YPrice:
                        return LineDirection.Down;
                    default:
                    case var price when price == EndPoint.YPrice:
                        return LineDirection.Flat;
                }
            } 
        }

        public double DiferencePercent 
        {
            get 
            {
                var onePercent = BeginPoint.YPrice / 100;
                var difference = EndPoint.YPrice / onePercent / 100;
                difference = Math.Round(difference, 2);
                return difference;
            } 
        }
            
    }
}
