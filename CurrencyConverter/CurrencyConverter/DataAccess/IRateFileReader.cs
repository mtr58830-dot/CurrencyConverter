namespace CurrencyConverter.DataAccess
{
    using CurrencyConverter.Models;

    /// <summary>
    /// تجريد (Abstraction): عقد قراءة ملف أسعار واحد.
    /// الواجهة تسمح باستبدال طريقة القراءة (JSON أو أي صيغة أخرى)
    /// دون التأثير على الأرشيف أو الخدمات أو الواجهة.
    /// </summary>
    public interface IRateFileReader
    {
        /// <summary>
        /// يقرأ ملف أسعار واحد ويتحقق من صحته.
        /// </summary>
        /// <param name="filePath">مسار ملف JSON.</param>
        /// <returns>كامل أسعار اليوم المُتحقق منه.</returns>
        /// <exception cref="RateFileException">إذا كان الملف مفقوداً أو تالفاً أو غير مطابق للمواصفات.</exception>
        DailyRates ReadFile(string filePath);
    }
}
