using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// شاشة التحليل التاريخي (FR-30 إلى FR-35):
    /// • من/إلى تاريخ + تحقق من ترتيبهما (FR-30)
    /// • قائمة عملات باستثناء USD (FR-31)
    /// • استخراج أسعار الفترة + ترتيب زمني + رسم خط للتغير (FR-32)
    /// • المحور الأفقي: التاريخ — الرأسي: وحدات العملة لكل دولار (FR-33)
    /// • الإحصاءات: عدد الأيام، الأدنى، الأعلى، المتوسط (FR-34)
    /// • رسالة عند عدم وجود بيانات + عدم اختلاق قيم لأيام ناقصة (FR-35)
    /// </summary>
    public partial class AnalysisForm : BaseChildForm
    {
        private readonly SessionContext _session = SessionContext.Instance;

        public AnalysisForm()
        {
            InitializeComponent();

            btnAnalyze.Click += btnAnalyze_Click;

            // تأكيد وجود منطقة رسم (ChartArea) عند إنشائها
            if (chartAnalysis.ChartAreas.Count == 0)
            {
                chartAnalysis.ChartAreas.Add(new ChartArea());
            }

            RefreshView();
        }

        // ───────── البنية ─────────
        public override void RefreshView()
        {
            // FR-31: قائمة العملات من الأرشيف، باستثناء USD
            var codes = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DateTime date in _session.Archive.GetAvailableDates())
            {
                if (!_session.Archive.TryGetDay(date, out DailyRates day))
                    continue;

                foreach (KeyValuePair<string, decimal> entry in day.GetRateEntries())
                {
                    if (string.Equals(entry.Key, "USD", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (seen.Add(entry.Key))
                        codes.Add(entry.Key);
                }
            }

            cbCurrency.Items.Clear();
            foreach (string code in codes)
                cbCurrency.Items.Add(code);

            // تواريخ افتراضية: أول يوم وأخير يوم متاح في الأرشيف
            var dates = _session.Archive.GetAvailableDates();
            if (dates.Count > 0)
            {
                dtFrom.Value = dates[0];
                dtTo.Value = dates[dates.Count - 1];
            }

            lblInfo.Visible = false;
            lblStatus.Text = "عدد الأيام: 0 | الأدنى: — | الأعلى: — | المتوسط: —";
        }

        // ───────── التحليل ─────────
        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            RunAnalysis();
        }

        private void RunAnalysis()
        {
            DateTime from = dtFrom.Value.Date;
            DateTime to = dtTo.Value.Date;

            // FR-30: التحقق من ترتيبهما
            if (from > to)
            {
                ShowInfo(Messages.DateRangeInvalid);
                return;
            }

            string currency = cbCurrency.SelectedItem as string;
            if (string.IsNullOrEmpty(currency))
            {
                ShowInfo(Messages.RequiredField);
                return;
            }

            AnalysisResult result;
            try
            {
                // FR-32: استخراج أسعار الفترة عبر خدمة التحليل
                result = _session.Analysis.Analyze(_session.Archive, from, to, currency);
            }
            catch (Exception ex)
            {
                ShowInfo(ex.Message);
                return;
            }

            ShowResult(result);
        }

        private void ShowResult(AnalysisResult result)
        {
            if (!result.HasData)
            {
                // FR-35: رسالة عند عدم وجود بيانات + لا رسم (لا اختلاق أي يوم)
                ShowInfo(Messages.NoAnalysisData);
                chartAnalysis.Series.Clear();
                lblStatus.Text = "عدد الأيام: 0 | الأدنى: — | الأعلى: — | المتوسط: —";
                return;
            }

            // FR-32 + FR-33: رسم خط للتغير — المحور الأفقي: التاريخ، الرأسي: وحدات العملة لكل دولار
            chartAnalysis.Series.Clear();
            Series series = new Series("التحليل");
            series.ChartType = SeriesChartType.Line;
            chartAnalysis.Series.Add(series);

            foreach (AnalysisPoint point in result.Points)
            {
                object[] y = new object[] { point.Rate };
                series.Points.AddXY(point.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), y);
            }

            ChartArea area = chartAnalysis.ChartAreas[0];
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "وحدات العملة لكل دولار";

            // FR-34: الإحصاءات من AnalysisResult (عدد الأيام المتوفرة فعلاً فقط)
            lblStatus.Text = string.Format(
                CultureInfo.InvariantCulture,
                "عدد الأيام: {0} | الأدنى: {1} | الأعلى: {2} | المتوسط: {3}",
                result.Count,
                result.Min.ToString(CultureInfo.InvariantCulture),
                result.Max.ToString(CultureInfo.InvariantCulture),
                result.Average.ToString(CultureInfo.InvariantCulture));
        }

        private void ShowInfo(string message)
        {
            lblInfo.Text = message;
            lblInfo.Visible = true;
        }
    }
}
