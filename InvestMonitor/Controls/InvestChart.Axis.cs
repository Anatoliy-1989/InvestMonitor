using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.DataVisualization.Charting;

namespace InvestMonitor.Controls
{
    public partial class InvestChart
    {
        private void SetYScale()
        {
            var minY = Points.Min(x => x.YPrice);
            var maxY = Points.Max(x => x.YPrice);

            var differenceY = (maxY - minY) * .05;

            ChartArea.AxisY.Minimum = minY - differenceY;
            ChartArea.AxisY.Maximum = maxY + differenceY;

            // ChartArea.AxisY.IntervalOffset = differenceY;

            ChartArea.AxisY.LabelStyle.Format = "F2";
        }

        private void SetXScale()
        {
            var minX = Points.Min(x => x.XDateTime);
            var maxX = Points.Max(x => x.XDateTime);

            var differenceY = (maxX - minX);


            if (differenceY.TotalDays > 10)
            {
                ChartArea.AxisX.IntervalType = DateTimeIntervalType.Days;
                ChartArea.AxisX.LabelStyle.Format = "dd.MM";
                ChartArea.AxisX.Interval = 1;
            }
            else if (differenceY.TotalHours > 10)
            {
                ChartArea.AxisX.IntervalType = DateTimeIntervalType.Hours;
                ChartArea.AxisX.LabelStyle.Format = "dd hh";
                ChartArea.AxisX.Interval = 1;
            }
            else if (differenceY.TotalMinutes > 10)
            {
                ChartArea.AxisX.IntervalType = DateTimeIntervalType.Minutes;
                ChartArea.AxisX.LabelStyle.Format = "hh:mm";
                ChartArea.AxisX.Interval = 1;
            }
            else
            {
                ChartArea.AxisX.IntervalType = DateTimeIntervalType.Seconds;
                ChartArea.AxisX.LabelStyle.Format = "mm:ss";

                if (differenceY.TotalSeconds > 40)
                {
                    var intrval = differenceY.TotalSeconds / 40 + 1;

                    ChartArea.AxisX.Interval = intrval;
                }
                else
                {
                    ChartArea.AxisX.Interval = 1;
                }
            }

            // ChartArea.AxisX.LabelStyle.Format = "dd.MM hh:mm:ss";
        }
    }
}
