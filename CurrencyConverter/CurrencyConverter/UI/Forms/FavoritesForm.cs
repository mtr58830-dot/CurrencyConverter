using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// شاشة المفضلة (FR-25 إلى FR-28):
    /// • جدول عمودين فقط (من، إلى) — قراءة فقط (FR-25)
    /// • زر "استخدام الزوج" → يفتح التحويل ويحدد الزوج (FR-26)
    /// • النقر المزدوج = نفس الزر؛ تجاهل النقر على رؤوس الأعمدين (FR-27)
    /// • زر "حذف المحدد" → تحديث الجدول (FR-28)
    /// </summary>
    public partial class FavoritesForm : BaseChildForm
    {
        private readonly SessionContext _session = SessionContext.Instance;

        public FavoritesForm()
        {
            InitializeComponent();

            dgvFavorites.DoubleClick += dgvFavorites_DoubleClick;
            btnUse.Click += btnUse_Click;
            btnDelete.Click += btnDelete_Click;
            RefreshView();
        }

        // ───────── البنية ─────────
        public override void RefreshView()
        {
            dgvFavorites.Rows.Clear();

            foreach (Tuple<string, string> pair in _session.Favorites.GetPairs())
            {
                dgvFavorites.Rows.Add(new object[] { pair.Item1, pair.Item2 });
            }
        }

        // ───────── أزرار ─────────
        private void btnUse_Click(object sender, EventArgs e)
        {
            int row = dgvFavorites.SelectedRows.Count > 0 ? dgvFavorites.SelectedRows[0].Index : 0;
            if (row < 0 || row >= dgvFavorites.Rows.Count)
                return;

            string from = dgvFavorites.Rows[row].Cells[0].Value?.ToString();
            string to = dgvFavorites.Rows[row].Cells[1].Value?.ToString();
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return;

            // FR-26: فتح التحويل وتحديد الزوج (مع أحدث الأسعار — يتم داخل ConverterForm)
            if (Navigator != null)
            {
                Navigator.OpenConverter(from, to);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
                return;

            int row = dgvFavorites.SelectedRows[0].Index;
            if (row < 0 || row >= dgvFavorites.Rows.Count)
                return;

            string from = dgvFavorites.Rows[row].Cells[0].Value?.ToString();
            string to = dgvFavorites.Rows[row].Cells[1].Value?.ToString();
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return;

            _session.Favorites.Remove(from, to);
            RefreshView();
        }

        private void dgvFavorites_DoubleClick(object sender, EventArgs e)
        {
            // FR-27: النقر المزدوج = نفس الزر "استخدام الزوج"
            int row = dgvFavorites.CurrentCell != null ? dgvFavorites.CurrentCell.RowIndex : -1;
            if (row < 0 || row >= dgvFavorites.Rows.Count)
                return;

            string from = dgvFavorites.Rows[row].Cells[0].Value?.ToString();
            string to = dgvFavorites.Rows[row].Cells[1].Value?.ToString();
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to))
                return;

            if (Navigator != null)
            {
                Navigator.OpenConverter(from, to);
            }
        }
    }
}
