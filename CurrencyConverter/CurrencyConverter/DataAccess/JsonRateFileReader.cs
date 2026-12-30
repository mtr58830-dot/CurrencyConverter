using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.DataAccess
{
    /// <summary>
    /// قراءة ملفات JSON الخاصة بأسعار الصرف.
    ///
    /// المُحلِّل: JavaScriptSerializer (مدمج في .NET Framework عبر System.Web.Extensions)
    /// — يعمل بدون إنترنت وبلا مكتبات خارجية.
    ///
    /// ملاحظة معمارية: جرّبنا أولاً DataContractJsonSerializer لكنه يقرأ القواميس
    /// بصيغة مصفوفة أزواج [{Key,Value}] ولا يفهم الكائن الطبيعي {"USD":1.0}
    /// فتعود القائمة فارغة بلا خطأ — فاختير JavaScriptSerializer بعد اختبار فعلي.
    ///
    /// التحقق المطلوب حسب وثيقة المشروع:
    ///   1) صحة التاريخ بصيغة yyyy-MM-dd
    ///   2) جميع الأسعار موجبة
    ///   3) توافر الدولار بسعر 1
    /// </summary>
    public sealed class JsonRateFileReader : IRateFileReader
    {
        private const string DateOutputFormat = "yyyy-MM-dd";

        public DailyRates ReadFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("مسار الملف مطلوب", nameof(filePath));

            if (!File.Exists(filePath))
                throw new RateFileException(Messages.FileNotFound(filePath), filePath);

            // ── 1) قراءة نص الملف ──
            string json;
            try
            {
                json = File.ReadAllText(filePath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new RateFileException(Messages.FileUnreadable(filePath), filePath, ex);
            }

            // ── 2) تحليل JSON إلى كائن ──
            JsonRateFileDto dto;
            try
            {
                var serializer = new JavaScriptSerializer();
                dto = serializer.Deserialize<JsonRateFileDto>(json);
            }
            catch (Exception ex) when (ex is ArgumentException
                                    || ex is InvalidOperationException
                                    || ex is SerializationException
                                    || ex is FormatException)
            {
                throw new RateFileException(Messages.InvalidJsonFormat, filePath, ex);
            }

            if (dto == null)
                throw new RateFileException(Messages.InvalidJsonFormat, filePath);

            // ── 3) التاريخ ──
            if (string.IsNullOrWhiteSpace(dto.date))
                throw new RateFileException(Messages.MissingDate, filePath);

            DateTime date;
            bool dateValid = DateTime.TryParseExact(
                dto.date.Trim(),
                DateOutputFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);

            if (!dateValid)
                throw new RateFileException(Messages.InvalidDate(dto.date), filePath);

            // ── 4) العملة المرجعية ──
            if (string.IsNullOrWhiteSpace(dto.@base))
                throw new RateFileException(Messages.MissingBase, filePath);

            // ── 5) جدول الأسعار ──
            if (dto.rates == null)
                throw new RateFileException(Messages.MissingRates, filePath);

            if (dto.rates.Count == 0)
                throw new RateFileException(Messages.EmptyRates, filePath);

            // ── 6) الأسعار الموجبة + الدولار = 1 ──
            bool usdFound = false;
            decimal usdRate = 0m;

            foreach (var pair in dto.rates)
            {
                if (string.IsNullOrWhiteSpace(pair.Key))
                    throw new RateFileException(Messages.EmptyRates, filePath);

                if (pair.Value <= 0m)
                    throw new RateFileException(Messages.NonPositiveRate(pair.Key.Trim()), filePath);

                if (string.Equals(pair.Key.Trim(), "USD", StringComparison.OrdinalIgnoreCase))
                {
                    usdFound = true;
                    usdRate = pair.Value;
                }
            }

            if (!usdFound)
                throw new RateFileException(Messages.MissingUsd, filePath);

            if (usdRate != 1m)
                throw new RateFileException(Messages.UsdRateNotOne, filePath);

            return new DailyRates(date, dto.@base, dto.rates);
        }

        /// <summary>
        /// تمثيل بنية ملف JSON — الأسماء مطابقة حرفياً لحقول الملف
        /// (JavaScriptSerializer يطابق أسماء الحقول كما هي).
        /// </summary>
        private sealed class JsonRateFileDto
        {
            public string date { get; set; }

            public string @base { get; set; }

            public Dictionary<string, decimal> rates { get; set; }
        }
    }
}
