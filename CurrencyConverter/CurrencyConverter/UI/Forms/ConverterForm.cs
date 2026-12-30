using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// شاشة التحويل العملات (FR-18 إلى FR-24):
    /// • قائمتان "من/إلى" برموز العملات في آخر يوم فقط (FR-18)
    /// • المبلغ رقمي غير سالب؛ الناتج للقراءة فقط (FR-19)
    /// • زر التبديل يعيد الحساب فوراً (FR-20)
    /// • زر التحويل: تحقق + حساب + عرض، وإعادة الحساب تلقائياً عند تغيير أي مدخل (FR-21)
    /// • إضافة الزوج فقط إلى المفضلة (FR-22)
    /// • عرض أحدث تاريخ + سعر وحدة واحدة من العملة المصدر (FR-23)
    /// </summary>
    public partial class ConverterForm : BaseChildForm
    {
        private readonly SessionContext _session = SessionContext.Instance;

        // آخر يوم في الأرشيف (للإحصاءات ومعلومات الوحدة)
        private DailyRates _latestDay;

        public ConverterForm()
        {
            InitializeComponent();

            txtAmount.TextChanged += (s, e) => UpdateResult();
            comboFrom.SelectedIndexChanged += (s, e) => { UpdateUnitRate(); UpdateResult(); };
            comboTo.SelectedIndexChanged += (s, e) => { UpdateUnitRate(); UpdateResult(); };
            btnSwap.Click += (s, e) => SwapCurrencies(s, e);
            btnConvert.Click += btnConvert_Click;

            RefreshData();
        }

        // ───────── البنية ─────────
        public override void RefreshView()
        {
            RefreshData();
        }

        private void RefreshData()
        {
            var latest = _session.Archive.GetLatestDay();

            if (latest == null)
            {
                lblInfo.Visible = true;
                lblInfo.Text = Messages.NoRatesAvailable;
                comboFrom.Items.Clear();
                comboTo.Items.Clear();
                txtAmount.Clear();
                lblResult.Text = "";
                lblUnitRate.Text = "";
                return;
            }

            lblInfo.Visible = false;
            _latestDay = latest;

            // قوائم "من/إلى" من رموز آخر يوم فقط (FR-18)
            comboFrom.Items.Clear();
            comboTo.Items.Clear();
            foreach (KeyValuePair<string, decimal> entry in latest.GetRateEntries())
            {
                comboFrom.Items.Add(entry.Key);
                comboTo.Items.Add(entry.Key);
            }

            if (comboFrom.Items.Count > 0)
            {
                comboFrom.SelectedIndex = 0;
                comboTo.SelectedIndex = 0;
            }

            UpdateUnitRate();
            UpdateResult();
        }

        private void UpdateUnitRate()
        {
            DailyRates latest = _latestDay;
            if (latest == null)
            {
                lblUnitRate.Text = "";
                return;
            }

            // FR-23: أحدث تاريخ + سعر وحدة واحدة من العملة المصدر
            string from = comboFrom.SelectedItem != null ? comboFrom.SelectedItem.ToString() : latest.BaseCurrency;
            decimal unitRate;
            if (!latest.TryGetRate(from, out unitRate))
            {
                lblUnitRate.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "أحدث تاريخ: {0} | وحدة {1}: غير متوفرة",
                    latest.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                    from);
                return;
            }

            lblUnitRate.Text = string.Format(
                CultureInfo.InvariantCulture,
                "أحدث تاريخ: {0} | وحدة {1} = {2} {3}",
                latest.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                from,
                unitRate.ToString("F4", CultureInfo.InvariantCulture),
                comboTo.SelectedItem != null ? comboTo.SelectedItem.ToString() : "");
        }

        // ───────── الحساب ─────────
        private decimal? TryCompute()
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount < 0)
                return null;

            var latest = _session.Archive.GetLatestDay();
            if (latest == null)
                return null;

            if (comboFrom.SelectedItem == null || comboTo.SelectedItem == null)
                return null;

            string from = comboFrom.SelectedItem.ToString();
            string to = comboTo.SelectedItem.ToString();

            if (!latest.TryGetRate(from, out _) || !latest.TryGetRate(to, out _))
                return null;

            try
            {
                return _session.Converter.Convert(amount, from, to, latest);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void UpdateResult()
        {
            decimal? result = TryCompute();
            if (result.HasValue)
            {
                lblResult.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "النتيجة: {0}",
                    result.Value.ToString("F4", CultureInfo.InvariantCulture));
            }
            else
            {
                lblResult.Text = "النتيجة: غير متاحة — تحقق من المبلغ والعملتين.";
            }
        }

        // ───────── تحديد زوج مسبق (يُستخدم من شاشة المفضلة — FR-26) ─────────
        public void SetPair(string fromCode, string toCode)
        {
            if (comboFrom.Items.Contains(fromCode) && comboTo.Items.Contains(toCode))
            {
                comboFrom.SelectedItem = fromCode;
                comboTo.SelectedItem = toCode;
                UpdateUnitRate();
                UpdateResult();
            }
        }

        // ───────── زر التبديل (FR-20) ─────────
        private void SwapCurrencies(object sender, EventArgs e)
        {
            if (comboFrom.SelectedItem == null || comboTo.SelectedItem == null)
                return;

            object from = comboFrom.SelectedItem;
            object to = comboTo.SelectedItem;
            comboFrom.SelectedItem = to;
            comboTo.SelectedItem = from;

            var latest = _session.Archive.GetLatestDay();
            if (latest != null)
                UpdateUnitRate();
            UpdateResult();
        }

        // ───────── زر التحويل (FR-21، FR-22) ─────────
        private void btnConvert_Click(object sender, EventArgs e)
        {
            decimal? result = TryCompute();
            if (!result.HasValue)
            {
                lblResult.Text = "النتيجة غير متاحة — تحقق من المبلغ والعملتين.";
                return;
            }

            // FR-22: إضافة الزوج فقط (من، إلى) إلى المفضلة — منع التكرار في الخدمة
            _session.Favorites.Add(
                comboFrom.SelectedItem.ToString(),
                comboTo.SelectedItem.ToString());

            lblResult.Text = string.Format(
                CultureInfo.InvariantCulture,
                "النتيجة: {0}",
                result.Value.ToString("F4", CultureInfo.InvariantCulture));
        }
    }
}
