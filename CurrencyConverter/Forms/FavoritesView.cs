using System;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    // شاشة المفضلة: تعرض أزواج العملات المحفوظة في الذاكرة
    public partial class FavoritesView : UserControl
    {
        public event Action<string, string> UsePairRequested;

        public FavoritesView()
        {
            InitializeComponent();
            Load += FavoritesView_Load;
        }

        private void FavoritesView_Load(object sender, EventArgs e)
        {
            RefreshFavorites();
        }

        public void RefreshFavorites()
        {
            dgvFavorites.Rows.Clear();

            foreach (Tuple<string, string> pair in Program.Favorites)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private bool GetSelectedPair(out string from, out string to)
        {
            from = "";
            to = "";

            if (dgvFavorites.CurrentRow == null || dgvFavorites.CurrentRow.Index < 0)
            {
                MessageBox.Show("اختر زوجاً أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            from = Convert.ToString(dgvFavorites.CurrentRow.Cells[0].Value);
            to = Convert.ToString(dgvFavorites.CurrentRow.Cells[1].Value);

            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return false;

            return true;
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string from;
            string to;
            if (!GetSelectedPair(out from, out to)) return;

            Program.RemoveFavorite(from, to);
            RefreshFavorites();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UseSelectedPair();
        }

        private void UseSelectedPair()
        {
            string from;
            string to;
            if (!GetSelectedPair(out from, out to)) return;

            if (UsePairRequested != null)
                UsePairRequested(from, to);
        }

        private void lblHint_Click(object sender, EventArgs e)
        {

        }
    }
}
