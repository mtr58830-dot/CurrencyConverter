using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    /// <summary>
    /// الهوية البصرية الموحدة لكل الشاشات (منتج واحد متناسق).
    /// ألوان هادئة احترافية + خط عربي واضح + تهيئة RTL.
    /// </summary>
    public static class AppTheme
    {
        // ── الألوان ──
        public static readonly Color Primary = Color.FromArgb(31, 58, 95);      // كحلي رئيسي
        public static readonly Color PrimaryDark = Color.FromArgb(24, 45, 74);
        public static readonly Color Accent = Color.FromArgb(46, 134, 193);     // أزرق هادئ
        public static readonly Color AccentHover = Color.FromArgb(38, 116, 167);
        public static readonly Color Background = Color.FromArgb(245, 247, 250);
        public static readonly Color Surface = Color.White;
        public static readonly Color TextDark = Color.FromArgb(45, 52, 54);
        public static readonly Color TextMuted = Color.FromArgb(99, 110, 114);
        public static readonly Color TextOnPrimary = Color.FromArgb(223, 230, 238);
        public static readonly Color Error = Color.FromArgb(192, 57, 43);
        public static readonly Color Success = Color.FromArgb(39, 174, 96);
        public static readonly Color Border = Color.FromArgb(214, 220, 228);
        public static readonly Color DangerOnPrimary = Color.FromArgb(255, 190, 180);

        // ── الخطوط (تدعم العربية بوضوح) ──
        public static readonly Font DefaultFont = new Font("Segoe UI", 10f);
        public static readonly Font SmallFont = new Font("Segoe UI", 9f);
        public static readonly Font BoldFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font CardTitleFont = new Font("Segoe UI", 12f, FontStyle.Bold);

        /// <summary>
        /// يطبّق الإعدادات الأساسية على أي نافذة:
        /// RTL + خط + ألوان الخلفية والنص.
        /// </summary>
        /// <remarks>
        /// قرار D9: نُبقي <c>RightToLeft = Yes</c> (اتجاه النص العربي) لكن نُغلق
        /// <c>RightToLeftLayout</c>. السبب مُختبَر تجريبياً على .NET Framework 4.8:
        /// <list type="number">
        /// <item><description><c>RightToLeftLayout = true</c> يعكس إحداثيات الأبناء
        /// المباشرين للنافذة (لوحة بـ Left=1040 ظهرت عند 0) فيصير تحديد المواقع
        /// اليدوي مضللاً.</description></item>
        /// <item><description>وهو يجعل مخرجات <c>PrintWindow</c> (طريقة توثيق
        /// اللقطات) معكوسة بالكامل، فيصعب إثبات واجهة صحيحة بالصور.</description></item>
        /// </list>
        /// أما <c>RightToLeft = Yes</c> فيعكس المحاذاة الأفقية للنصوص:
        /// <c>Label.TextAlign = MiddleRight</c> تُرسم بصرياً يساراً، و<c>MiddleLeft</c>
        /// تُرسم يميناً؛ و<c>TextBox.TextAlign = Left</c> تُرسم يميناً (وهذا ما نريد).
        /// لذا نستعمل قيم المحاذاة المعاكسة للعناصر النصية — موثّقة في docs/02.
        /// </remarks>
        public static void ApplyStandard(Form form)
        {
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = false;
            form.Font = DefaultFont;
            form.BackColor = Background;
            form.ForeColor = TextDark;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        /// <summary>يزوّد زر مسطحاً بإعداد موحد (بدون حواف ثقيلة).</summary>
        public static void Flat(Button button, Color back, Color fore)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = back;
            button.ForeColor = fore;
            button.Cursor = Cursors.Hand;
        }
    }
}
