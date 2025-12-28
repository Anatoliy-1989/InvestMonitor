using Invest.Data.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace InvestMonitor.Extentions
{
    public static class MathExtentions
    {
        public static double RoundY(this DataPoint point)
            => (double)point.YValues[0].Round2();
    }
}
