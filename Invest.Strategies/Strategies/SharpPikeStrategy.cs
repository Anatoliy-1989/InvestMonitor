using Invest.Data.Extentions;
using Invest.Data.Models.AnalyticModels;
using Invest.Strategies.Contracts;
using Invest.Strategies.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Strategies.Strategies
{
    public class SharpPikeStrategy : IStrategy
    {
        public TradeParameters TradeParameters { get; set; }

        public SharpPikeStrategy(TradeParameters tradeParameters)
        { 
            this.TradeParameters = tradeParameters ?? throw new ArgumentNullException(nameof(tradeParameters));
        }

        public IEnumerable<InvestLine> AnalyzePoints(InvestDataPoint[] points)
        {
            InvestDataPoint previousPoint = null;
            var isBought = false;
            InvestDataPoint boughtPoint = null;

            foreach (var point in points)
            {
                if (previousPoint != null)
                {
                    if (!isBought)
                    {
                        var changePricePercent = previousPoint.YPrice.Percent(point.YPrice);
                        if (changePricePercent <= -TradeParameters.DownPercent)
                        {
                            // buy
                            boughtPoint = point;
                            isBought = true;
                        }
                    }
                    else
                    {
                        if (boughtPoint.YPrice.Percent(point.YPrice) >= TradeParameters.UpPercent)
                        {
                            // sell
                            yield return new InvestLine()
                            {
                                BeginPoint = boughtPoint,
                                EndPoint = point
                            };

                            boughtPoint = null;
                            isBought = false;
                        }
                    }
                }

                previousPoint = point;
            }
        }

        public bool ItIsTimeToBuy(ArraySegment<InvestDataPoint> points)
        {
            throw new NotImplementedException();
        }
    }
}
