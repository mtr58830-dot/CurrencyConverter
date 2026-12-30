# التوثيق النهائي — Currency Converter Application
### Currency Converter Application — Final Documentation
**التاريخ:** 2026-12-29

---

## 1. النظرة العامة

مشروع جامعي كامل لـ **محول العملات** (Currency Converter) مبني على .NET Framework 4.8 + Windows Forms، يعمل **Offline بالكامل** (لا قاعدة بيانات، لا إنترنت، لا NuGet). الوظيفة: قراءة ملفات JSON للأسعار، عرض الأسعار والمفضلة والتحليل التاريخي، وتحويل العملات، مع شاشات واجهة (UI) RTL.

---

## 2. الأصناف (Three-Layer + Services)

```
PRESENTATION LAYER (UI)
├── LoginForm, MainForm, HomePageForm
├── RatesForm, ConverterForm, FavoritesForm, AnalysisForm
├── BaseChildForm (الكلاس الأب لكل الشاشات الفرعية)
└── AppTheme, IAppNavigator

SERVICES LAYER (Business Logic)
├── AuthenticationService, CurrencyConverterService
├── FavoritesService, AnalysisService
├── CurrencyCatalog, SessionContext
└── الواجهات: IAuthenticationService, ICurrencyConverterService, IFavoritesService, IAnalysisService, IRateDataImporter

DATA ACCESS LAYER
├── IRateFileReader, JsonRateFileReader (قراءة JSON)
└── RateArchive (أرشيف أسعار في الذاكرة)

MODELS
├── DailyRates, CurrencyInfo, AnalysisPoint, AnalysisResult

UTILITIES
├── Messages, AppPaths
└── Validation: ValidationRule, RequiredTextRule, NonNegativeAmountRule, DateRangeRule
```

ملفات التشغيل: `Data\2026-12-01.json` … `2026-12-05.json` (5 ملفات). كل شاشة فرعية تُنشأ مرة واحدة داخل `panelContent` وتُخفى عند الانتقال (FR-07).

---

## 3. تراكيب البيانات

- **JSON:** ملفات أسعار (base = USD) تُقرأ بـ `JavaScriptSerializer` (D1) وتُحمَّل مرة واحدة في `RateArchive` (SortedList<DateTime, DailyRates>).
- **قواعد بيانات:** لا يوجد — كل البيانات في الذاكرة فقط.
- **مصطلحات البيانات:**
  - الأسعار: `Dictionary<string, decimal>` داخل كل يوم (`DailyRates`).
  - الأرشيف: `SortedList<DateTime, DailyRates>` (ترتيب زمني مضمون).
  - المفضلة: `List<Tuple<string, string>>` (`FavoritesService`).
  - الجداول والرسم: `List` للنقاط/الأسطر؛ الرسم بـ Chart (D2).
- **الحسابات المالية:** كلها `decimal` (D3) مع دقة 4 خانات للعرض.

---

## 4. المصادر (قرارات D1–D9)

| # | النقطة | القرار |
|---|--------|--------|
| D1 | قراءة JSON | `JavaScriptSerializer` (المدمج) — `DataContractJsonSerializer` لا يقرأ الكائنات |
| D2 | الرسم البياني | `System.Windows.Forms.DataVisualization.Chart` (namespace: `...DataVisualization.Charting`) |
| D3 | دقة الناتج | 4 خانات عشرية (`F4`) |
| D4 | أسماء العملات | خريطة ثابتة للعملات الـ11 |
| D5 | تاريخ مكرر | استبدال البيانات القديمة |
| D6 | سعر الوحدة | عرض: أحدث تاريخ + `1 USD = X` + سعر الوحدة |
| D7 | رسائل | موحّدة بالعربية في `Messages` |
| D8 | .NET | 4.8 |
| D9 | RTL | `RightToLeft.Yes` على كل العناصر + `RightToLeftLayout=false` على كل Forms (محاذاة المعكّسة) |

---

## 5. حالات الاختبار (ملخص)

- التفاصيل الكاملة لكل اختبار: `TestCases.md`.
- أدلة التنفيذ: `docs/evidence/` (نتائج الفحوصات البرمجية + لقطات UI).
- تقارير المراحل: `01-Requirements-Analysis.md`، `02-Architecture.md`، `06`، `07`، `08`، `09`، `10`، `11-Phase-11-TestPlan.md`.

---

## 6. ملاحظات

- لا توجد قاعدة بيانات، لا إنترنت، لا خدمات خارجية، لا NuGet.
- لا يُعلن نجاح أي اختبار قبل تنفيذه فعلياً.
