using CurrencyConverter.Services;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// الصفحة الرئيسية الترحيبية (FR-09):
    /// ترحّب بالمستخدم وتوضّح وظائف النظام الأربع.
    /// </summary>
    public partial class HomePageForm : BaseChildForm
    {
        private readonly SessionContext _session = SessionContext.Instance;

        public HomePageForm()
        {
            InitializeComponent();
        }

        public override void RefreshView()
        {
            // ترحيب باسم المستخدم الحالي بعد كل دخول للصفحة
            string user = _session.CurrentUser ?? string.Empty;
            lblGreeting.Text = string.IsNullOrEmpty(user)
                ? "مرحباً بك في نظام تحويل العملات"
                : $"مرحباً، {user} — أهلاً بك في نظام تحويل العملات";
        }
    }
}
