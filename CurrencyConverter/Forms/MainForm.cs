using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private LoginForm _loginForm;
        private RatesView _ratesView;
        private ConverterView _converterView;
        private FavoritesView _favoritesView;
        private AnalysisView _analysisView;

        public MainForm(LoginForm loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;

            _ratesView = new RatesView();
            _ratesView.Dock = DockStyle.Fill;
            _ratesView.Visible = false;
            contentArea.Controls.Add(_ratesView);

            _converterView = new ConverterView();
            _converterView.Dock = DockStyle.Fill;
            _converterView.Visible = false;
            contentArea.Controls.Add(_converterView);

            _favoritesView = new FavoritesView();
            _favoritesView.Dock = DockStyle.Fill;
            _favoritesView.Visible = false;
            _favoritesView.UsePairRequested += FavoritesView_UsePairRequested;
            contentArea.Controls.Add(_favoritesView);

            _analysisView = new AnalysisView();
            _analysisView.Dock = DockStyle.Fill;
            _analysisView.Visible = false;
            contentArea.Controls.Add(_analysisView);

            Program.LoadRates();

            SetActiveButton(btnHome);
            ShowHome();
        }

        private void HideAllContent()
        {
            contentHome.Visible = false;
            contentPlaceholder.Visible = false;
            if (_ratesView != null) _ratesView.Visible = false;
            if (_converterView != null) _converterView.Visible = false;
            if (_favoritesView != null) _favoritesView.Visible = false;
            if (_analysisView != null) _analysisView.Visible = false;
        }

        private void ShowHome()
        {
            HideAllContent();
            contentHome.Visible = true;
            SetActiveButton(btnHome);
        }

        private void SetActiveButton(Button active)
        {
            Button[] buttons = { btnHome, btnRates, btnConvert, btnFavorites, btnHistory, btnLogout };
            foreach (Button b in buttons)
            {
                if (b == active)
                {
                    b.BackColor = Color.LightSkyBlue;
                    b.ForeColor = Color.Navy;
                    b.FlatAppearance.BorderSize = 0;
                }
                else
                {
                    b.BackColor = Color.Transparent;
                    b.ForeColor = Color.White;
                    b.FlatAppearance.BorderSize = 0;
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRates);
            HideAllContent();
            _ratesView.Visible = true;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnConvert);
            HideAllContent();
            _converterView.RefreshCurrencies();
            _converterView.Visible = true;
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnFavorites);
            HideAllContent();
            _favoritesView.RefreshFavorites();
            _favoritesView.Visible = true;
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHistory);
            HideAllContent();
            _analysisView.LoadCurrencies();
            _analysisView.Visible = true;
        }

        private void FavoritesView_UsePairRequested(string from, string to)
        {
            // فتح شاشة التحويل مع الزوج المحدد (باستخدام أحدث الأسعار)
            SetActiveButton(btnConvert);
            HideAllContent();
            _converterView.SetPair(from, to);
            _converterView.Visible = true;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Program.Logout();

            if (_loginForm != null)
            {
                _loginForm.ResetForNewSession();
                _loginForm.Show();
            }
            this.Close();
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            ToggleMenu();
        }

        private void lblMenuTitle_DoubleClick(object sender, EventArgs e)
        {
            ToggleMenu();
        }

        private void ToggleMenu()
        {
            bool collapse = sidebar.Width > 80;
            sidebar.Width = collapse ? 70 : 223;
            btnToggleMenu.Text = collapse ? "»" : "« طي القائمة";
            lblMenuTitle.Visible = !collapse;
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}
