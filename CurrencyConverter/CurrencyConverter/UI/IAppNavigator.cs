namespace CurrencyConverter.UI
{
    /// <summary>شاشات النظام القابلة للتنقل بينها.</summary>
    public enum AppScreen
    {
        Home,
        Rates,
        Converter,
        Favorites,
        Analysis
    }

    /// <summary>
    /// تجريد (Abstraction): التنقل بين الشاشات.
    /// الشاشات الفرعية تستدعي Navigator بدل الاعتماد على شكل الشاشة الرئيسية —
    /// فصل تام بين الشاشات (لا شاشة تعرف شاشة أخرى).
    /// </summary>
    public interface IAppNavigator
    {
        /// <summary>يفتح شاشة ويجعلها ظاهرة مع تحديث محتواها.</summary>
        void NavigateTo(AppScreen screen);

        /// <summary>
        /// يفتح شاشة التحويل ويحدد زوج عملتين مسبقاً
        /// (يُستخدم من شاشة المفضلة — زر "استخدام الزوج" والنقر المزدوج).
        /// </summary>
        void OpenConverter(string fromCode, string toCode);

        /// <summary>إنهاء الجلسة والعودة لشاشة الدخول (FR-10).</summary>
        void Logout();
    }
}
