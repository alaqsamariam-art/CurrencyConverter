namespace CurrencyConverter.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.sidebar = new System.Windows.Forms.Panel();
            this.btnToggleMenu = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.contentArea = new System.Windows.Forms.Panel();
            this.contentHome = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.contentPlaceholder = new System.Windows.Forms.Panel();
            this.lblPlaceholderTitle = new System.Windows.Forms.Label();
            this.sidebar.SuspendLayout();
            this.contentArea.SuspendLayout();
            this.contentHome.SuspendLayout();
            this.contentPlaceholder.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(78)))));
            this.sidebar.Controls.Add(this.btnToggleMenu);
            this.sidebar.Controls.Add(this.btnLogout);
            this.sidebar.Controls.Add(this.btnHistory);
            this.sidebar.Controls.Add(this.btnFavorites);
            this.sidebar.Controls.Add(this.btnConvert);
            this.sidebar.Controls.Add(this.btnRates);
            this.sidebar.Controls.Add(this.btnHome);
            this.sidebar.Controls.Add(this.lblMenuTitle);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(223, 488);
            this.sidebar.TabIndex = 0;
            // 
            // btnToggleMenu
            // 
            this.btnToggleMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(70)))), ((int)(((byte)(120)))));
            this.btnToggleMenu.FlatAppearance.BorderSize = 0;
            this.btnToggleMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleMenu.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnToggleMenu.ForeColor = System.Drawing.Color.White;
            this.btnToggleMenu.Location = new System.Drawing.Point(17, 380);
            this.btnToggleMenu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnToggleMenu.Name = "btnToggleMenu";
            this.btnToggleMenu.Size = new System.Drawing.Size(189, 36);
            this.btnToggleMenu.TabIndex = 7;
            this.btnToggleMenu.Text = "« طي القائمة";
            this.btnToggleMenu.UseVisualStyleBackColor = false;
            this.btnToggleMenu.Click += new System.EventHandler(this.btnToggleMenu_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(17, 293);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(189, 40);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(17, 252);
            this.btnHistory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(189, 37);
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.Transparent;
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnFavorites.ForeColor = System.Drawing.Color.White;
            this.btnFavorites.Location = new System.Drawing.Point(17, 207);
            this.btnFavorites.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(189, 37);
            this.btnFavorites.TabIndex = 4;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.Transparent;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(17, 162);
            this.btnConvert.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(189, 37);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = "تحويل العملات";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnRates
            // 
            this.btnRates.BackColor = System.Drawing.Color.Transparent;
            this.btnRates.FlatAppearance.BorderSize = 0;
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnRates.ForeColor = System.Drawing.Color.White;
            this.btnRates.Location = new System.Drawing.Point(17, 118);
            this.btnRates.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(189, 37);
            this.btnRates.TabIndex = 2;
            this.btnRates.Text = "أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = false;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 11F);
            this.btnHome.ForeColor = System.Drawing.Color.Navy;
            this.btnHome.Location = new System.Drawing.Point(17, 73);
            this.btnHome.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(189, 37);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(78)))));
            this.lblMenuTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMenuTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.White;
            this.lblMenuTitle.Location = new System.Drawing.Point(0, 0);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(223, 57);
            this.lblMenuTitle.TabIndex = 0;
            this.lblMenuTitle.Text = "القائمة";
            this.lblMenuTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuTitle.DoubleClick += new System.EventHandler(this.lblMenuTitle_DoubleClick);
            // 
            // contentArea
            // 
            this.contentArea.BackColor = System.Drawing.Color.WhiteSmoke;
            this.contentArea.Controls.Add(this.contentHome);
            this.contentArea.Controls.Add(this.contentPlaceholder);
            this.contentArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentArea.Location = new System.Drawing.Point(0, 0);
            this.contentArea.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.contentArea.Name = "contentArea";
            this.contentArea.Size = new System.Drawing.Size(857, 488);
            this.contentArea.TabIndex = 1;
            // 
            // contentHome
            // 
            this.contentHome.Controls.Add(this.lblHint);
            this.contentHome.Controls.Add(this.lblDescription);
            this.contentHome.Controls.Add(this.lblWelcome);
            this.contentHome.Controls.Add(this.lblMainTitle);
            this.contentHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentHome.Location = new System.Drawing.Point(0, 0);
            this.contentHome.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.contentHome.Name = "contentHome";
            this.contentHome.Size = new System.Drawing.Size(857, 488);
            this.contentHome.TabIndex = 0;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Italic);
            this.lblHint.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblHint.Location = new System.Drawing.Point(367, 216);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(246, 18);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblDescription.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescription.Location = new System.Drawing.Point(274, 170);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(340, 19);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Tahoma", 16F);
            this.lblWelcome.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblWelcome.Location = new System.Drawing.Point(300, 118);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(315, 27);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcome.Click += new System.EventHandler(this.lblWelcome_Click);
            // 
            // lblMainTitle
            // 
            this.lblMainTitle.AutoSize = true;
            this.lblMainTitle.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(78)))));
            this.lblMainTitle.Location = new System.Drawing.Point(317, 44);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(311, 39);
            this.lblMainTitle.TabIndex = 0;
            this.lblMainTitle.Text = "نظام تحويل العملات";
            // 
            // contentPlaceholder
            // 
            this.contentPlaceholder.Controls.Add(this.lblPlaceholderTitle);
            this.contentPlaceholder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPlaceholder.Location = new System.Drawing.Point(0, 0);
            this.contentPlaceholder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.contentPlaceholder.Name = "contentPlaceholder";
            this.contentPlaceholder.Size = new System.Drawing.Size(857, 488);
            this.contentPlaceholder.TabIndex = 2;
            this.contentPlaceholder.Visible = false;
            // 
            // lblPlaceholderTitle
            // 
            this.lblPlaceholderTitle.AutoSize = true;
            this.lblPlaceholderTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblPlaceholderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(78)))));
            this.lblPlaceholderTitle.Location = new System.Drawing.Point(69, 73);
            this.lblPlaceholderTitle.Name = "lblPlaceholderTitle";
            this.lblPlaceholderTitle.Size = new System.Drawing.Size(112, 33);
            this.lblPlaceholderTitle.TabIndex = 0;
            this.lblPlaceholderTitle.Text = "الصفحة";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(857, 488);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.contentArea);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام تحويل العملات";
            this.sidebar.ResumeLayout(false);
            this.contentArea.ResumeLayout(false);
            this.contentHome.ResumeLayout(false);
            this.contentHome.PerformLayout();
            this.contentPlaceholder.ResumeLayout(false);
            this.contentPlaceholder.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnToggleMenu;
        private System.Windows.Forms.Panel contentArea;
        private System.Windows.Forms.Panel contentHome;
        private System.Windows.Forms.Label lblMainTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Panel contentPlaceholder;
        private System.Windows.Forms.Label lblPlaceholderTitle;
    }
}
