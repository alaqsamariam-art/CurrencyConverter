using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    // شاشة أسعار العملات حسب التاريخ
    public partial class RatesView : UserControl
    {
        public RatesView()
        {
            InitializeComponent();
            Load += RatesView_Load;
        }

        private void RatesView_Load(object sender, EventArgs e)
        {
            RefreshView();
        }

        private void RefreshView()
        {
            dgvRates.Rows.Clear();

            string selectedDate = dtpDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var rows = Program.GetRateRows(selectedDate);

            if (rows.Count == 0)
            {
                lblCount.Text = "عدد العملات: 0";
                MessageBox.Show("لا توجد أسعار متاحة لهذا التاريخ.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var item in rows)
            {
                dgvRates.Rows.Add(item.Item1, item.Item2, item.Item3.ToString("0.0000", CultureInfo.InvariantCulture));
            }

            lblCount.Text = "عدد العملات: " + dgvRates.Rows.Count;
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "استيراد ملفات الأسعار";
                dialog.Filter = "JSON files (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    Program.Rates.ImportFiles(dialog.FileNames);
                    RefreshView();
                    MessageBox.Show("تم استيراد الملفات وتحديث الأسعار بنجاح.", "تم",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "فشل الاستيراد",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        private void dgvRates_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
