using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;

namespace CurrencyConverter.Forms
{
    // شاشة التحليل التاريخي: تغير سعر عملة مقابل الدولار خلال فترة
    public partial class AnalysisView : UserControl
    {
        public AnalysisView()
        {
            InitializeComponent();
            Load += AnalysisView_Load;
        }

        private void AnalysisView_Load(object sender, EventArgs e)
        {
            SetupChart();
            LoadCurrencies();
            SetDefaultDates();
            ShowChart();
        }

        private void SetupChart()
        {
            chartRates.Series.Clear();
            chartRates.ChartAreas.Clear();

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "السعر لكل دولار";
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartRates.ChartAreas.Add(area);

            Series series = new Series("Rates");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;
            series.IsValueShownAsLabel = true;
            series.XValueType = ChartValueType.String;
            chartRates.Series.Add(series);
        }

        public void LoadCurrencies()
        {
            cmbCurrency.Items.Clear();
            RateRecord latest = Program.Rates.GetLatestRecord();
            if (latest == null) return;

            foreach (var code in latest.rates.Keys)
            {
                if (code != "USD")
                    cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;
        }

        private void SetDefaultDates()
        {
            var dates = Program.Rates.GetAvailableDates();
            if (dates.Count == 0) return;

            DateTime min = DateTime.ParseExact(dates.First(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DateTime max = DateTime.ParseExact(dates.Last(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            dtpFrom.Value = min;
            dtpTo.Value = max;
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            ShowChart();
        }

        private void ShowChart()
        {
            Series series = chartRates.Series[0];
            series.Points.Clear();
            series.LegendText = "";
            lblStats.Text = "";

            string currency = cmbCurrency.SelectedItem as string;
            if (string.IsNullOrEmpty(currency))
            {
                MessageBox.Show("اختر العملة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو يساوي تاريخ النهاية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<KeyValuePair<string, decimal>> points = new List<KeyValuePair<string, decimal>>();
            SortedList<string, RateRecord> archive = Program.Rates.GetArchive();

            foreach (var kv in archive)
            {
                DateTime d = DateTime.ParseExact(kv.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                if (d >= from && d <= to)
                {
                    if (kv.Value.rates != null && kv.Value.rates.ContainsKey(currency))
                    {
                        points.Add(new KeyValuePair<string, decimal>(kv.Key, kv.Value.rates[currency]));
                    }
                }
            }

            if (points.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لهذه العملة ضمن الفترة المحددة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var p in points)
            {
                string label = DateTime.ParseExact(p.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd-MM");
                int pointIndex = series.Points.AddXY(label, (double)p.Value);
                series.Points[pointIndex].Label = p.Value.ToString("0.0000", CultureInfo.InvariantCulture);
            }

            series.LegendText = currency;
            chartRates.ChartAreas[0].AxisY.Title = "سعر " + currency + " لكل 1 دولار";
            chartRates.ChartAreas[0].RecalculateAxesScale();

            decimal minRate = points.Min(p => p.Value);
            decimal maxRate = points.Max(p => p.Value);
            decimal avg = points.Average(p => p.Value);

            lblStats.Text = "عدد الأيام: " + points.Count +
                            " | الأدنى: " + minRate.ToString("0.0000", CultureInfo.InvariantCulture) +
                            " | الأعلى: " + maxRate.ToString("0.0000", CultureInfo.InvariantCulture) +
                            " | المتوسط: " + avg.ToString("0.0000", CultureInfo.InvariantCulture);
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
