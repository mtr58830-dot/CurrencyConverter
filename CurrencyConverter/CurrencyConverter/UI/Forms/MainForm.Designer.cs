namespace CurrencyConverter.UI.Forms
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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAnalysis = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConverter = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnToggle = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // panelContent
            //
            this.panelContent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelContent.BackColor = global::CurrencyConverter.UI.AppTheme.Background;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1040, 720);
            this.panelContent.TabIndex = 0;
            //
            // panelSidebar
            //
            this.panelSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelSidebar.BackColor = global::CurrencyConverter.UI.AppTheme.Primary;
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnAnalysis);
            this.panelSidebar.Controls.Add(this.btnFavorites);
            this.panelSidebar.Controls.Add(this.btnConverter);
            this.panelSidebar.Controls.Add(this.btnRates);
            this.panelSidebar.Controls.Add(this.btnHome);
            this.panelSidebar.Controls.Add(this.panelHeader);
            this.panelSidebar.Location = new System.Drawing.Point(1040, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(240, 720);
            this.panelSidebar.TabIndex = 1;
            //
            // panelHeader
            //
            this.panelHeader.BackColor = global::CurrencyConverter.UI.AppTheme.PrimaryDark;
            this.panelHeader.Controls.Add(this.btnToggle);
            this.panelHeader.Controls.Add(this.lblBrand);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(240, 72);
            this.panelHeader.TabIndex = 0;
            //
            // lblBrand
            //
            this.lblBrand.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(56, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(170, 40);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "محوّل العملات";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnToggle
            //
            this.btnToggle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnToggle.FlatAppearance.BorderSize = 0;
            this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggle.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.btnToggle.ForeColor = System.Drawing.Color.White;
            this.btnToggle.Location = new System.Drawing.Point(8, 18);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(40, 36);
            this.btnToggle.TabIndex = 1;
            this.btnToggle.Text = "☰";
            this.btnToggle.UseVisualStyleBackColor = true;
            //
            // btnHome
            //
            this.btnHome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnHome.ForeColor = global::CurrencyConverter.UI.AppTheme.TextOnPrimary;
            this.btnHome.Location = new System.Drawing.Point(8, 88);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnHome.Size = new System.Drawing.Size(224, 44);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = true;
            //
            // btnRates
            //
            this.btnRates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRates.FlatAppearance.BorderSize = 0;
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnRates.ForeColor = global::CurrencyConverter.UI.AppTheme.TextOnPrimary;
            this.btnRates.Location = new System.Drawing.Point(8, 140);
            this.btnRates.Name = "btnRates";
            this.btnRates.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRates.Size = new System.Drawing.Size(224, 44);
            this.btnRates.TabIndex = 2;
            this.btnRates.Text = "أسعار العملات";
            this.btnRates.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRates.UseVisualStyleBackColor = true;
            //
            // btnConverter
            //
            this.btnConverter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConverter.FlatAppearance.BorderSize = 0;
            this.btnConverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConverter.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnConverter.ForeColor = global::CurrencyConverter.UI.AppTheme.TextOnPrimary;
            this.btnConverter.Location = new System.Drawing.Point(8, 192);
            this.btnConverter.Name = "btnConverter";
            this.btnConverter.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnConverter.Size = new System.Drawing.Size(224, 44);
            this.btnConverter.TabIndex = 3;
            this.btnConverter.Text = "تحويل العملات";
            this.btnConverter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConverter.UseVisualStyleBackColor = true;
            //
            // btnFavorites
            //
            this.btnFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnFavorites.ForeColor = global::CurrencyConverter.UI.AppTheme.TextOnPrimary;
            this.btnFavorites.Location = new System.Drawing.Point(8, 244);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnFavorites.Size = new System.Drawing.Size(224, 44);
            this.btnFavorites.TabIndex = 4;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFavorites.UseVisualStyleBackColor = true;
            //
            // btnAnalysis
            //
            this.btnAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalysis.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnAnalysis.ForeColor = global::CurrencyConverter.UI.AppTheme.TextOnPrimary;
            this.btnAnalysis.Location = new System.Drawing.Point(8, 296);
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAnalysis.Size = new System.Drawing.Size(224, 44);
            this.btnAnalysis.TabIndex = 5;
            this.btnAnalysis.Text = "التحليل التاريخي";
            this.btnAnalysis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnalysis.UseVisualStyleBackColor = true;
            //
            // btnLogout
            //
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.btnLogout.ForeColor = global::CurrencyConverter.UI.AppTheme.DangerOnPrimary;
            this.btnLogout.Location = new System.Drawing.Point(8, 364);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLogout.Size = new System.Drawing.Size(224, 44);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1024, 640);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام تحويل العملات";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.panelSidebar.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnToggle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnConverter;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnAnalysis;
        private System.Windows.Forms.Button btnLogout;
    }
}
