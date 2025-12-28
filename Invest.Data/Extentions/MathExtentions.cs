using Invest.Data.Models.TradeModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invest.Data.Extentions
{
    public static class MathExtentions
    {
        public static double Round2(this double value)
            => (double)Math.Round(value, 2);

        public static double RoundDown(this double value, int digits)
            => Math.Round(value, digits, MidpointRounding.ToNegativeInfinity);
        public static double RoundUp(this double value, int digits)
            => Math.Round(value, digits, MidpointRounding.ToPositiveInfinity);

        public static double RoundUp(this double price, double step)
        {
            var diff = price / step;
            return Math.Round(price / step, MidpointRounding.ToPositiveInfinity) * step;
        }
        public static double RoundDown(this double price, double step)
        {
            var diff = price / step;
            return Math.Round(price / step, MidpointRounding.ToNegativeInfinity) * step;
        }

        public static double PercentDiff(this double firstValue, double secondValue)
            => secondValue / firstValue * 100;

        public static double Percent(this double firstValue, double secondValue)
        {
            var onePercent = firstValue / 100;
            var growPercent = Round2(secondValue / onePercent - 100);
            return growPercent;
        }

        public static double AddPercent(this double price, double percentDifference)
        {
            var onePercent = price / 100;
            var result = Round2(price + (onePercent * percentDifference));
            return result;
        }

        public static bool IsBetween(this DateTime date, DateTime from, DateTime to)
        {
            return date >= from && date <= to;
        }

        public static bool IsBetween(this DateTime date, DateRange range)
        {
            return date.IsBetween(range.From, range.To);
        }

    }
}
