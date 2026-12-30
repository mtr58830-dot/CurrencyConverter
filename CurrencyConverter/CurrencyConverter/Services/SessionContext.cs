using CurrencyConverter.DataAccess;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// حالة الجلسة وحدها (Singleton): كائن واحد يجمع كل الخدمات والأرشيف
    /// حتى ترى كل الشاشات نفس البيانات ولا تُنشأ نسخ متكررة.
    ///
    /// المسؤوليات:
    /// • حفظ خدمات العمل (قراءة، تحويل، مفضلة، تحليل)
    /// • الأرشيف المشترك (يُحمَّل مرة واحدة عند التشغيل)
    /// • بيانات المستخدم الحالي + بدء/إنهاء الجلسة
    /// • إنهاء الجلسة يفرّغ المفضلة (FR-10)
    /// </summary>
    public sealed class SessionContext
    {
        private static readonly SessionContext _instance = new SessionContext();

        private SessionContext()
        {
            Reader = new JsonRateFileReader();
            Archive = new RateArchive();
            Importer = new RateDataImporter(Reader, Archive);
            Authentication = new AuthenticationService();
            Converter = new CurrencyConverterService();
            Analysis = new AnalysisService();
            Favorites = new FavoritesService();
        }

        /// <summary>النسخة الوحيدة من الجلسة.</summary>
        public static SessionContext Instance => _instance;

        // ── الخدمات ──
        public IRateFileReader Reader { get; }
        public IRateDataImporter Importer { get; }
        public IAuthenticationService Authentication { get; }
        public ICurrencyConverterService Converter { get; }
        public IAnalysisService Analysis { get; }
        public IFavoritesService Favorites { get; }

        // ── البيانات المشتركة ──
        public RateArchive Archive { get; }

        // ── حالة المستخدم ──
        /// <summary>اسم المستخدم الحالي، أو null عندما لا توجد جلسة.</summary>
        public string CurrentUser { get; private set; }

        /// <summary>هل هناك جلسة نشطة (تم تسجيل الدخول)؟</summary>
        public bool IsAuthenticated => CurrentUser != null;

        /// <summary>يبدأ جلسة جديدة بعد نجاح الدخول ويضمن نظافة المفضلة.</summary>
        public void StartSession(string username)
        {
            CurrentUser = username;
            Favorites.Clear();   // بداية جلسة نظيفة دائماً
        }

        /// <summary>
        /// يُنهي الجلسة: مسح المستخدم + إفراغ المفضلة (FR-10، FR-29).
        /// الأرشيف يبقى (ملفات التشغيل لا تُعاد قراءتها).
        /// </summary>
        public void EndSession()
        {
            CurrentUser = null;
            Favorites.Clear();
        }
    }
}
