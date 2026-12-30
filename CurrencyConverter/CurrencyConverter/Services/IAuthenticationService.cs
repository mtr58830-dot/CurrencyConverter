namespace CurrencyConverter.Services
{
    /// <summary>
    /// تجريد (Abstraction): خدمة المصادقة.
    /// </summary>
    public interface IAuthenticationService
    {
        /// <summary>
        /// يتحقق من بيانات الدخول.
        /// </summary>
        /// <returns>true فقط عند تطابق اسم المستخدم وكلمة المرور.</returns>
        bool Authenticate(string username, string password);
    }
}
