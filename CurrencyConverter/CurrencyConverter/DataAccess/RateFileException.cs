using System;

namespace CurrencyConverter.DataAccess
{
    /// <summary>
    /// استثناء مخصص يُرمى عند فشل قراءة أو التحقق من ملف أسعار.
    /// يحمل رسالة عربية مفهومة + مسار الملف المعني لتسهيل المعالجة.
    /// </summary>
    public sealed class RateFileException : Exception
    {
        public RateFileException(string message)
            : base(message)
        {
        }

        public RateFileException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public RateFileException(string message, string filePath, Exception innerException = null)
            : base(message, innerException)
        {
            FilePath = filePath;
        }

        /// <summary>مسار الملف الذي سبب المشكلة (إن وُجد).</summary>
        public string FilePath { get; }
    }
}
