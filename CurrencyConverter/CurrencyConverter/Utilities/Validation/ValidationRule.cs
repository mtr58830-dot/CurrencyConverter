namespace CurrencyConverter.Utilities.Validation
{
    /// <summary>
    /// قاعدة تحقق مجردة (Abstraction + Inheritance):
    /// كل شاشة تجمع القواعد المناسبة لحقولها وتعرض رسائلها عند الفشل.
    /// </summary>
    public abstract class ValidationRule
    {
        protected ValidationRule(string errorMessage)
        {
            ErrorMessage = errorMessage ?? "قيمة غير صالحة";
        }

        /// <summary>رسالة الخطأ بالعربية تُعرض عند فشل التحقق.</summary>
        public string ErrorMessage { get; }

        /// <summary>هل القيمة المُتحقق منها صالحة؟</summary>
        public abstract bool IsValid();
    }
}
