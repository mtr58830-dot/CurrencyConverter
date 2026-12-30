using System;

namespace CurrencyConverter.Utilities
{
    /// <summary>
    /// جميع رسائل النظام المعروضة للمستخدم (موحّدة بالعربية).
    /// مصدر واحد للنصوص يضمن اتساق الرسائل عبر كل الشاشات.
    /// </summary>
    public static class Messages
    {
        // ───────── قراءة ملفات الأسعار ─────────
        public static string FileNotFound(string path) =>
            $"الملف غير موجود:{Environment.NewLine}{path}";

        public static string FileUnreadable(string path) =>
            $"تعذّرت قراءة الملف:{Environment.NewLine}{path}";

        public const string InvalidJsonFormat =
            "ملف الأسعار غير صالح أو تالف (صيغة JSON غير صحيحة).";

        public const string MissingDate =
            "الملف لا يحتوي على حقل التاريخ (date).";

        public static string InvalidDate(string value) =>
            $"قيمة التاريخ غير صالحة: {value} — المطلوب بصيغة yyyy-MM-dd.";

        public const string MissingBase =
            "الملف لا يحتوي على العملة المرجعية (base).";

        public const string MissingRates =
            "الملف لا يحتوي على جدول الأسعار (rates).";

        public const string EmptyRates =
            "جدول الأسعار فارغ في هذا الملف.";

        public static string NonPositiveRate(string code) =>
            $"سعر العملة {code} غير موجب — جميع الأسعار يجب أن تكون أكبر من صفر.";

        public const string MissingUsd =
            "الملف لا يحتوي على سعر الدولار (USD).";

        public const string UsdRateNotOne =
            "سعر الدولار (USD) يجب أن يساوي 1 في كل ملف.";

        // ───────── الأرشيف والاستيراد ─────────
        public const string NoFilesSelected =
            "لم يتم اختيار أي ملفات.";

        public static string ImportedSummary(int success, int failed) =>
            success > 0 && failed > 0
                ? $"تم استيراد {success} ملف بنجاح، وفشل {failed} ملف."
                : success > 0
                    ? $"تم استيراد {success} ملف بنجاح."
                    : "فشل استيراد جميع الملفات المختارة.";

        public const string NoRatesAvailable =
            "لا توجد أسعار متاحة. قم باستيراد ملفات JSON أولاً.";

        // ───────── المصادقة ─────────
        public const string LoginFailed =
            "اسم المستخدم أو كلمة المرور غير صحيحة. حاول مرة أخرى.";

        // ───────── التحويل والتحليل ─────────
        public static string CurrencyNotAvailable(string code, DateTime date) =>
            $"العملة {code} غير متوفرة في تاريخ {date:dd-MM-yyyy}.";

        public const string AmountInvalid =
            "أدخل مبلغاً صحيحاً غير سالب.";

        public const string DateRangeInvalid =
            "تاريخ البداية يجب ألا يتجاوز تاريخ النهاية.";

        public const string RequiredField =
            "هذا الحقل مطلوب.";

        // ───────── التحليل التاريخي ─────────
        public const string NoAnalysisData =
            "لا توجد بيانات في الفترة المحددة.";
    }
}
