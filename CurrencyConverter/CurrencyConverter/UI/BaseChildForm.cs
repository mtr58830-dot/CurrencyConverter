using System.Windows.Forms;

namespace CurrencyConverter.UI
{
    /// <summary>
    /// الشكل الأب لجميع الشاشات الفرعية داخل اللوحة الرئيسية (FR-07):
    /// • غير مستوى (تُعرض داخل Panel)
    /// • تعبئة كاملة للمنطقة المتاحة
    /// • RTL + ثيم موحّد
    /// • RefreshView() تُستدعى عند كل عرض لتحديث البيانات (Inheritance + Polymorphism)
    /// </summary>
    public abstract class BaseChildForm : Form
    {
        protected BaseChildForm()
        {
            TopLevel = false;
            FormBorderStyle = FormBorderStyle.None;
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            Font = AppTheme.DefaultFont;
            RightToLeft = RightToLeft.Yes;
            // قرار D9: RTL للنص فقط داخل الشاشات الفرعية دون عكس الإحداثيات.
            // السبب (مُثبَّت تجريبياً): RightToLeftLayout=true يعكس X للأبناء المباشرين
            // ويجعل مخرجات PrintWindow معكوسة. النصوص تبقى RTL عبر RightToLeft،
            // والمحاذاة تُضبط بقيم معاكسة (MiddleLeft = يمين بصرياً).
            RightToLeftLayout = false;
        }

        /// <summary>التنقل إلى شاشات أخرى — تُحقنها الشاشة الرئيسية عند الاستضافة.</summary>
        public IAppNavigator Navigator { get; set; }

        /// <summary>
        /// تحديث محتوى الشاشة قبل عرضها (تُنفَّذ بشكل مختلف في كل شاشة — Polymorphism).
        /// </summary>
        public abstract void RefreshView();
    }
}
