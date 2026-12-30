# حالات الاختبار (Test Cases)

### Currency Converter Application — Acceptance Test Cases
**المعايير:** اختبارات القبول AT-01..AT-22 من `docs/01-Requirements-Analysis.md` (قسم 6)

---

## الجدول الكامل

| # | المعرّف | الوصف | القيمة المتوقعة (الوثيقة) | النتيجة الفعلية | المصدر |
|---|---------|------|-------------------------|-----------------|--------|
| AT-01 | دخول `Admin/123` | فتح الشاشة الرئيسية | فتح لوحة الرئيسية | ✅ PASS | `docs/evidence/P6_AT01a_login.png`، `P6_AT01_main.png` |
| AT-02 | كلمة مرور خاطئة | رسالة خطأ + مسح الحقل + عدم فتح النظام | رسالة خطأ + مسح + لا لوحة | ✅ PASS | `docs/evidence/P6_AT02_error.png` |
| AT-03 | الأسعار `01-12-2026` | قيمة ILS | ILS = **3.2482** | ✅ PASS (`3.2482`) | `docs/evidence/rates_probe_result.txt`، `acceptance_probe_result.txt` |
| AT-04 | الأسعار `05-12-2026` | قيمة ILS | ILS = **3.2839** | ✅ PASS (`3.2839`) | `acceptance_probe_result.txt` |
| AT-05 | عدد العملات | عدد العملات | **11** | ✅ PASS (11) | `acceptance_probe_result.txt` |
| AT-06 | إضافة `USD→ILS` مرتين | صف واحد | **صف واحد** | ✅ PASS (count=1) | `acceptance_probe_result.txt` |
| AT-07 | نقر مزدوج على زوج المفضلة | فتح التحويل بالزوج الصحيح | `OpenConverter(USD, ILS)` | ✅ PASS | `acceptance_probe_result.txt` |
| AT-08 | تحليل ILS `01→05` | 5 نقاط + أعلى | أعلى = **3.2904** | ✅ PASS (5 نقاط, أعلى 3.2904) | `analysis_probe_result.txt` |
| AT-09 | `100 USD→ILS` (05-12) | النتيجة | **328.39** | ✅ PASS (`328.3900`) | `converter_probe_result.txt`، `acceptance_probe_result.txt` |
| AT-10 | `100 ILS→EGP` (05-12) | النتيجة | ≈ **1637.6869** | ✅ PASS (`1637.6869`) | `acceptance_probe_result.txt` |
| AT-11 | `100 EGP→ILS` (05-12) | النتيجة | ≈ **6.1062** | ✅ PASS (`6.1062`) | `acceptance_probe_result.txt` |
| AT-12 | زر التبديل بعد AT-09 | حساب معكوس الزوج | معكوس ≈ **30.4516** | ✅ PASS (`30.4516`) | `acceptance_probe_result.txt` |
| AT-13 | إحصاءات ILS `01→05` | الأدنى / المتوسط | 3.2482 / **3.26928** | ✅ PASS | `analysis_probe_result.txt`، `acceptance_probe_result.txt` |
| AT-14 | فترة `03→09-12` | عدد الأيام | **3 نقاط فقط** | ✅ PASS (3) | `analysis_probe_result.txt`، `acceptance_probe_result.txt` |
| AT-15 | فترة بدون بيانات | رسالة "لا توجد بيانات" بدون رسم | رسالة + لا رسم | ✅ PASS | `analysis_probe_result.txt` |
| AT-16 | ترتيب تواريخ معكوس | رسالة تحقق | رسالة تحقق | ✅ PASS | `analysis_probe_result.txt` |
| AT-17 | ملف JSON تالف | رسالة فهم + استمرار العمل | failed=1، dayCount ثابت | ✅ PASS | `acceptance_probe_result.txt` |
| AT-18 | مبلغ سالب/نص/فارغ | رفض مع رسالة | مرفوض + رسالة | ✅ PASS | `acceptance_probe_result.txt` |
| AT-19 | JOD في التحليل | خط أفقي = **0.709** | 5 نقاط كلها 0.709 | ✅ PASS | `analysis_probe_result.txt` |
| AT-20 | تسجيل الخروج | رجوع للدخول + إفراغ المفضلة | count=0 | ✅ PASS | `P6_AT20_login.png`، `acceptance_probe_result.txt` |
| AT-21 | طي/توسيع القائمة | يعمل بلا تأثير على المحتوى | PASS | ✅ PASS | `P6_AT21_collapsed.png` |
| AT-22 | حذف زوج من المفضلة | اختفاء الصف وتحديث الجدول | count=0 | ✅ PASS | `acceptance_probe_result.txt` |

**النتيجة الكلية: 22/22 PASS.**

---

## جداول دالة الاختبارات

| الوصف | القيمة الفعلية |
|---------|---------------|
| AT-03 | ILS(01-12-2026)=3.2482 |
| AT-04 | ILS(05-12-2026)=3.2839 |
| AT-05 | عدد العملات=11 |
| AT-06 | add1=True, add2=False, count=1 |
| AT-07 | OpenConverter(USD, ILS) calls=1 |
| AT-09 | 100 USD→ILS=328.3900 |
| AT-10 | 100 ILS→EGP=1637.6869 |
| AT-11 | 100 EGP→ILS=6.1062 |
| AT-12 | 100 ILS→USD=30.4516 |
| AT-13 | عدد=5, min=3.2482, max=3.2904, avg=3.26928 |
| AT-14 | عدد=3 |
| AT-19 | عدد=5, كلها 0.709 |
| AT-17 | success=0, failed=1, dayCount=5 |
| AT-20 | count=0 |

(ملاحظة: AT-01، AT-02، AT-20(UI)، AT-21 موثّقة بقطع لقطات PrintWindow في `docs/evidence/`.)

---

## أنواع الاختبارات

- **اختبارات منطقية/برمجية:** تنفيذ كائنات الفرشات والخدمات مباشرة عبر برنامج مساعد (`acceptanceprobe`) — AT-03..AT-19 (المنفَّذة برمجياً) وAT-20 (EndSession) وAT-22.
- **اختبارات واجهية:** لقطات PrintWindow — AT-01، AT-02، AT-20، AT-21.
- **اختبار يدوي مُسلسل:** خطوات موثّقة في تقرير المرحلة 11 (`11-Phase-11-TestPlan.md`، القسم 4).
