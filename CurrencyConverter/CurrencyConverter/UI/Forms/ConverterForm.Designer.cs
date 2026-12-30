namespace CurrencyConverter.UI.Forms
{
    partial class ConverterForm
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
            this.lblUnitRate = new System.Windows.Forms.Label();
            this.lblFromLabel = new System.Windows.Forms.Label();
            this.comboFrom = new System.Windows.Forms.ComboBox();
            this.lblToLabel = new System.Windows.Forms.Label();
            this.comboTo = new System.Windows.Forms.ComboBox();
            this.lblAmountLabel = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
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
            this.lblInfo.Text = "لا توجد أسعار متاحة.";
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInfo.Visible = false;
            //
            // lblUnitRate
            //
            this.lblUnitRate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUnitRate.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblUnitRate.Location = new System.Drawing.Point(60, 60);
            this.lblUnitRate.Name = "lblUnitRate";
            this.lblUnitRate.Size = new System.Drawing.Size(920, 25);
            this.lblUnitRate.TabIndex = 1;
            this.lblUnitRate.Text = "";
            this.lblUnitRate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFromLabel
            //
            this.lblFromLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFromLabel.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblFromLabel.Location = new System.Drawing.Point(60, 110);
            this.lblFromLabel.Name = "lblFromLabel";
            this.lblFromLabel.Size = new System.Drawing.Size(80, 25);
            this.lblFromLabel.TabIndex = 2;
            this.lblFromLabel.Text = "من";
            this.lblFromLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // comboFrom
            //
            this.comboFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboFrom.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.comboFrom.FormattingEnabled = false;
            this.comboFrom.Location = new System.Drawing.Point(160, 110);
            this.comboFrom.Name = "comboFrom";
            this.comboFrom.Size = new System.Drawing.Size(200, 28);
            this.comboFrom.TabIndex = 3;
            //
            // lblToLabel
            //
            this.lblToLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblToLabel.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblToLabel.Location = new System.Drawing.Point(460, 110);
            this.lblToLabel.Name = "lblToLabel";
            this.lblToLabel.Size = new System.Drawing.Size(80, 25);
            this.lblToLabel.TabIndex = 4;
            this.lblToLabel.Text = "إلى";
            this.lblToLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // comboTo
            //
            this.comboTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboTo.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.comboTo.FormattingEnabled = false;
            this.comboTo.Location = new System.Drawing.Point(560, 110);
            this.comboTo.Name = "comboTo";
            this.comboTo.Size = new System.Drawing.Size(200, 28);
            this.comboTo.TabIndex = 5;
            //
            // lblAmountLabel
            //
            this.lblAmountLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAmountLabel.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblAmountLabel.Location = new System.Drawing.Point(60, 160);
            this.lblAmountLabel.Name = "lblAmountLabel";
            this.lblAmountLabel.Size = new System.Drawing.Size(150, 25);
            this.lblAmountLabel.TabIndex = 6;
            this.lblAmountLabel.Text = "المبلغ";
            this.lblAmountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtAmount
            //
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAmount.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.txtAmount.Location = new System.Drawing.Point(220, 160);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(150, 28);
            this.txtAmount.TabIndex = 7;
            //
            // btnSwap
            //
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.btnSwap.ForeColor = System.Drawing.Color.White;
            this.btnSwap.Location = new System.Drawing.Point(400, 160);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(60, 28);
            this.btnSwap.TabIndex = 8;
            this.btnSwap.Text = "⇄";
            this.btnSwap.UseVisualStyleBackColor = true;
            this.btnSwap.Click += new System.EventHandler(this.SwapCurrencies);
            //
            // btnConvert
            //
            this.btnConvert.BackColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(470, 160);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(120, 28);
            this.btnConvert.TabIndex = 9;
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            //
            // lblResult
            //
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblResult.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.lblResult.Location = new System.Drawing.Point(60, 205);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(920, 25);
            this.lblResult.TabIndex = 10;
            this.lblResult.Text = "";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ConverterForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1040, 720);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmountLabel);
            this.Controls.Add(this.comboTo);
            this.Controls.Add(this.lblToLabel);
            this.Controls.Add(this.comboFrom);
            this.Controls.Add(this.lblFromLabel);
            this.Controls.Add(this.lblUnitRate);
            this.Controls.Add(this.lblInfo);
            this.Name = "ConverterForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Text = "تحويل العملات";
            this.lblInfo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblUnitRate;
        private System.Windows.Forms.Label lblFromLabel;
        private System.Windows.Forms.ComboBox comboFrom;
        private System.Windows.Forms.Label lblToLabel;
        private System.Windows.Forms.ComboBox comboTo;
        private System.Windows.Forms.Label lblAmountLabel;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblResult;
    }
}
