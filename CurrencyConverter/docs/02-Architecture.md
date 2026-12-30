# المرحلة 2 — التصميم المعماري وهيكل المشروع
### Currency Converter Application — Architecture Design
**البيئة:** Visual Studio 18 + .NET Framework 4.8 + Windows Forms (Offline بالكامل)

---

## 1. المعمارية العامة (Three-Layer + Services)

```
┌─────────────────────────────────────────────────────────────┐
│  PRESENTATION LAYER  (UI)                                   │
│  LoginForm │ MainForm │ RatesForm │ ConverterForm │          │
│  FavoritesForm │ AnalysisForm │ BaseChildForm │ AppTheme     │
└───────────────────────────┬─────────────────────────────────┘
                            │ يستدعي الخدمات فقط (لا منطق حسابي)
┌───────────────────────────▼─────────────────────────────────┐
│  SERVICES LAYER  (Business Logic)                           │
│  AuthenticationService │ CurrencyConverterService │          │
│  FavoritesService │ AnalysisService │ SessionContext │       │
│  CurrencyCatalog │ ValidationRules                           │
└───────────────────────────┬─────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────┐
│  DATA ACCESS LAYER                                         │
│  IRateFileReader ← JsonRateFileReader (JSON) │ RateArchive  │
└───────────────────────────┬─────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────┐
│  MODELS          DailyRates │ AnalysisPoint │ AnalysisResult │
│  UTILITIES       DateFormats │ Messages │ RateFileException  │
│  FILES           Data/*.json (5 ملفات)                      │
└─────────────────────────────────────────────────────────────┘
```

**قاعدة فصل الطبقات:** الواجهة لا تعرف JSON ولا تقرأ ملفات؛ الطبقة البيانات لا تعرف Forms؛ الخدمات لا تعرف عناصر واجهة.

---

## 2. هيكل المجلدات والملفات (يُنشأ في المرحلة 3)

```
CurrencyConverter/
├── CurrencyConverter.sln
├── README.md
├── docs/
│   ├── 01-Requirements-Analysis.md      ← المرحلة 1
│   ├── 02-Architecture.md               ← هذا الملف
│   ├── 06-Phase-6-UI-Screens.md        ← المرحلة 6
│   ├── 07-Phase-7-RatesScreen.md       ← المرحلة 7
│   ├── 08-Phase-8-ConverterScreen.md  ← المرحلة 8
│   ├── 09-Phase-9-FavoritesScreen.md  ← المرحلة 9
│   ├── 10-Phase-10-AnalysisScreen.md  ← المرحلة 10
│   ├── 11-Phase-11-TestPlan.md       ← المرحلة 11
│   ├── 12-Phase-12-Final-QA.md       ← المرحلة 12
│   ├── 03-Documentation.md              ← المرحلة 13
│   └── TestCases.md                     ← المرحلة 13
├── Data/
│   ├── 2026-12-01.json … 2026-12-05.json
└── CurrencyConverter/
    ├── CurrencyConverter.csproj
    ├── Program.cs
    ├── Properties/AssemblyInfo.cs
    ├── Models/
    │   ├── DailyRates.cs
    │   ├── CurrencyInfo.cs
    │   ├── AnalysisPoint.cs
    │   └── AnalysisResult.cs
    ├── DataAccess/
    │   ├── IRateFileReader.cs
    │   ├── JsonRateFileReader.cs
    │   ├── RateArchive.cs
    │   └── RateFileException.cs
    ├── Services/
    │   ├── IAuthenticationService.cs
    │   ├── AuthenticationService.cs
    │   ├── ICurrencyConverterService.cs
    │   ├── CurrencyConverterService.cs
    │   ├── IFavoritesService.cs
    │   ├── FavoritesService.cs
    │   ├── IAnalysisService.cs
    │   ├── AnalysisService.cs
    │   ├── IRateDataImporter.cs
    │   ├── RateDataImporter.cs
    │   ├── RateImportResult.cs
    │   ├── CurrencyCatalog.cs
    │   └── SessionContext.cs
    ├── UI/
    │   ├── IAppNavigator.cs
    │   ├── AppTheme.cs
    │   ├── BaseChildForm.cs
    │   ├── Forms/
    │   │   ├── LoginForm.cs + .Designer.cs
    │   │   ├── MainForm.cs + .Designer.cs
│   │   ├── HomePageForm.cs + .Designer.cs
    │   │   ├── RatesForm.cs + .Designer.cs
    │   │   ├── ConverterForm.cs + .Designer.cs
    │   │   ├── FavoritesForm.cs + .Designer.cs
    │   │   └── AnalysisForm.cs + .Designer.cs
    │   └── Controls/                     (عند الحاجة فقط)
    └── Utilities/
        ├── AppPaths.cs
        ├── DateFormats.cs
        ├── Messages.cs
        └── Validation/
            ├── ValidationRule.cs
            ├── RequiredTextRule.cs
            ├── NonNegativeAmountRule.cs
            └── DateRangeRule.cs
```

**الملفات المُنشأة فعلياً على القرص تُدرَج مع تقدّم المراحل (لا ملفات وهمية) — أحدث تحديث: المرحلة 12 (الفحص النهائي) — أُنجزت كل المراحل 1–13.**

---

## 3. الأصناف ومسؤولياتها

### Models
| الصنف | المسؤولية |
|-------|-----------|
| `DailyRates` | تثبيت يوم واحد: `DateTime Date`, `string BaseCurrency`, `Dictionary<string, decimal> Rates` + `TryGetRate()` |
| `CurrencyInfo` | رمز + اسم عربي للعملة |
| `AnalysisPoint` | نقطة على الرسم: تاريخ + سعر |
| `AnalysisResult` | نتيجة التحليل: `List<AnalysisPoint>` + Count/Min/Max/Average |

### DataAccess
| الصنف | المسؤولية |
|-------|-----------|
| `IRateFileReader` | **Interface**: عقد قراءة ملف أسعار واحد |
| `JsonRateFileReader` | تنفيذ القراءة عبر `JavaScriptSerializer` + التحقق (صيغة التاريخ، أسعار موجبة، `USD=1`) + رمي `RateFileException` بشيء مفهوم |
| `RateArchive` | **حاوية الأرشيف**: يُغلف `SortedList<DateTime, DailyRates>` — الإضافة/الاستبدال (D5)، جلب التاريخ/النطاق/الأحدث/التواريخ، **بدون كشف القائمة الداخلية** |
| `RateFileException` | استثناء مخصص لرسائل ملفات فاسدة |

### Services
| الصنف | المسؤولية |
|-------|-----------|
| `IAuthenticationService` / `AuthenticationService` | تحقق الدخول (Admin/123) |
| `ICurrencyConverterService` / `CurrencyConverterService` | حساب التحويل بـ `decimal` + سعر الوحدة + التحقق من وجود العملتين |
| `IFavoritesService` / `FavoritesService` | `List<Tuple<string,string>>` — إضافة بدون تكرار، حذف، مسح، حدث `Changed` |
| `IAnalysisService` / `AnalysisService` | استخراج نقاط الفترة، ترتيب زمني، إحصائيات (Count/Min/Max/Avg) — **بدون اختلاق أيام** |
| `IRateDataImporter` / `RateDataImporter` + `RateImportResult` | تحميل مجلد البيانات عند التشغيل + استيراد ملفات المستخدم — كل ملف معزول، النتيجة تلخّص النجاح/الفشل وأسبابه |
| `CurrencyCatalog` | خريطة الرمز ← الاسم العربي للعملات الـ11 (D4) |
| `SessionContext` | حالة الجلسة: المستخدم + الأرشيف + المفضلة + الخدمات؛ `ClearSession()` عند الخروج |
| `ValidationRule` (+ م衍生) | قواعد تحقق قابلة للتوريث: نص مطلوب، مبلغ غير سالب، ترتيب تواريخ |

### UI
| الصنف | المسؤولية |
|-------|-----------|
| `LoginForm` | شاشة الدخول (FR-01..05) — حقل كلمة المرور مخفى (FR-02)؛ فشل الدخول = رسالة + مسح كلمة المرور + عدم فتح النظام |
| `MainForm` | اللوحة: قائمة جانبية يمين قابلة للطي + `panelContent` يستضيف الشاشات كـ Form داخل Panel + `IAppNavigator` + إغلاق اللوحة = إنهاء التطبيق |
| `HomePageForm` | الشاشة الرئيسية (FR-08/FR-09): بطاقة ترحيبية توضح وظائف النظام |
| `RatesForm` | شاشة الأسعار: قائمة تواريخ (dd-MM-yyyy) + جدول بعمادين (الرمز، العملة، السعر لكل دولار، 4 خانات) + زر استيراد ملفات JSON (FR-12..FR-17) |
| `ConverterForm` | شاشة التحويل: قائمتان "من/إلى" (أحدث يوم فقط) + مبلغ + زر تبديل + زر تحويل + عرض النتيجة (FR-18..FR-24) |
| `FavoritesForm` | شاشة المفضلة: جدول عمودين فقط (من، إلى) + زر "استخدام الزوج" + زر "حذف المحدد" (FR-25..FR-28) |
| `AnalysisForm` | شاشة التحليل التاريخي: من/إلى تاريخ (مع تحقق) + قائمة عملات (باستثناء USD) + زر تحليل + رسم خط (FR-30..FR-35) |
| `BaseChildForm` | **كلاس أب مجرد**: تهيئة RTL/الثيم + `RefreshView()` مجرّد — كل الشاشات الفرعية ترثه |
| `RatesForm`, `ConverterForm`, `FavoritesForm`, `AnalysisForm` | الشاشات الخمس (كل واجهة أحداثها فقط) |
| `IAppNavigator` | تنقل بين الشاشات (`OpenConverter(from,to)`) — الفصل بين الشاشات |
| `AppTheme` | ألوان/خطوط موحّدة (منتجات واحدة) |

---

## 4. العلاقات (UML نصي)

```
Program ──► LoginForm ──(نجاح)──► MainForm ──hosts──► BaseChildForm
                                                        ▲      ▲
                                       ┌────────────────┘      │ inherits
                                       │                       │
                          RatesForm  ConverterForm  FavoritesForm  AnalysisForm
                                │          │              │              │
                                ▼          ▼              ▼              ▼
                          ┌──────────────── SessionContext (Singleton) ────────┐
                          │  RateArchive + FavoritesService + الخدمات         │
                          └──────┬──────────────┬──────────────┬──────────────┘
                                 ▼              ▼              ▼
                       IRateFileReader   ICurrencyConverter  IAnalysisService
                       RateArchive       IFavoritesService
                                 │
                                 ▼
                       JsonRateFileReader ──► Data/*.json
```

**توريث (Inheritance):** `LoginForm` لا ترث (مستقلة حسب الوثيقة)، لكن `BaseChildForm` ← كل الشاشات الأربع.
**تعدد أشكال (Polymorphism):** كل شاشة تنفّذ `RefreshView()` بطريقتها؛ كل `ValidationRule` تنفّذ `Validate()` بطريقتها.
**تجريد (Abstraction):** الواجهات الخمسة + `IAppNavigator`.
**تغليف (Encapsulation):** `RateArchive` و`FavoritesService` و`SessionContext` تُخفي بياناتها الداخلية خلف طرق منظمة.

---

## 5. تراكيب البيانات (كما تلزم الوثيقة PR-04)

| التراكيب | الاستخدام |
|----------|-----------|
| `Dictionary<string, decimal>` | أسعار العملات داخل `DailyRates` |
| `SortedList<DateTime, DailyRates>` | الأرشيف الزمني — ترتيب مضمون للقوائم والرسم + `ContainsKey` يمنع التكرار |
| `List<Tuple<string,string>>` | أزواج المفضلة (List + Tuple معاً) |
| `List<AnalysisPoint>` | نقاط الرسم البياني |
| `List<CurrencyRow>` (ديناميكي) | تغذية `DataGridView` |

**لماذا `decimal`:** عملات ودقة 4 خانات — `double` يسبب أخطاء تمثيل (0.1+0.2). كل الحسابات المالية `decimal` صريح (PR-05).

---

## 6. تدفق البيانات

**التشغيل:**
```
Program.cs → تحميل Data/*.json مرة واحدة → JsonRateFileReader (تحقق)
          → RateArchive (SortedList بالذاكرة) → SessionContext
          → LoginForm → MainForm
```

**استيراد ملفات:**
```
OpenFileDialog(Multiselect) → لكل ملف: ReadFile() → نجاح: Add/Replace بالأرشيف (D5)
                                              → فشل: رسالة (D7) واستمرار باقي الملفات
                            → تحديث قائمة التواريخ + الجدول
```

**التحويل:**
```
المدخلات → ValidationRules → CurrencyConverterService.Convert(amount, from, to, DailyRates الأحدث)
         → decimal الناتج → الواجهة (قراءة فقط)
```

**التحليل:**
```
(من, إلى, العملة) → Validation → RateArchive.GetRange() → ترتيب زمني
                 → List<AnalysisPoint> → Chart + Count/Min/Max/Avg
                 → (لا نقاط؟) رسالة "لا توجد بيانات" — بدون اختلاق (FR-35)
```

**المفضلة (ذاكرة فقط):**
```
FavoritesService (List<Tuple>) ← ملمس SessionContext ← مسح عند logout/إغلاق (FR-29)
```

---

## 7. قرارات معمارية إضافية

| القرار | التفاصيل |
|--------|----------|
| **دورة حياة التطبيق** | `LoginForm` نافذة البدء: فشل/إغلاق = `Application.Exit` (FR-05)؛ نجاح = إظهار `MainForm` وإخفاء الدخول؛ logout = مسح الجلسة + إغلاق `MainForm` + إعادة إظهار `Login`. إغلاق اللوحة (أي سبب غير تسجيل خروج) = نهاية التطبيق كلياً: `MainForm_FormClosing` يستدعي `Application.Exit()` — مع تنبيه عملية مُختبرة أن WinForms قد يُرجع `TaskManagerClosing` لإغلاق عادي، لذا لا يُقيّد الشرط بـ `CloseReason.UserClosing` وحده |
| **الشاشات داخل Panel** | كل شاشة فرعية تُنشأ **مرة واحدة** وتُخفى/تُعرض (لا إنشاء متكرر — أداء + الحفاظ على الحالة) |
| **RTL — قرار D9** | `RightToLeft.Yes` على كل العناصر (اتجاه النص العربي) + `RightToLeftLayout = **false**` على كل Forms. **السبب مُختبَر تجريبياً على .NET 4.8:** (1) `RightToLeftLayout=true` يعكس إحداثيات الأبناء المباشرين للنافذة — لوحة `Left=1040` ظهرت عند `0` — فيصبح تحديد المواقع اليدوي مضللاً؛ (2) ويجعل مخرجات `PrintWindow` (طريقة توثيق اللقطات) معكوسة بالكامل. **النتيجة العملية:** التخطيط RTL يدوي وصريح (قائمة يميناً، منطقة محتوى يساراً، نصوص من اليمين). **مهم:** `RightToLeft.Yes` يعكس **المحاذاة الأفقية** للنصوص (مُثبَّت على Label و Button و TextBox): `TextAlign=MiddleRight` تُرسم يساراً، و`MiddleLeft` تُرسم يميناً، و`TextBox.TextAlign=Left` تُرسم يميناً (وهذا مطلوب). لذا تُستعمل القيم المعاكسة: `MiddleLeft`/`TopLeft` للعناصر النصية. |
| **التخزين المؤقت** | الأرشيف يُقرأ مرة واحدة فقط عند التشغيل (NFR-02) — لا إعادة قراءة |
| **التعددية** | ملفات صغيرة جداً → قراءة **متزامنة** بدون threads (أخف وأبسط — NFR-01) |
| **البناء** | csproj كلاسيكي (non-SDK) لتوافق VS الكامل + مراجع: `System.Windows.Forms`, `System.Drawing`, `System.Web.Extensions` (قراءة JSON), `System.Windows.Forms.DataVisualization` (الرسم البياني) |
| **الملفات** | `Data/*.json` داخل المشروع مع `CopyToOutputDirectory=PreserveNewest` |
| **رسائل الأخطاء** | كل النصوص في `Messages.cs` موحّدة بالعربية (D7) |

---

## 8. خطة الاختبار (تُنفَّذ في المرحلة 11)

| الأسلوب | التغطية |
|---------|---------|
| **حاسبة اختبارات منطقية** (برنامج مؤقت يُبنى محلياً ويشغّل الخدمات على البيانات الفعلية) | AT-09..AT-19 (تحويل، مفضلة، تحليل، إحصاءات، ملفات فاسدة) — نتائج فعلية لا وعود |
| **تشغيل التطبيق فعلياً** | AT-01..AT-08, AT-20..AT-22 (دخول، تنقل، جداول، طي القائمة) |
| **اختبار يدوي مُسلسل** بخطوات موثقة | تغطية اختبارات القبول الوثائقية + حالات الحواف |

**لا يُعلن نجاح أي اختبار قبل تنفيذه فعلياً.**

---

## 9. حالات الحواف المُحللة مسبقاً

| الحالة | المعالجة |
|--------|----------|
| تكرار تاريخ عند الاستيراد | استبدال (D5) |
| مفتاح مكرر في `SortedList` | فحص `ContainsKey` قبل الإدراج |
| قسمة على صفر (سعر عملة = 0) | التحقق يرفض الملف عند القراءة + فحص دفاعي في الخدمة |
| عملة غير موجودة في يوم معين | `TryGetRate` → رسالة واضحة بدون Crash |
| فترة لا تحتوي أي ملفات | `AnalysisResult` فارغ → رسالة بدون رسم |
| `from > to` | `DateRangeRule` → رسالة تحقق |
| مبلغ نصي/سالب | `NonNegativeAmountRule` → رسالة + منع الحساب |
| ملف تالف/نص عشوائي | `RateFileException` → رسالة + تجاهل الملف واستمرار |
| رأس عمود في النقر المزدوج | `RowIndex > 0` فقط (تجاهل `-1`) |
| إغلاق شاشة فرعية | الشاشات تُخفى لا تُغلق → لا فقدان حالة |
| تسمية الخطأ أطلقت على النص الكامل ولم تُرسم كله | تُوسّع مستطيل التسمية (380 بكسل × 46 بكسل) فتُرسم النص على سطرين كاملين بدل أن يلتفّ ويتقطّع |
