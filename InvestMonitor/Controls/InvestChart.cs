using Invest.Data.Extentions;
using Invest.Data.Models.AnalyticModels;
using InvestMonitor.Extentions;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms.DataVisualization.Charting;

namespace InvestMonitor.Controls
{
    public partial class InvestChart : Chart
    {
        private ChartArea ChartArea => this.ChartAreas.FirstOrDefault();
        private Series Serie => this.Series.FirstOrDefault();

        private InvestDataPoint[] Points {  get; set; }

        public InvestChart()
        {
            InitializeComponent();
        }

        public void SetData(InvestDataPoint[] points)
        {
            Points = points;

            RemoveAdditionalSeries();

            Serie.Points.Clear();

            this.FirstPoint = null;
            this.LastPoint = null;

            if (!Points.Any())
            {
                return;
            }

            foreach (var point in points)
            {
                Serie.Points.AddXY(point.XDateTime, point.YPrice);
            }

            this.SetYScale();
            this.SetXScale();
        }

        public void SetAnalyzeData(InvestLine[] lines)
        {
            RemoveAdditionalSeries();

            foreach (var line in lines)
            {
                var serie = new Series(Guid.NewGuid().ToString());

                serie.BorderWidth = 4;
                serie.Color = Color.Red;
                serie.ChartType = SeriesChartType.Line;
                serie.BorderDashStyle = ChartDashStyle.Dot;

                serie.Points.AddXY(line.BeginPoint.XDateTime.AddSeconds(2), line.BeginPoint.YPrice);
                serie.Points.AddXY(line.EndPoint.XDateTime.AddSeconds(2), line.EndPoint.YPrice);

                this.Series.Add(serie);
            }
        }

        private void RemoveAdditionalSeries()
        {
            while (this.Series.Count > 1)
            {
                this.Series.RemoveAt(1);
            }
        }
    }
}
