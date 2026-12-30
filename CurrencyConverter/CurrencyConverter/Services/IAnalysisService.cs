using System;
using CurrencyConverter.DataAccess;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// تجريد (Abstraction): خدمة التحليل التاريخي —
    /// استخراج أسعار فترة + الإحصائيات، دون اختلاق أي يوم ناقص.
    /// </summary>
    public interface IAnalysisService
    {
        /// <summary>
        /// يحلل سعر عملة واحدة خلال فترة من الأرشيف.
        /// الأيام غير المتوفرة أو التي تخلو من العملة لا تُضاف إطلاقاً.
        /// </summary>
        /// <exception cref="ArgumentNullException">أرشيف أو عملة غير صالحة.</exception>
        /// <exception cref="ArgumentException">فترة معكوسة (من > إلى).</exception>
        AnalysisResult Analyze(RateArchive archive, DateTime from, DateTime to, string currencyCode);
    }
}
