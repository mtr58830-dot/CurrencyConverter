namespace CurrencyConverter.UI.Forms
{
    partial class RatesForm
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbDate = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.lblInfo.SuspendLayout();
            this.dgvRates.SuspendLayout();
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
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.ForeColor = global::CurrencyConverter.UI.AppTheme.TextMuted;
            this.lblStatus.Location = new System.Drawing.Point(60, 60);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(920, 25);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "عدد التواريخ: 0 | عدد العملات: 0";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbDate
            //
            this.cbDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbDate.ForeColor = global::CurrencyConverter.UI.AppTheme.TextDark;
            this.cbDate.FormattingEnabled = false;
            this.cbDate.Location = new System.Drawing.Point(60, 110);
            this.cbDate.Name = "cbDate";
            this.cbDate.Size = new System.Drawing.Size(300, 28);
            this.cbDate.TabIndex = 2;
            //
            // btnImport
            //
            this.btnImport.FlatAppearance.BorderSize = 0;
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(370, 110);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(200, 28);
            this.btnImport.TabIndex = 3;
            this.btnImport.Text = "استيراد ملفات JSON";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            //
            // dgvRates
            //
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn());
            this.dgvRates.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn());
            this.dgvRates.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn());
            this.dgvRates.Columns[0].HeaderText = "الرمز";
            this.dgvRates.Columns[1].HeaderText = "العملة";
            this.dgvRates.Columns[2].HeaderText = "السعر (لكل دولار)";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.Size = new System.Drawing.Size(920, 545);
            this.dgvRates.TabIndex = 4;
            this.dgvRates.Location = new System.Drawing.Point(60, 150);
            //
            // RatesForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1040, 720);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.cbDate);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblInfo);
            this.Name = "RatesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Text = "أسعار العملات";
            this.lblInfo.ResumeLayout(false);
            this.dgvRates.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbDate;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.DataGridView dgvRates;
    }
}
