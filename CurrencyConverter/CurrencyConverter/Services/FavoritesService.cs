using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// التحويلات المفضلة — Tuple&lt;من, إلى&gt; داخل List (كما تلزم الوثيقة PR-04).
    /// تخزين بالذاكرة فقط: ينتهي عند تسجيل الخروج أو إغلاق البرنامج (FR-29).
    /// </summary>
    public sealed class FavoritesService : IFavoritesService
    {
        private readonly List<Tuple<string, string>> _pairs =
            new List<Tuple<string, string>>();

        public event EventHandler Changed;

        public int Count => _pairs.Count;

        public IList<Tuple<string, string>> GetPairs()
        {
            // نسخة للخارج: استدعاء الواجهة لا يستطيع كسر الحالة الداخلية (Encapsulation)
            return new List<Tuple<string, string>>(_pairs);
        }

        public bool Add(string fromCode, string toCode)
        {
            string from = Normalize(fromCode);
            string to = Normalize(toCode);

            // منع التكرار: نفس الزوج مهما اختلفت حالة الأحرف
            foreach (var pair in _pairs)
            {
                if (pair.Item1 == from && pair.Item2 == to)
                    return false;
            }

            _pairs.Add(Tuple.Create(from, to));
            OnChanged();
            return true;
        }

        public bool Remove(string fromCode, string toCode)
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
                return false;

            string from = fromCode.Trim().ToUpperInvariant();
            string to = toCode.Trim().ToUpperInvariant();

            for (int i = 0; i < _pairs.Count; i++)
            {
                if (_pairs[i].Item1 == from && _pairs[i].Item2 == to)
                {
                    _pairs.RemoveAt(i);
                    OnChanged();
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            if (_pairs.Count == 0)
                return;

            _pairs.Clear();
            OnChanged();
        }

        private static string Normalize(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("رمز العملة مطلوب", nameof(code));

            return code.Trim().ToUpperInvariant();
        }

        private void OnChanged()
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
