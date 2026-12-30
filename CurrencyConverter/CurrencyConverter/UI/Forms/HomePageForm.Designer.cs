namespace CurrencyConverter.UI.Forms
{
    partial class HomePageForm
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
            this.lblGreeting = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.cardRates = new System.Windows.Forms.Panel();
            this.lblRatesDesc = new System.Windows.Forms.Label();
            this.lblRatesTitle = new System.Windows.Forms.Label();
            this.cardConverter = new System.Windows.Forms.Panel();
            this.lblConverterDesc = new System.Windows.Forms.Label();
            this.lblConverterTitle = new System.Windows.Forms.Label();
            this.cardFavorites = new System.Windows.Forms.Panel();
            this.lblFavoritesDesc = new System.Windows.Forms.Label();
            this.lblFavoritesTitle = new System.Windows.Forms.Label();
            this.cardAnalysis = new System.Windows.Forms.Panel();
            this.lblAnalysisDesc = new System.Windows.Forms.Label();
            this.lblAnalysisTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.cardRates.SuspendLayout();
            this.cardConverter.SuspendLayout();
            this.cardFavorites.SuspendLayout();
            this.cardAnalysis.SuspendLayout();
            this.SuspendLayout();
            //
            // lblGreeting
            //
            this.lblGreeting.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGreeting.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblGreeting.ForeColor = global::CurrencyConverter.UI.AppTheme.Primary;
            this.lblGreeting.Location = new System.Drawing.Point(60, 55);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(920, 50);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblGreeting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDescription
            //
            this.lblDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDescription.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblDescription.Location = new System.Drawing.Point(60, 110);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(920, 55);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "تطبيق مكتبي لإدارة أسعار صرف العملات وتحويل المبالغ بينها وتحليل تغير الأسعار تاريخياً — يعمل دون إنترنت ودون قاعدة بيانات.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardRates
            //
            this.cardRates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cardRates.BackColor = System.Drawing.Color.White;
            this.cardRates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardRates.Controls.Add(this.lblRatesDesc);
            this.cardRates.Controls.Add(this.lblRatesTitle);
            this.cardRates.Location = new System.Drawing.Point(580, 195);
            this.cardRates.Name = "cardRates";
            this.cardRates.Size = new System.Drawing.Size(400, 130);
            this.cardRates.TabIndex = 2;
            //
            // lblRatesTitle
            //
            this.lblRatesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRatesTitle.ForeColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.lblRatesTitle.Location = new System.Drawing.Point(15, 15);
            this.lblRatesTitle.Name = "lblRatesTitle";
            this.lblRatesTitle.Size = new System.Drawing.Size(370, 30);
            this.lblRatesTitle.TabIndex = 0;
            this.lblRatesTitle.Text = "عرض أسعار العملات";
            this.lblRatesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblRatesDesc
            //
            this.lblRatesDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRatesDesc.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblRatesDesc.Location = new System.Drawing.Point(15, 50);
            this.lblRatesDesc.Name = "lblRatesDesc";
            this.lblRatesDesc.Size = new System.Drawing.Size(370, 65);
            this.lblRatesDesc.TabIndex = 1;
            this.lblRatesDesc.Text = "استعراض أسعار أي يوم متاح، واستيراد ملفات JSON جديدة مع التحقق من صحتها.";
            this.lblRatesDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardConverter
            //
            this.cardConverter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cardConverter.BackColor = System.Drawing.Color.White;
            this.cardConverter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardConverter.Controls.Add(this.lblConverterDesc);
            this.cardConverter.Controls.Add(this.lblConverterTitle);
            this.cardConverter.Location = new System.Drawing.Point(150, 195);
            this.cardConverter.Name = "cardConverter";
            this.cardConverter.Size = new System.Drawing.Size(400, 130);
            this.cardConverter.TabIndex = 3;
            //
            // lblConverterTitle
            //
            this.lblConverterTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblConverterTitle.ForeColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.lblConverterTitle.Location = new System.Drawing.Point(15, 15);
            this.lblConverterTitle.Name = "lblConverterTitle";
            this.lblConverterTitle.Size = new System.Drawing.Size(370, 30);
            this.lblConverterTitle.TabIndex = 0;
            this.lblConverterTitle.Text = "تحويل العملات";
            this.lblConverterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblConverterDesc
            //
            this.lblConverterDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblConverterDesc.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblConverterDesc.Location = new System.Drawing.Point(15, 50);
            this.lblConverterDesc.Name = "lblConverterDesc";
            this.lblConverterDesc.Size = new System.Drawing.Size(370, 65);
            this.lblConverterDesc.TabIndex = 1;
            this.lblConverterDesc.Text = "تحويل فوري بين أي عملتين باستخدام أحدث الأسعار، مع زر تبديل سريع.";
            this.lblConverterDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardFavorites
            //
            this.cardFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cardFavorites.BackColor = System.Drawing.Color.White;
            this.cardFavorites.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardFavorites.Controls.Add(this.lblFavoritesDesc);
            this.cardFavorites.Controls.Add(this.lblFavoritesTitle);
            this.cardFavorites.Location = new System.Drawing.Point(580, 345);
            this.cardFavorites.Name = "cardFavorites";
            this.cardFavorites.Size = new System.Drawing.Size(400, 130);
            this.cardFavorites.TabIndex = 4;
            //
            // lblFavoritesTitle
            //
            this.lblFavoritesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblFavoritesTitle.ForeColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.lblFavoritesTitle.Location = new System.Drawing.Point(15, 15);
            this.lblFavoritesTitle.Name = "lblFavoritesTitle";
            this.lblFavoritesTitle.Size = new System.Drawing.Size(370, 30);
            this.lblFavoritesTitle.TabIndex = 0;
            this.lblFavoritesTitle.Text = "التحويلات المفضلة";
            this.lblFavoritesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFavoritesDesc
            //
            this.lblFavoritesDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFavoritesDesc.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblFavoritesDesc.Location = new System.Drawing.Point(15, 50);
            this.lblFavoritesDesc.Name = "lblFavoritesDesc";
            this.lblFavoritesDesc.Size = new System.Drawing.Size(370, 65);
            this.lblFavoritesDesc.TabIndex = 1;
            this.lblFavoritesDesc.Text = "احفظ أزواج العملات المتكررة واستخدمها بنقرة واحدة دون اختيارها من جديد.";
            this.lblFavoritesDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardAnalysis
            //
            this.cardAnalysis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cardAnalysis.BackColor = System.Drawing.Color.White;
            this.cardAnalysis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAnalysis.Controls.Add(this.lblAnalysisDesc);
            this.cardAnalysis.Controls.Add(this.lblAnalysisTitle);
            this.cardAnalysis.Location = new System.Drawing.Point(150, 345);
            this.cardAnalysis.Name = "cardAnalysis";
            this.cardAnalysis.Size = new System.Drawing.Size(400, 130);
            this.cardAnalysis.TabIndex = 5;
            //
            // lblAnalysisTitle
            //
            this.lblAnalysisTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAnalysisTitle.ForeColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.lblAnalysisTitle.Location = new System.Drawing.Point(15, 15);
            this.lblAnalysisTitle.Name = "lblAnalysisTitle";
            this.lblAnalysisTitle.Size = new System.Drawing.Size(370, 30);
            this.lblAnalysisTitle.TabIndex = 0;
            this.lblAnalysisTitle.Text = "التحليل التاريخي";
            this.lblAnalysisTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAnalysisDesc
            //
            this.lblAnalysisDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAnalysisDesc.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblAnalysisDesc.Location = new System.Drawing.Point(15, 50);
            this.lblAnalysisDesc.Name = "lblAnalysisDesc";
            this.lblAnalysisDesc.Size = new System.Drawing.Size(370, 65);
            this.lblAnalysisDesc.TabIndex = 1;
            this.lblAnalysisDesc.Text = "رسم بياني وإحصائيات (أدنى، أعلى، متوسط) لسعر أي عملة مقابل الدولار.";
            this.lblAnalysisDesc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHint
            //
            this.lblHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHint.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblHint.Location = new System.Drawing.Point(60, 650);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(920, 30);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "اختر إحدى الخدمات من القائمة الجانبية على اليمين.";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // HomePageForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1040, 720);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.cardAnalysis);
            this.Controls.Add(this.cardFavorites);
            this.Controls.Add(this.cardConverter);
            this.Controls.Add(this.cardRates);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblGreeting);
            this.Name = "HomePageForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Text = "الرئيسية";
            this.cardRates.ResumeLayout(false);
            this.cardConverter.ResumeLayout(false);
            this.cardFavorites.ResumeLayout(false);
            this.cardAnalysis.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel cardRates;
        private System.Windows.Forms.Label lblRatesTitle;
        private System.Windows.Forms.Label lblRatesDesc;
        private System.Windows.Forms.Panel cardConverter;
        private System.Windows.Forms.Label lblConverterTitle;
        private System.Windows.Forms.Label lblConverterDesc;
        private System.Windows.Forms.Panel cardFavorites;
        private System.Windows.Forms.Label lblFavoritesTitle;
        private System.Windows.Forms.Label lblFavoritesDesc;
        private System.Windows.Forms.Panel cardAnalysis;
        private System.Windows.Forms.Label lblAnalysisTitle;
        private System.Windows.Forms.Label lblAnalysisDesc;
        private System.Windows.Forms.Label lblHint;
    }
}
