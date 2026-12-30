using System;
using System.Collections.Generic;
using System.IO;
using CurrencyConverter.DataAccess;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// تنفيذ تحميل ملفات الأسعار:
    /// • كل ملف يُعالج بمعزل — ملف تالف واحد لا يمنع باقي الملفات ولا يُسقط التطبيق (NFR-03).
    /// • النتيجة تلخّص النجاح والفشل وأسبابه لعرضها للمستخدم (FR-12، FR-17).
    /// </summary>
    public sealed class RateDataImporter : IRateDataImporter
    {
        private readonly IRateFileReader _reader;
        private readonly RateArchive _archive;

        public RateDataImporter(IRateFileReader reader, RateArchive archive)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            _archive = archive ?? throw new ArgumentNullException(nameof(archive));
        }

        public RateImportResult ImportFiles(IEnumerable<string> filePaths)
        {
            if (filePaths == null)
                return new RateImportResult(0, 0, new List<string>());

            int success = 0;
            int failed = 0;
            var errors = new List<string>();

            foreach (string path in filePaths)
            {
                if (string.IsNullOrWhiteSpace(path))
                    continue;

                try
                {
                    _archive.Add(_reader.ReadFile(path));
                    success++;
                }
                catch (RateFileException ex)
                {
                    // رسالة فهم للمستخدم تشمل اسم الملف المسبب للمشكلة
                    failed++;
                    errors.Add($"{Path.GetFileName(path)}:{Environment.NewLine}{ex.Message}");
                }
            }

            return new RateImportResult(success, failed, errors);
        }

        public RateImportResult LoadFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return new RateImportResult(0, 0, new List<string>());

            string[] files = Directory.GetFiles(folderPath, "*.json", SearchOption.TopDirectoryOnly);
            return ImportFiles(files);
        }
    }
}
