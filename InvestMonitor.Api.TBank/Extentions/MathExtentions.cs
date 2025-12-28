using Invest.Data.Extentions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tinkoff.InvestApi.V1;

namespace InvestMonitor.Api.TBank.Extentions
{
    public static class MathExtentions
    {
        private const int NanoLength = 9;

        public static double ToFloat(this Quotation quotation)
        {
            return (double)ToDouble(quotation);
        }

        public static double ToDouble(this Quotation quotation)
        {
            var sNano = quotation.Nano.ToString();
            string sNumber;

            if (sNano.Length < NanoLength)
            {
                sNumber = $"{quotation.Units}.{new string('0', NanoLength - sNano.Length)}{sNano}";
            }
            else
            {
                sNumber = $"{quotation.Units}.{sNano}";
            }

            var data = double.Parse(sNumber, CultureInfo.InvariantCulture);
            var result = (double)data;
            return result;
        }

        public static Quotation ToQuotation(this double price)
        {
            price = price.RoundDown(2);
            var integerPart = (int)Math.Truncate(price);
            var fractionalPart = (price - integerPart).Round2();

            //var fStep = 0.1D;
            //var fCurrent = fStep;

            //var zeroes = 0;

            //for (; zeroes < NanoLength; zeroes++)
            //{
            //    if (fractionalPart < fCurrent)
            //    {
            //        fCurrent *= fStep;
            //    }
            //    else 
            //    {
            //        break;
            //    }
            //}

            var nanoPart = fractionalPart * Math.Pow(10, NanoLength);
            //nanoPart = nanoPart.Round2();

            var nano = (int)Math.Truncate(nanoPart);

            var quotation = new Quotation()
            {
                Units = integerPart,
                Nano = nano
            };

            return quotation;
        }
    }
}
