using System.Globalization;

namespace CurrencyConverter.Utilities.Validation
{
    /// <summary>
    /// تحقق: النص رقم صالح وغير سالب (حقل المبلغ في شاشة التحويل).
    /// يقبل الفاصلة والنقطة العشرية حسب لغة النظام.
    /// </summary>
    public sealed class NonNegativeAmountRule : ValidationRule
    {
        private readonly string _text;

        public NonNegativeAmountRule(string text, string errorMessage)
            : base(errorMessage)
        {
            _text = text;
        }

        /// <summary>القيمة المُحلَّلة — صالحة فقط بعد نجاح IsValid().</summary>
        public decimal Amount { get; private set; }

        public override bool IsValid()
        {
            Amount = 0m;

            if (string.IsNullOrWhiteSpace(_text))
                return false;

            decimal parsed;
            bool ok = decimal.TryParse(
                       _text.Trim(),
                       NumberStyles.Number,
                       CultureInfo.CurrentCulture,
                       out parsed)
                   || decimal.TryParse(
                       _text.Trim(),
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out parsed);

            if (!ok || parsed < 0m)
                return false;

            Amount = parsed;
            return true;
        }
    }
}
