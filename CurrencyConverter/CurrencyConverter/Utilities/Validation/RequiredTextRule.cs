namespace CurrencyConverter.Utilities.Validation
{
    /// <summary>تحقق: النص مطلوب وغير فارغ (للمستخدم/كلمة المرور/الرموز).</summary>
    public sealed class RequiredTextRule : ValidationRule
    {
        private readonly string _value;

        public RequiredTextRule(string value, string errorMessage)
            : base(errorMessage)
        {
            _value = value;
        }

        public override bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(_value);
        }
    }
}
