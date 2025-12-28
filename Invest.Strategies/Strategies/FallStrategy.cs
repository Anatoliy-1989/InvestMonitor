using Invest.Data.Extentions;
using Invest.Data.Models.AnalyticModels;
using Invest.Strategies.Contracts;
using Invest.Strategies.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Strategies.Strategies
{
    public class FallStrategy : IStrategy
    {
        public TradeParameters TradeParameters { get; set; }

        public FallStrategy(TradeParameters tradeParameters)
        {
            this.TradeParameters = tradeParameters;
        }

        public IEnumerable<InvestLine> AnalyzePoints(InvestDataPoint[] points)
        {
            // InvestDataPoint sellPoint = null;

            for (int i = 0; i < points.Length; i++) // Цикл Альфа
            {
                var buyPoint = GetBuyPointForAnalyze(points, ref i, i);

                if (buyPoint == null)
                {
                    break;
                }

                var sellPoint = GetSellPointForAnalyze(buyPoint, points, ref i);
                if (sellPoint == null)
                {
                    yield return new InvestLine()
                    {
                        BeginPoint = buyPoint,
                        EndPoint = new InvestDataPoint() { XDateTime = buyPoint.XDateTime, YPrice = (buyPoint.YPrice + buyPoint.YPrice * 0.16D) },
                    };

                    break;
                }

                yield return new InvestLine() 
                {
                    BeginPoint = buyPoint,
                    EndPoint = sellPoint,
                };
            }
        }

        private InvestDataPoint? GetBuyPointForAnalyze(InvestDataPoint[] points, ref int i, int lastSellPointIndex)
        {
            for (; i < points.Length; i++) // Тут цикл Альфа продолжается, т.к. i у них общее
            {
                var point = points[i];
                try
                {
                    var arraySegment = new ArraySegment<InvestDataPoint>(points, lastSellPointIndex, i - lastSellPointIndex + 1);

                    if (ItIsTimeToBuy(arraySegment))
                    {
                        return point;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return null;
        }

        public bool ItIsTimeToBuy(ArraySegment<InvestDataPoint> points)
        {
            if (points.Count <= 1)
            {
                return false;
            }

            var currentPoint = points.LastOrDefault();
            if (currentPoint != null)
            {
                for (int i = points.Count - 2; i > 0; i--)
                {
                    var point = points[i];
                    var timePassed = currentPoint.XDateTime - point.XDateTime;

                    if (timePassed.TotalSeconds > TradeParameters.DownDistanceSeconds)
                    {
                        // Достигли максимального окна
                        break;
                    }

                    var percentDifference = point.YPrice.Percent(currentPoint.YPrice);
                    if (percentDifference <= -this.TradeParameters.DownPercent)
                    {
                        // Зафиксировано падение на заданнный процент

                        var longWave = IsCalmSeaDetected3(point, i, points, 25 * 60, 7 * 60, 0.06D);
                        if (longWave != null)
                        {
                            if (longWave > point.YPrice)
                            {
                                // Максимальная величина спокойного моря выше нашего пика отсчёта падения
                                return false;
                            }
                        }

                        if (!IsAboveAverage(points, 14 * 60))
                        {
                            var shortVave = IsCalmSeaDetected3(point, i, points, 10 * 60, 02 * 60, 0.01D);
                            return shortVave == null;
                        }
                    }
                }
            }

            return false;
        }

        private bool IsAboveAverage(
            ArraySegment<InvestDataPoint> points,
            int horizonSeconds)
        {

            var pointToBuy = points.Last();
            var horizonTme = pointToBuy.XDateTime.AddSeconds(-horizonSeconds);

            var sum = 0.0D;

            for (var i = points.Count-1; i > 0; i--)
            {
                var point = points[i];
                sum += point.YPrice;

                if (point.XDateTime == horizonTme ||
                    point.XDateTime < horizonTme)
                {
                    var amount = (double)(points.Count - i);
                    var average = sum / amount;
                    return pointToBuy.YPrice > average;
                }
            }

            // Недостаточно точек для анализа! Негативный сценарий.
            return true;
        }

        private double? IsCalmSeaDetected3(
            InvestDataPoint pointFromDiff, 
            int i, 
            ArraySegment<InvestDataPoint> points,
            int horizonSeconds,
            int scopeSeconds,
            double maxWaveLength)
        {
            if (i <= 1)
            {
                return null;
            }

            var startPointIndex = i;
            i--;

            for (; i > 0; i--)
            {
                var point = points[i];
                var totalTimePassed = pointFromDiff.XDateTime - point.XDateTime;

                if (totalTimePassed.TotalSeconds > horizonSeconds)
                {
                    // Зашли за 30 минут. Не нашли спокойного отрезка. Ок!
                    return null;
                }

                var timePassed = points[startPointIndex].XDateTime - point.XDateTime;

                if (timePassed.TotalSeconds > scopeSeconds)
                {
                    startPointIndex--;

                    var minValue = points[i].YPrice;
                    var maxValue = minValue;
                    for (var j = i; j < startPointIndex; j++)
                    {
                        if (points[j].YPrice > maxValue)
                        {
                            maxValue = points[j].YPrice;
                        }
                        if (points[j].YPrice < minValue)
                        {
                            minValue = points[j].YPrice;
                        }
                    }

                    var percentDifference = Math.Abs(maxValue.Percent(minValue));
                    if (percentDifference <= maxWaveLength)
                    {
                        // Нашли спокойный участок. Море было спокойным. Опасно!
                        return maxValue;
                    }
                }

                //timePassed = points[startPointIndex].XDateTime - point.XDateTime;
                // timePassed = scope;
            }

            // Не нашли спокойный участок. Ok!
            return null;
        }

        private bool IsCalmSeaDetected2(InvestDataPoint pointFromDiff, int i, ArraySegment<InvestDataPoint> points)
        {
            const int horizon = 15 * 60; // seconds
            const double maxWaveLength = 0.06;

            if (i <= 1)
            {
                return false;
            }

            var minValue = points[i].YPrice;
            var maxValue = minValue;

            for (; i > 0; i--)
            {
                var point = points[i];
                var totalTimePassed = pointFromDiff.XDateTime - point.XDateTime;

                if (totalTimePassed.TotalSeconds > horizon)
                {
                    // Зашли за 30 минут. Не нашли волн. Море спокойное. Опасно!
                    break;
                }

                if (point.YPrice > maxValue)
                {
                    maxValue = point.YPrice;
                }
                if (point.YPrice < minValue)
                {
                    minValue = point.YPrice;
                }
            }

            var percentDifference = Math.Abs(maxValue.Percent(minValue));
            if (percentDifference >= maxWaveLength)
            {
                // Нашли отклонение более чем на 0.06%, т.е. море НЕ спокойно, всё ок.
                return false;
            }

            // Не нашли волн. Море спокойное. Опасно!
            return true;
        }

        private bool IsCalmSeaDetected(InvestDataPoint pointFromDiff, int i, ArraySegment<InvestDataPoint> points)
        {
            const int horizon = 15 * 60; // seconds
            const int scope = 2 * 60; // seconds
            const double maxWaveLength = 0.06;

            if (i <= 1)
            {
                return false;
            }

            var startPointIndex = i;
            i--;

            for (; i > 0; i--)
            {
                var point = points[i];
                var timePassed = points[startPointIndex].XDateTime - point.XDateTime;
                var totalTimePassed = pointFromDiff.XDateTime - point.XDateTime;

                if (timePassed.TotalSeconds > scope)
                {
                    startPointIndex--;
                }

                if (totalTimePassed.TotalSeconds > horizon)
                {
                    // Зашли за 30 минут. Не нашли волн. Море спокойное. Опасно!
                    return true;
                }


                var minValue = points[i].YPrice;
                var maxValue = minValue;
                for (var j = i; j < startPointIndex; j++)
                {
                    if (points[j].YPrice > maxValue)
                    {
                        maxValue = points[j].YPrice;
                    }
                    if (points[j].YPrice < minValue)
                    {
                        minValue = points[j].YPrice;
                    }
                }

                var percentDifference = Math.Abs(maxValue.Percent(minValue));
                if (percentDifference >= maxWaveLength)
                {
                    // Нашли отклонение более чем на 0.06%, т.е. море НЕ спокойно, всё ок.
                    return false;
                }
            }

            // Не нашли волн. Море спокойное. Опасно!
            return true;
        }

        private InvestDataPoint? GetSellPointForAnalyze(InvestDataPoint buyPoint, InvestDataPoint[] points, ref int i)
        {
            for (; i < points.Length; i++) // Тут цикл Альфа продолжается, т.к. i у них общее
            {
                var point = points[i];

                if (ItIsTimeToSell(buyPoint, point))
                {
                    return point;
                }
            }

            return null;
        }

        public bool ItIsTimeToSell(InvestDataPoint buyPoint, InvestDataPoint currentPoint)
        {
            if (currentPoint != null && buyPoint != null)
            {
                if (buyPoint.YPrice.Percent(currentPoint.YPrice) >= this.TradeParameters.UpPercent)
                {
                    // Зафиксирован рост на заданнный процент
                    return true;
                }
            }

            return false;
        }


    }
}
