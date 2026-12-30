using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// نتيجة عملية استيراد/تحميل ملفات الأسعار.
    /// </summary>
    public sealed class RateImportResult
    {
        private readonly List<string> _errors;

        public RateImportResult(int successCount, int failedCount, IList<string> errors)
        {
            SuccessCount = successCount;
            FailedCount = failedCount;
            _errors = errors != null ? new List<string>(errors) : new List<string>();
        }

        /// <summary>عدد الملفات المقبولة والمُضافة للأرشيف.</summary>
        public int SuccessCount { get; }

        /// <summary>عدد الملفات المرفوضة (تالفة أو غير مطابقة).</summary>
        public int FailedCount { get; }

        /// <summary>رسائل الأخطاء بالعربية للملفات المرفوضة.</summary>
        public IList<string> Errors => _errors.AsReadOnly();

        /// <summary>هل نجح ملف واحد على الأقل؟</summary>
        public bool HasSuccess => SuccessCount > 0;

        /// <summary>هل فشل ملف واحد على الأقل؟</summary>
        public bool HasFailures => FailedCount > 0;
    }
}
