namespace CurrencyConverter.UI.Forms
{
    partial class FavoritesForm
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
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.btnUse = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvFavorites.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvFavorites
            //
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.ColumnHeadersVisible = true;
            this.dgvFavorites.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn());
            this.dgvFavorites.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn());
            this.dgvFavorites.Columns[0].HeaderText = "من";
            this.dgvFavorites.Columns[1].HeaderText = "إلى";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.Size = new System.Drawing.Size(920, 545);
            this.dgvFavorites.TabIndex = 0;
            this.dgvFavorites.Location = new System.Drawing.Point(60, 60);
            //
            // btnUse
            //
            this.btnUse.BackColor = global::CurrencyConverter.UI.AppTheme.Accent;
            this.btnUse.FlatAppearance.BorderSize = 0;
            this.btnUse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnUse.ForeColor = System.Drawing.Color.White;
            this.btnUse.Location = new System.Drawing.Point(60, 610);
            this.btnUse.Name = "btnUse";
            this.btnUse.Size = new System.Drawing.Size(200, 28);
            this.btnUse.TabIndex = 1;
            this.btnUse.Text = "استخدام الزوج";
            this.btnUse.UseVisualStyleBackColor = true;
            this.btnUse.Click += new System.EventHandler(this.btnUse_Click);
            //
            // btnDelete
            //
            this.btnDelete.BackColor = global::CurrencyConverter.UI.AppTheme.Primary;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(280, 610);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(200, 28);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // FavoritesForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1040, 720);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUse);
            this.Controls.Add(this.dgvFavorites);
            this.Name = "FavoritesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Text = "المفضلة";
            this.dgvFavorites.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnDelete;
    }
}
