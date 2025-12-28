using Invest.Data.Models.AnalyticModels;
using Invest.Data.Models.TradeModels;
using Invest.Strategies.Models;
using Invest.Strategies.Strategies;
using InvestMonitor.Api.Contracts;
using InvestMonitor.Api.TBank;
using InvestMonitor.DependencyInjection;
using InvestMonitor.Extentions;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tinkoff.InvestApi.V1;
using static Google.Rpc.Context.AttributeContext.Types;

namespace InvestMonitor
{
    public partial class Main : Form
    {
        TextBox LastFocusedPercentTextBox;


        public Main()
        {
            InitializeComponent();

            // CreateChart();


            var names = Enum.GetNames(typeof(SeriesChartType));

            comboBox1.Items.AddRange(names);
            comboBox1.SelectedItem = SeriesChartType.Line.ToString();

            // Assuming 'myChart' is your Chart control
            var chartArea = chart1.ChartAreas[0];
            chartArea.AxisX.LabelStyle.Angle = 45; // this works

            // For numerical X-axis:
            //chartArea.AxisX.Interval = 0.5; // Display a label every 0.5 units

            comboInstruments.DisplayMember = nameof(InvestShare.Name);

            if (chart1.Series?.FirstOrDefault() is var series && series != null)
            {
                series.XValueType = ChartValueType.DateTime;
                series.YValueType = ChartValueType.Double;
                series.MarkerStyle = MarkerStyle.Circle;
                series.MarkerSize = 4;
                // series.MarkerColor = Color.AliceBlue;
            }

            chart1.ValueOneChanged += Chart1_ValueOneChanged;
            chart1.ValueTwoChanged += Chart1_ValueTwoChanged;
            chart1.EnablePointPercentWatch = true;
        }

        ~Main()
        {
            chart1.ValueOneChanged -= Chart1_ValueOneChanged;
            chart1.ValueTwoChanged -= Chart1_ValueTwoChanged;
            chart1.EnablePointPercentWatch = false;
        }

        private void Chart1_ValueTwoChanged(object? sender, DataPoint e)
        {
            SetLabelsValues(lbPercentTwo, lbTimeTwo, e);
            RecalcPercent();
        }

        private void Chart1_ValueOneChanged(object? sender, DataPoint e)
        {
            SetLabelsValues(lbPercentOne, lbTimeOne, e);
            RecalcPercent();
        }

        private void SetLabelsValues(Label lPercent, Label lTime, DataPoint point)
        {
            lPercent.Text = point.RoundY().ToString();
            lTime.Text = DateTime.FromOADate(point.XValue).ToString("HH:mm:ss");
        }

        private void RecalcPercent()
        {
            if (double.TryParse(lbPercentOne.Text, out var value1) &&
                    double.TryParse(lbPercentTwo.Text, out var value2))
            {
                var onePercent = value1 / 100;
                var growPercent = Math.Round(value2 / onePercent - 100, 2);
                lbPercent.Text = $"{growPercent}%";
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Enum.TryParse<SeriesChartType>(comboBox1.SelectedItem.ToString(), out var selectedType))
            {
                if (chart1.Series?.FirstOrDefault() is var series && series != null)
                {
                    series.ChartType = selectedType;
                }
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            var service = ServiceProvider.GetService<IDataProvider>();
            var share = comboInstruments.SelectedItem as InvestShare;
            if (share != null)
            {
                try
                {
                    var points = await service.GetPointsAsync(share, dtFrom.Value, dtTo.Value);
                    var pointMin = points.Min(x => x.YPrice);
                    var pointMax = points.Max(x => x.YPrice);
                    var onePercent = pointMin / 100;
                    var growPercent = Math.Round(pointMax / onePercent - 100, 2);

                    this.Text = $"{points.Length} candles | {growPercent}% of grow";
                    chart1.SetData(points);

                    lastPoints = points;

                    Analyze(points);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                
                // LastHighlightedPoint = null;
            }
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            this.comboInstruments.Enabled = false;
            btnLoad.Enabled = false;

            var service = ServiceProvider.GetService<IDataProvider>();
            var shares = await service.GetSharesAsync();

            this.comboInstruments.Items.Clear();
            this.comboInstruments.Items.AddRange(shares.Where(x => x.Currency == Currencies.Rub).ToArray());

            this.comboInstruments.SelectedItem = shares.Single(x => x.Uid == Instruments.SberBank);

            this.comboInstruments.Enabled = true;
            btnLoad.Enabled = true;
        }

        private InvestDataPoint[] lastPoints;

        private void Analyze(InvestDataPoint[] points)
        {
            var parameters = new TradeParameters()
            {
                DownPercent = .15D,
                UpPercent = .12D,
                DownDistanceSeconds = 6 * 60, // 5 minutes
            };

            var strategy = new FallStrategy(parameters); //new SharpPikeStrategy(parameters);

            var lines = strategy.AnalyzePoints(points).ToArray();
            chart1.SetAnalyzeData(lines);
        }

        private void btnReAnalyze_Click(object sender, EventArgs e)
        {
            Analyze(lastPoints);
        }
    }
}
