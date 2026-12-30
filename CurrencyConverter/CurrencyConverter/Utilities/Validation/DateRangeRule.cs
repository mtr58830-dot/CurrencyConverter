using System;

namespace CurrencyConverter.Utilities.Validation
{
    /// <summary>تحقق: تاريخ البداية لا يتجاوز تاريخ النهاية (شاشة التحليل).</summary>
    public sealed class DateRangeRule : ValidationRule
    {
        private readonly DateTime _from;
        private readonly DateTime _to;

        public DateRangeRule(DateTime from, DateTime to, string errorMessage)
            : base(errorMessage)
        {
            _from = from;
            _to = to;
        }

        public override bool IsValid()
        {
            return _from.Date <= _to.Date;
        }
    }
}
