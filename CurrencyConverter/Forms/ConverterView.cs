using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverter.Models;

namespace CurrencyConverter.Forms
{
    // شاشة تحويل العملات: تستخدم أحدث ملف أسعار فقط
    public partial class ConverterView : UserControl
    {
        public ConverterView()
        {
            InitializeComponent();
            Load += ConverterView_Load;
        }

        private void ConverterView_Load(object sender, EventArgs e)
        {
            RefreshCurrencies();
        }

        public void RefreshCurrencies()
        {
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            RateRecord latest = Program.Rates.GetLatestRecord();
            if (latest == null)
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: لا توجد بيانات";
                lblRateInfo.Text = "";
                return;
            }

            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + DateTime.ParseExact(latest.date, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd-MM-yyyy");

            foreach (var code in latest.rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            SelectDefault("USD", cmbFrom);
            SelectDefault("ILS", cmbTo);

            UpdateRateInfo();
            CalculateResult();
        }

        public void SetPair(string from, string to)
        {
            RefreshCurrencies();

            if (cmbFrom.Items.Contains(from))
                cmbFrom.SelectedItem = from;
            if (cmbTo.Items.Contains(to))
                cmbTo.SelectedItem = to;

            UpdateRateInfo();
            CalculateResult();
        }

        private void SelectDefault(string code, ComboBox combo)
        {
            if (combo.Items.Contains(code))
                combo.SelectedItem = code;
            else if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;

            UpdateRateInfo();
            CalculateResult();
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                MessageBox.Show("اختر العملتين أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool added = Program.AddFavorite(from, to);
            if (added)
                MessageBox.Show("تمت إضافة الزوج إلى المفضلة.", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("هذا الزوج موجود مسبقاً في المفضلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRateInfo();
            CalculateResult();
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRateInfo();
            CalculateResult();
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void UpdateRateInfo()
        {
            RateRecord latest = Program.Rates.GetLatestRecord();
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (latest == null || string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                lblRateInfo.Text = "";
                return;
            }

            decimal fromRate = latest.rates[from];
            decimal toRate = latest.rates[to];
            decimal oneUnit = toRate / fromRate;
            lblRateInfo.Text = "1 " + from + " = " + oneUnit.ToString("0.000000", CultureInfo.InvariantCulture) + " " + to;
        }

        private void CalculateResult()
        {
            RateRecord latest = Program.Rates.GetLatestRecord();
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (latest == null || string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
            {
                txtResult.Text = "";
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) &&
                !decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
            {
                txtResult.Text = "";
                return;
            }

            if (amount < 0)
            {
                txtResult.Text = "";
                return;
            }

            try
            {
                decimal fromRate = latest.rates[from];
                decimal toRate = latest.rates[to];
                decimal result = Program.Convert(amount, fromRate, toRate);
                txtResult.Text = result.ToString("0.0000", CultureInfo.InvariantCulture) + " " + to;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
