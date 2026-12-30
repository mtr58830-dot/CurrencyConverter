namespace CurrencyConverter.UI.Forms
{
    partial class AnalysisForm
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblFromLabel = new System.Windows.Forms.Label();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblToLabel = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.lblCurrencyLabel = new System.Windows.Forms.Label();
            this.cbCurrency = new System.Windows.Forms.ComboBox();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.chartAnalysis = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblInfo.SuspendLayout();
            this.SuspendLayout();
            //
            // lblInfo
            //
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.ForeColor = global::CurrencyConverter.UI.AppTheme.DangerOnPrimary;
            this.lblInfo.Location = new System.Drawing.Point(60, 25);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(920, 25);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "لا توجد بيانات في الفترة المحددة.";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInfo.Visible = false;
            //
            // lblFromLabel
            //
            this.lblFromLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFromLabel.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblFromLabel.Location = new System.Drawing.Point(60, 80);
            this.lblFromLabel.Name = "lblFromLabel";
            this.lblFromLabel.Size = new System.Drawing.Size(80, 25);
            this.lblFromLabel.TabIndex = 1;
            this.lblFromLabel.Text = "من";
            this.lblFromLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtFrom
            //
            this.dtFrom.CustomFormat = "dd-MM-yyyy";
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtFrom.Location = new System.Drawing.Point(160, 80);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(150, 28);
            this.dtFrom.TabIndex = 2;
            //
            // lblToLabel
            //
            this.lblToLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToLabel.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblToLabel.Location = new System.Drawing.Point(330, 80);
            this.lblToLabel.Name = "lblToLabel";
            this.lblToLabel.Size = new System.Drawing.Size(80, 25);
            this.lblToLabel.TabIndex = 3;
            this.lblToLabel.Text = "إلى";
            this.lblToLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtTo
            //
            this.dtTo.CustomFormat = "dd-MM-yyyy";
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtTo.Location = new System.Drawing.Point(420, 80);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(150, 28);
            this.dtTo.TabIndex = 4;
            //
            // lblCurrencyLabel
            //
            this.lblCurrencyLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCurrencyLabel.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblCurrencyLabel.Location = new System.Drawing.Point(60, 140);
            this.lblCurrencyLabel.Name = "lblCurrencyLabel";
            this.lblCurrencyLabel.Size = new System.Drawing.Size(150, 25);
            this.lblCurrencyLabel.TabIndex = 5;
            this.lblCurrencyLabel.Text = "العملة";
            this.lblCurrencyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbCurrency
            //
            this.cbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCurrency.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbCurrency.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.cbCurrency.FormattingEnabled = false;
            this.cbCurrency.Location = new System.Drawing.Point(220, 140);
            this.cbCurrency.Name = "cbCurrency";
            this.cbCurrency.Size = new System.Drawing.Size(200, 28);
            this.cbCurrency.TabIndex = 6;
            //
            // btnAnalyze
            //
            this.btnAnalyze.BackColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.btnAnalyze.FlatAppearance.BorderSize = 0;
            this.btnAnalyze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalyze.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnalyze.ForeColor = System.Drawing.Color.White;
            this.btnAnalyze.Location = new System.Drawing.Point(460, 140);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(120, 28);
            this.btnAnalyze.TabIndex = 7;
            this.btnAnalyze.Text = "تحليل";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblStatus.Location = new System.Drawing.Point(60, 190);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(920, 25);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "عدد الأيام: 0 | الأدنى: — | الأعلى: — | المتوسط: —";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chartAnalysis
            //
            this.chartAnalysis.Location = new System.Drawing.Point(60, 230);
            this.chartAnalysis.Name = "chartAnalysis";
            this.chartAnalysis.Size = new System.Drawing.Size(920, 440);
            //
            // AnalysisForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1040, 720);
            this.Controls.Add(this.chartAnalysis);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.cbCurrency);
            this.Controls.Add(this.lblCurrencyLabel);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.lblToLabel);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.lblFromLabel);
            this.Controls.Add(this.lblInfo);
            this.Name = "AnalysisForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Text = "التحليل التاريخي";
            this.lblInfo.ResumeLayout(false);
            this.chartAnalysis.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblFromLabel;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label lblToLabel;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label lblCurrencyLabel;
        private System.Windows.Forms.ComboBox cbCurrency;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAnalysis;
    }
}
