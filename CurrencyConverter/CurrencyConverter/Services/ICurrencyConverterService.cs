using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// تجريد (Abstraction): خدمة تحويل العملات — منطق الأعمال المالي
    /// مفصول تماماً عن أحداث الأزرار والواجهات.
    /// </summary>
    public interface ICurrencyConverterService
    {
        /// <summary>
        /// يحوّل مبلغاً من عملة إلى عملة باستخدام أسعار يوم محدد.
        /// القانون: الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)
        /// </summary>
        decimal Convert(decimal amount, string fromCode, string toCode, DailyRates rates);

        /// <summary>
        /// سعر وحدة واحدة من العملة المصدر معبراً عنها بالعملة الهدف
        /// (وحدة واحدة من = كذا من الهدف).
        /// </summary>
        decimal GetUnitRate(string fromCode, string toCode, DailyRates rates);
    }
}
