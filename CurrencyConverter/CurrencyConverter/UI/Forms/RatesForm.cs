using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// شاشة الأسعار (FR-12 إلى FR-17):
    /// • قائمة تواريخ (dd-MM-yyyy) — الاختيار يحدّث الجدول تلقائياً (FR-13)
    /// • الجدول: 3 أعمدة فقط (الرمز، العملة، السعر لكل دولار) — قراءة فقط (FR-14)
    /// • السعر بس 4 خانات عشرية (FR-15)
    /// • عرض عدد التواريخ وعدد العملات (FR-16)
    /// • رسالة مفهومة عند عدم وجود أسعار أو فشل قراءة ملف (FR-17)
    /// • زر استيراد ملفات JSON متعددة (FR-12)
    /// </summary>
    public partial class RatesForm : BaseChildForm
    {
        private readonly SessionContext _session = SessionContext.Instance;

        // تواريخ متاحة في الأرشيف (لإعادة بناء قائمة الاختيار عند كل تحديث)
        private List<DateTime> _availableDates = new List<DateTime>();

        public RatesForm()
        {
            InitializeComponent();

            cbDate.SelectedIndexChanged += (s, e) => FillGrid();
            btnImport.Click += btnImport_Click;
        }

        // ───────── البنية ─────────
        public override void RefreshView()
        {
            RefreshData();
        }

        private void RefreshData()
        {
            // نقل التواريخ إلى القائمة بتنسيق dd-MM-yyyy (FR-13)
            _availableDates = new List<DateTime>(_session.Archive.GetAvailableDates());

            cbDate.Items.Clear();
            foreach (DateTime d in _availableDates)
            {
                cbDate.Items.Add(d.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
            }

            if (_availableDates.Count == 0)
            {
                // FR-17: رسالة مفهومة بدل اختيار أو جدول فارغ
                lblInfo.Visible = true;
                lblInfo.Text = Messages.NoRatesAvailable;
                dgvRates.Rows.Clear();
                lblStatus.Text = "عدد التواريخ: 0 | عدد العملات: 0";
                cbDate.SelectedIndex = -1;
                return;
            }

            lblInfo.Visible = false;
            cbDate.SelectedIndex = 0;   // الاختيار الافتراضي = أول تاريخ متاح
            UpdateStatus();
            FillGrid();
        }

        private void UpdateStatus()
        {
            // FR-16: عدد التواريخ وعدد العملات
            int dateCount = _availableDates.Count;
            int currencyCount = 0;
            if (dateCount > 0 && _session.Archive.TryGetDay(_availableDates[0], out DailyRates day))
            {
                currencyCount = day.Count;
            }
            lblStatus.Text = string.Format(
                CultureInfo.InvariantCulture,
                "عدد التواريخ: {0} | عدد العملات: {1}",
                dateCount, currencyCount);
        }

        // ───────── الجدول ─────────
        private void FillGrid()
        {
            dgvRates.Rows.Clear();

            if (cbDate.SelectedIndex < 0 || cbDate.SelectedIndex >= _availableDates.Count)
                return;

            DateTime selectedDate = _availableDates[cbDate.SelectedIndex];
            if (!_session.Archive.TryGetDay(selectedDate, out DailyRates day))
                return;

            foreach (KeyValuePair<string, decimal> entry in day.GetRateEntries())
            {
                // الرمز، اسم العملة، السعر بس 4 خانات عشرية (FR-15)
                dgvRates.Rows.Add(new object[]
                {
                    entry.Key,
                    CurrencyCatalog.GetName(entry.Key),
                    entry.Value.ToString("F4", CultureInfo.InvariantCulture)
                });
            }
        }

        // ───────── الاستيراد (FR-12) ─────────
        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "اختيار ملفات JSON للاستيراد";
                dlg.Multiselect = true;
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;
                if (dlg.FileNames.Length == 0)
                    return;

                RateImportResult result = _session.Importer.ImportFiles(dlg.FileNames);

                if (result.HasSuccess || result.HasFailures)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine(Messages.ImportedSummary(result.SuccessCount, result.FailedCount));
                    foreach (string error in result.Errors)
                        sb.AppendLine(error);
                    MessageBox.Show(sb.ToString(), "نتيجة الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // تحديث الأرشيف وقائمة التواريخ (FR-12)
                RefreshData();
            }
        }
    }
}
