using System;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm : Form
    {
        private const string ValidUsername = "Admin";
        private const string ValidPassword = "123";
        private bool _isAuthenticated = false;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == ValidUsername && password == ValidPassword)
            {
                _isAuthenticated = true;
                MainForm mainForm = new MainForm(this);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "خطأ في تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_isAuthenticated)
            {
                Application.Exit();
            }
        }

        public void ResetForNewSession()
        {
            _isAuthenticated = false;
            txtUsername.Text = "Admin";
            txtPassword.Clear();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
