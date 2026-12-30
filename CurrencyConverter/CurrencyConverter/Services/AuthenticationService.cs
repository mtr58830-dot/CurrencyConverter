using System;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// خدمة المصادقة — مستخدم واحد حسب مواصفات المشروع:
    /// اسم المستخدم: Admin ،كلمة المرور: 123
    /// </summary>
    public sealed class AuthenticationService : IAuthenticationService
    {
        public const string DefaultUsername = "Admin";
        public const string DefaultPassword = "123";

        public bool Authenticate(string username, string password)
        {
            // بيانات فارغة = فشل (بدون استثناء — دخول غير صالح حالة متوقعة)
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            // اسم المستخدم غير حساس لحالة الأحرف، كلمة المرور حساسة تماماً
            bool userOk = string.Equals(
                username.Trim(), DefaultUsername, StringComparison.OrdinalIgnoreCase);

            bool passOk = string.Equals(
                password, DefaultPassword, StringComparison.Ordinal);

            return userOk && passOk;
        }
    }
}
