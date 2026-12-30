# Currency Converter Application — محول العملات

مشروع جامعي (Visual Programming 2026) لتطبيق **محول عملات** يعمل **Offline بالكامل** على **Windows Forms / .NET Framework 4.8** — بدون قاعدة بيانات، بدون إنترنت، بدون NuGet.

## الوظائف

- تسجيل الدخول (`Admin` / `123`) مع رسائل خطأ عربية وحماية اللوحة.
- شاشة الأسعار: عرض أسعار يوم مختار (11 عملة، ILS 3.2482 في 01-12-2026 و3.2839 في 05-12-2026).
- شاشة التحويل: تحويل مبالغ بـ `decimal` ودقة 4 خانات + زر التبديل + إضافة للزوج المفضل.
- شاشة المفضلة: جدول أزواج، حذف محدد، نقر مزدوج يفتح التحويل بالزوج.
- شاشة التحليل التاريخي: فترة + عملة → إحصاءات (الأدنى/الأعلى/المتوسط) ورسم `Chart` (JOD ثابت 0.709).
- استيراد ملفات JSON متعددة (استبدال تاريخ مكرر، فشل ملف واحد لا يوقف التطبيق).
- طي/توسيع القائمة الجانبية + تسجيل خروج يفرغ المفضلة.

## بنية المشروع

```
CurrencyConverter/
├── CurrencyConverter.sln
├── README.md                  ← هذا الملف
├── docs/                      ← تحليل، معمارية، تقارير المراحل، حالات الاختبار، الأدلة
├── Data/                      ← 2026-12-01.json … 2026-12-05.json (5 ملفات)
└── CurrencyConverter/
    ├── Models/                ← DailyRates, CurrencyInfo, AnalysisPoint, AnalysisResult
    ├── DataAccess/            ← قراءة JSON (JavaScriptSerializer) + RateArchive في الذاكرة
    ├── Services/              ← المصادقة، التحويل، المفضلة، التحليل، الاستيراد، SessionContext
    ├── UI/                    ← Forms (Login/Main/HomePage/Rates/Converter/Favorites/Analysis) + AppTheme
    └── Utilities/             ← Messages, AppPaths, Validation
```

فصل الطبقات (UI / Services / DataAccess / Models / Utilities) مع OOP الأربعة وInterfaces لكل خدمة.

## البناء والتشغيل

1. افتح `CurrencyConverter.sln` في Visual Studio (أو نفّذ MSBuild) — الإصدار: **.NET Framework 4.8**.
2. شغّل المشروع (`F5`) → شاشة الدخول → `Admin` / `123`.

```text
MSBuild.exe CurrencyConverter.sln /p:Configuration=Debug
```

## الاختبارات

- **22/22 PASS** لاختبارات القبول AT-01..AT-22 — التفاصيل: `docs/TestCases.md`.
- خطة الاختبار والتقرير: `docs/11-Phase-11-TestPlan.md`.
- الأدلة (نتائج فحوصات + لقطات): `docs/evidence/`.

## القرارات التقنية (D1–D9)

`JavaScriptSerializer` لقراءة JSON · رسم `System.Windows.Forms.DataVisualization.Chart` · دقة 4 خانات · أسماء عربية للعملات · إعادة استيراد = استبدال · عرض "أحدث تاريخ + 1 USD = X" · رسائل عربية في `Messages` · .NET 4.8 · RTL (`RightToLeft=Yes` + `RightToLeftLayout=false`).

## التوثيق

| الملف | المحتوى |
|-------|---------|
| `docs/01-Requirements-Analysis.md` | تحليل المتطلبات + اختبارات القبول |
| `docs/02-Architecture.md` | المعمارية وهيكل الملفات |
| `docs/06` … `docs/11` | تقارير المراحل التنفيذية |
| `docs/03-Documentation.md` | التوثيق النهائي (الأصناف والتراكيب) |
| `docs/TestCases.md` | جدول حالات الاختبار الكامل |
