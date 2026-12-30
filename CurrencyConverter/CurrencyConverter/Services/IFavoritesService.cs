using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// تجريد (Abstraction): خدمة التحويلات المفضلة —
    /// أزواج عملات في الذاكرة فقط (لا ملفات، لا قاعدة بيانات).
    /// </summary>
    public interface IFavoritesService
    {
        /// <summary>عدد الأزواج المحفوظة.</summary>
        int Count { get; }

        /// <summary>يحدث عند أي تغيير في المفضلة (إضافة/حذف/مسح) لتحديث الواجهة.</summary>
        event EventHandler Changed;

        /// <summary>نسخة من الأزواج كقائمة Tuple (من، إلى).</summary>
        IList<Tuple<string, string>> GetPairs();

        /// <summary>
        /// يضيف زوجاً جديداً. يمنع التكرار (نفس الزوج بحالة أحرف مختلفة = تكرار).
        /// </summary>
        /// <returns>false إذا كان الزوج محفوظاً مسبقاً.</returns>
        bool Add(string fromCode, string toCode);

        /// <summary>يزيل زوجاً محدداً.</summary>
        /// <returns>false إذا لم يكن الزوج موجوداً.</returns>
        bool Remove(string fromCode, string toCode);

        /// <summary>يفريغ المفضلة كلياً (عند تسجيل الخروج).</summary>
        void Clear();
    }
}
