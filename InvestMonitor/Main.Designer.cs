using InvestMonitor.Controls;

namespace InvestMonitor
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            comboBox1 = new ComboBox();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            btnLoad = new Button();
            chart1 = new InvestChart();
            comboInstruments = new ComboBox();
            lbPercent = new Label();
            lbPercentOne = new Label();
            lbPercentTwo = new Label();
            lbTimeTwo = new Label();
            lbTimeOne = new Label();
            btnReAnalyze = new Button();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(12, 571);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(192, 23);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dtFrom
            // 
            dtFrom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            dtFrom.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dtFrom.Format = DateTimePickerFormat.Custom;
            dtFrom.Location = new Point(380, 571);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(141, 23);
            dtFrom.TabIndex = 2;
            dtFrom.Value = new DateTime(2025, 11, 27, 13, 50, 0, 0);
            // 
            // dtTo
            // 
            dtTo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            dtTo.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            dtTo.Format = DateTimePickerFormat.Custom;
            dtTo.Location = new Point(527, 571);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(143, 23);
            dtTo.TabIndex = 3;
            dtTo.Value = new DateTime(2025, 11, 27, 14, 40, 0, 0);
            // 
            // btnLoad
            // 
            btnLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLoad.Location = new Point(676, 571);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // chart1
            // 
            chart1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX2.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisY.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisY2.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            chart1.Location = new Point(12, 12);
            chart1.Name = "chart1";
            chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.MarkerBorderWidth = 9;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(982, 553);
            chart1.TabIndex = 5;
            chart1.Text = "chart1";
            // 
            // comboInstruments
            // 
            comboInstruments.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            comboInstruments.FormattingEnabled = true;
            comboInstruments.Location = new Point(210, 571);
            comboInstruments.Name = "comboInstruments";
            comboInstruments.Size = new Size(164, 23);
            comboInstruments.TabIndex = 6;
            // 
            // lbPercent
            // 
            lbPercent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbPercent.AutoSize = true;
            lbPercent.Location = new Point(863, 571);
            lbPercent.Name = "lbPercent";
            lbPercent.Size = new Size(47, 15);
            lbPercent.TabIndex = 9;
            lbPercent.Text = "Percent";
            // 
            // lbPercentOne
            // 
            lbPercentOne.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbPercentOne.AutoSize = true;
            lbPercentOne.Location = new Point(757, 571);
            lbPercentOne.Name = "lbPercentOne";
            lbPercentOne.Size = new Size(47, 15);
            lbPercentOne.TabIndex = 11;
            lbPercentOne.Text = "Percent";
            // 
            // lbPercentTwo
            // 
            lbPercentTwo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbPercentTwo.AutoSize = true;
            lbPercentTwo.Location = new Point(810, 571);
            lbPercentTwo.Name = "lbPercentTwo";
            lbPercentTwo.Size = new Size(47, 15);
            lbPercentTwo.TabIndex = 12;
            lbPercentTwo.Text = "Percent";
            // 
            // lbTimeTwo
            // 
            lbTimeTwo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbTimeTwo.AutoSize = true;
            lbTimeTwo.Location = new Point(810, 586);
            lbTimeTwo.Name = "lbTimeTwo";
            lbTimeTwo.Size = new Size(34, 15);
            lbTimeTwo.TabIndex = 14;
            lbTimeTwo.Text = "Time";
            // 
            // lbTimeOne
            // 
            lbTimeOne.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbTimeOne.AutoSize = true;
            lbTimeOne.Location = new Point(757, 586);
            lbTimeOne.Name = "lbTimeOne";
            lbTimeOne.Size = new Size(34, 15);
            lbTimeOne.TabIndex = 13;
            lbTimeOne.Text = "Time";
            // 
            // btnReAnalyze
            // 
            btnReAnalyze.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReAnalyze.Location = new Point(919, 573);
            btnReAnalyze.Name = "btnReAnalyze";
            btnReAnalyze.Size = new Size(75, 23);
            btnReAnalyze.TabIndex = 15;
            btnReAnalyze.Text = "ReAnalyze";
            btnReAnalyze.UseVisualStyleBackColor = true;
            btnReAnalyze.Click += btnReAnalyze_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 606);
            Controls.Add(btnReAnalyze);
            Controls.Add(lbTimeTwo);
            Controls.Add(lbTimeOne);
            Controls.Add(lbPercentTwo);
            Controls.Add(lbPercentOne);
            Controls.Add(lbPercent);
            Controls.Add(comboInstruments);
            Controls.Add(chart1);
            Controls.Add(btnLoad);
            Controls.Add(dtTo);
            Controls.Add(dtFrom);
            Controls.Add(comboBox1);
            Name = "Main";
            Text = "Form1";
            Load += Main_Load;
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox comboBox1;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Button btnLoad;
        private InvestChart chart1;
        private ComboBox comboInstruments;
        private Label lbPercent;
        private Label lbPercentOne;
        private Label lbPercentTwo;
        private Label lbTimeTwo;
        private Label lbTimeOne;
        private Button btnReAnalyze;
    }
}
