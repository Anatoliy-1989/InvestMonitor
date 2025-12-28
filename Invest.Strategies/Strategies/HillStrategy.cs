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
    public class HillStrategy : IStrategy
    {
        public TradeParameters TradeParameters { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public IEnumerable<InvestLine> AnalyzePoints(InvestDataPoint[] points)
        {
            double? startValue = null;
            var direction = LineDirection.Undefined;
            var wasBuyed = false;

            double? highPrice = null;
            double? lowPrice = null;

            var change = 0;

            foreach (var point in points)
            {
                var price = point.YPrice;

                if (!startValue.HasValue)
                {
                    startValue = price;
                    continue;
                }

                if (!highPrice.HasValue)
                {
                    highPrice = price;
                }
                if (!lowPrice.HasValue)
                {
                    lowPrice = price;
                }

                if (price > highPrice)
                {
                    highPrice = price;
                }
                if (price < lowPrice)
                {
                    lowPrice = price;
                }

                if (price < startValue)
                {
                    if (direction == LineDirection.Undefined)
                    {
                        // wasBuyed = true;
                        direction = LineDirection.Down;
                    }
                    else if (direction == LineDirection.Up)
                    {
                        // Analyze how much
                        // 1. Sell if too much (if was buyed). Set direction to undefined
                        // 2. Wait if normal
                    }
                    else if (direction == LineDirection.Down)
                    {
                        // Wait
                        continue;
                    }
                    else // if (direction == LineDirection.Flat)
                    { 
                    }
                }
            }

            throw new NotImplementedException();
        }

        public bool ItIsTimeToBuy(ArraySegment<InvestDataPoint> points)
        {
            throw new NotImplementedException();
        }

        private void ItIsTimeToBuy(InvestDataPoint[] points)
        { 
            // Не было падения в пределах 2-3 шагов
            // Вдалеке цена была выше на 0.01%
        }
        private void ItIsTimeToSell()
        {
        }
    }
}
