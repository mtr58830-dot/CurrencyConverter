using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// تجريد (Abstraction): خدمة تحميل ملفات الأسعار إلى الأرشيف
    /// (التشغيل التلقائي للملفات المرفقة + استيراد ملفات إضافية من المستخدم).
    /// </summary>
    public interface IRateDataImporter
    {
        /// <summary>يقرأ ملفات محددة ويضيفها للأرشيف — كل ملف يُعالج بمعزل عن الآخر.</summary>
        RateImportResult ImportFiles(IEnumerable<string> filePaths);

        /// <summary>يحمّل كل ملفات *.json داخل مجلد (يُستخدم عند بدء التشغيل).</summary>
        RateImportResult LoadFolder(string folderPath);
    }
}
