using InvestMonitor.Extentions;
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
        DataPoint LastHighlightedPoint;

        DataPoint FirstPoint;
        DataPoint LastPoint;

        public event EventHandler<DataPoint> ValueOneChanged;
        public event EventHandler<DataPoint> ValueTwoChanged;

        public bool _enablePointPercentWatch = false;

        public bool EnablePointPercentWatch
        {
            set
            {
                if (value)
                {
                    if (!_enablePointPercentWatch)
                    {
                        this.MouseClick += this.chart1_MouseClick;
                        this.MouseMove += this.chart1_MouseMove;
                        _enablePointPercentWatch = value;
                    }
                }
                else
                {
                    this.MouseClick -= this.chart1_MouseClick;
                    this.MouseMove -= this.chart1_MouseMove;
                }
            }
        }

        private void chart1_MouseClick(object sender, MouseEventArgs e)
        {
            var index = FindNearestPointIndexByMouseCoordinates(e.X, e.Y);

            if (index.HasValue)
            {
                var point = Serie.Points[index.Value];

                if (e.Button == MouseButtons.Left &&
                    point != FirstPoint)
                {
                    ChangeColor(point, ref FirstPoint);
                    DrawEstimateLine();

                    ValueOneChanged?.Invoke(this, point);
                }
                else if (e.Button == MouseButtons.Right &&
                    point != LastPoint)
                {
                    ChangeColor(point, ref LastPoint);
                    DrawEstimateLine();

                    ValueTwoChanged?.Invoke(this, point);
                }
            }

            //HitTestResult result = chart1.HitTest(e.X, e.Y);

            //if (result.ChartElementType == ChartElementType.DataPoint)
            //{
            //    // A data point was clicked
            //    Series series = result.Series;
            //    int pointIndex = result.PointIndex;
            //    DataPoint clickedPoint = series.Points[pointIndex];
            //}
        }

        private void ChangeColor(DataPoint seriesPoint, ref DataPoint memoryPoint)
        {
            if (memoryPoint != null)
            {
                memoryPoint.MarkerStyle = seriesPoint.MarkerStyle;
                memoryPoint.MarkerSize = seriesPoint.MarkerSize;
                memoryPoint.MarkerColor = seriesPoint.MarkerColor;
            }

            seriesPoint.MarkerStyle = MarkerStyle.Circle;
            seriesPoint.MarkerSize = 6;
            seriesPoint.MarkerColor = Color.Red;

            memoryPoint = seriesPoint;
        }

        private void ChangeBorder(DataPoint seriesPoint, ref DataPoint memoryPoint)
        {
            if (memoryPoint != null)
            {
                memoryPoint.MarkerBorderColor = seriesPoint.MarkerBorderColor;
                memoryPoint.MarkerBorderWidth = seriesPoint.MarkerBorderWidth;
            }

            seriesPoint.MarkerBorderColor = Color.BlueViolet;
            seriesPoint.MarkerBorderWidth = 10;

            memoryPoint = seriesPoint;
        }

        private void chart1_MouseMove(object sender, MouseEventArgs e)
        {
            var index = FindNearestPointIndexByMouseCoordinates(e.X, e.Y);

            if (index.HasValue)
            {
                var point = Serie.Points[index.Value];

                ChangeBorder(point, ref LastHighlightedPoint);
            }
        }

        private int? FindNearestPointIndexByMouseCoordinates(int x, int y)
        {
            if (Serie.Points.Any())
            {
                double dataX = 0;
                double dataY = 0;

                try
                {
                    dataX = ChartArea.AxisX.PixelPositionToValue(x);
                    dataY = ChartArea.AxisY.PixelPositionToValue(y);
                }
                catch (ArgumentException)
                {
                    return null;
                }

                var index = FindNearestPointIndex(Serie.Points, new DataPoint(dataX, dataY));
                return index;
            }

            return null;
        }

        private int? FindNearestPointIndex(DataPointCollection points, DataPoint point)
        {
            var minX = points.Min(x => x.XValue);
            var maxX = points.Max(x => x.XValue);
            var minY = points.Min(x => x.YValues[0]);
            var maxY = points.Max(x => x.YValues[0]);

            var xDistance = maxX - minX;
            var yDistance = maxY - minY;

            var xCoefficient = yDistance / xDistance * 2;

            if (points == null || (points.Count == 0))
                return null;
            Func<DataPoint, DataPoint, Double> getLength = (p1, p2) => Math.Sqrt(Math.Pow((p1.XValue - p2.XValue) * xCoefficient, 2) + Math.Pow(p1.YValues[0] - p2.YValues[0], 2)); // C^2 = A^2 + B^2
            var results = points.Select((p, i) => new { Point = p, Length = getLength(p, point), Index = i }).ToList();
            var minLength = results.Min(i => i.Length);

            return results.First(i => (i.Length == minLength)).Index;
        }

        private void DrawEstimateLine()
        {
            var series = this.GetEstimateSeries();

            if (FirstPoint != null && LastPoint != null)
            {
                series.Points.Clear();
                series.Points.AddXY(FirstPoint.XValue, FirstPoint.YValues);
                series.Points.AddXY(LastPoint.XValue, LastPoint.YValues);

                var firstPoint = Serie.Points.Single(x => x.XValue == FirstPoint.XValue);
                var lastPoint = Serie.Points.Single(x => x.XValue == LastPoint.XValue);

                var firstPointIndex = Serie.Points.IndexOf(firstPoint);
                var lastPointIndex = Serie.Points.IndexOf(lastPoint);
                var tmp = Math.Min(firstPointIndex, lastPointIndex);
                lastPointIndex = Math.Max(firstPointIndex, lastPointIndex);
                firstPointIndex = tmp;

                var subArray = Serie.Points.Skip(firstPointIndex).Take(lastPointIndex - firstPointIndex).ToArray();
                var averageY = subArray.Sum(x => x.YValues.First()) / subArray.Length;

                series = this.GetAverageSeries();
                series.Points.Clear();
                series.Points.AddXY(FirstPoint.XValue, averageY);
                series.Points.AddXY(LastPoint.XValue, averageY);
            }
        }

        private Series GetEstimateSeries()
        {
            const string estimateSeriesName = "estimate";
            return GetSeries(estimateSeriesName, Color.DarkGreen, 3, ChartDashStyle.Dash);
        }

        private Series GetAverageSeries()
        {
            const string averageSeriesName = "average";
            return GetSeries(averageSeriesName, Color.RebeccaPurple, 2, ChartDashStyle.Dot);
        }

        private Series GetSeries(string name, Color color, int width = 3, ChartDashStyle chartDashStyle = ChartDashStyle.Dash)
        {
            var series = this.Series.FirstOrDefault(x => x.Name == name);
            if (series == null)
            {
                series = new Series(name);

                series.BorderWidth = 3;
                series.Color = color;
                series.ChartType = SeriesChartType.Line;
                series.BorderDashStyle = chartDashStyle;

                this.Series.Add(series);
            }

            return series;
        }
    }
}
