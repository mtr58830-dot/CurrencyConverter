using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.DataAccess
{
    /// <summary>
    /// أرشيف أسعار الصرف — يُخزَّن بالذاكرة فقط (بدون قاعدة بيانات).
    /// يُغلف SortedList<DateTime, DailyRates> خلف طرق منظمة (Encapsulation):
    ///   • الترتيب الزمني مضمون تلقائياً (SortedList)
    ///   • لا يمكن للكائن الخارجي تعطيل الترتيب أو الإضافة المباشرة
    ///   • تاريخ مكرر = استبدال بيانات اليوم (لا تكرار)
    /// يُحمَّل مرة واحدة عند بدء التشغيل ولا يُعاد قراءته (أداء).
    /// </summary>
    public sealed class RateArchive
    {
        private readonly SortedList<DateTime, DailyRates> _days =
            new SortedList<DateTime, DailyRates>();

        /// <summary>عدد الأيام المخزّنة في الأرشيف.</summary>
        public int DayCount => _days.Count;

        /// <summary>هل الأرشيف فارغ تماماً؟</summary>
        public bool IsEmpty => _days.Count == 0;

        /// <summary>
        /// يضيف يوماً إلى الأرشيف، أو يستبدل بيانات يوم موجود بنفس التاريخ.
        /// </summary>
        /// <returns>true إذا تم استبدال يوم سابق، false إذا كان يوماً جديداً.</returns>
        public bool Add(DailyRates day)
        {
            if (day == null)
                throw new ArgumentNullException(nameof(day));

            bool replaced = _days.ContainsKey(day.Date);
            _days[day.Date] = day;   // SortedList: مفتاح موجود = استبدال، غير موجود = إضافة
            return replaced;
        }

        /// <summary>جلب يوم محدد (آمن — لا استثناء عند عدم الوجود).</summary>
        public bool TryGetDay(DateTime date, out DailyRates day)
        {
            return _days.TryGetValue(date.Date, out day);
        }

        /// <summary>أحدث يوم في الأرشيف (الأكبر تاريخاً) أو null إذا كان فارغاً.</summary>
        public DailyRates GetLatestDay()
        {
            if (_days.Count == 0)
                return null;

            return _days.Values[_days.Count - 1];
        }

        /// <summary>قائمة التواريخ المتاحة مرتبة تصاعدياً (لقوائم الاختيار).</summary>
        public IList<DateTime> GetAvailableDates()
        {
            return new List<DateTime>(_days.Keys);
        }

        /// <summary>
        /// أيام فترة معينة (شاملة للطرفين) مرتبة زمنياً.
        /// الأيام غير المتوفرة لا تُضاف — لا اختلاق للبيانات.
        /// </summary>
        public IList<DailyRates> GetRange(DateTime from, DateTime to)
        {
            var result = new List<DailyRates>();
            DateTime start = from.Date;
            DateTime end = to.Date;

            if (start > end)
                return result;   // فترة معكوسة = لا نتائج (يسبقها تحقق في الواجهة)

            foreach (var pair in _days)   // SortedList مرتوب تصاعدياً
            {
                if (pair.Key < start)
                    continue;
                if (pair.Key > end)
                    break;               // تحسين: لا داعي لمواصلة البحث
                result.Add(pair.Value);
            }

            return result;
        }

        /// <summary>إفراغ الأرشيف كلياً.</summary>
        public void Clear()
        {
            _days.Clear();
        }
    }
}
