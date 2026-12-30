using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverter.Services;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// الشاشة الرئيسية / اللوحة (FR-06 إلى FR-10):
    /// • قائمة تنقل جانبية يمينية قابلة للطي
    /// • منطقة محتوى تستضيف الشاشات الفرعية (Form داخل Panel)
    /// • تنفيذ IAppNavigator للتنقل بين الشاشات
    /// • تسجيل الخروج ينهي الجلسة ويمسح المفضلة ويعيد شاشة الدخول
    /// </summary>
    public partial class MainForm : Form, IAppNavigator
    {
        private const int ExpandedWidth = 240;
        private const int CollapsedWidth = 64;

        private readonly SessionContext _session = SessionContext.Instance;
        private readonly Form _loginWindow;
        private readonly Dictionary<AppScreen, BaseChildForm> _screens =
            new Dictionary<AppScreen, BaseChildForm>();
        private readonly Dictionary<AppScreen, Button> _menuButtons =
            new Dictionary<AppScreen, Button>();
        private readonly Dictionary<Button, string> _fullTexts =
            new Dictionary<Button, string>();
        private readonly Dictionary<Button, string> _symbols =
            new Dictionary<Button, string>();

        private bool _sidebarExpanded = true;
        private bool _loggingOut;
        private AppScreen? _currentScreen;

        public MainForm(Form loginWindow)
        {
            InitializeComponent();
            AppTheme.ApplyStandard(this);
            _loginWindow = loginWindow;

            WireMenu();
            ApplySidebarState();

            // إعادة حساب المواضع عند أي تغيير حجم (معايرة القائمة الجانبية والمنطقة المتاحة)
            this.Resize += (s, e) => ApplySidebarState();

            // FR-09: فتح الصفحة الرئيسية تلقائياً بعد دخول المستخدم للوحة
            this.Load += (s, e) => NavigateTo(AppScreen.Home);
        }

        // ───────── تهيئة القائمة ─────────
        private void WireMenu()
        {
            WireMenuButton(btnHome, AppScreen.Home, "الرئيسية", "\u2302");              // ⌂
            WireMenuButton(btnRates, AppScreen.Rates, "أسعار العملات", "$");
            WireMenuButton(btnConverter, AppScreen.Converter, "تحويل العملات", "\u21C4"); // ⇄
            WireMenuButton(btnFavorites, AppScreen.Favorites, "المفضلة", "\u2605");      // ★
            WireMenuButton(btnAnalysis, AppScreen.Analysis, "التحليل التاريخي", "\u03A3"); // Σ

            _fullTexts[btnLogout] = "تسجيل الخروج";
            _symbols[btnLogout] = "\u23FB";                                             // ⏻
            btnLogout.Click += (s, e) => Logout();

            btnToggle.Click += (s, e) => ToggleSidebar();
        }

        private void WireMenuButton(Button button, AppScreen screen, string fullName, string symbol)
        {
            _menuButtons[screen] = button;
            _fullTexts[button] = fullName;
            _symbols[button] = symbol;
            button.Tag = screen;
            button.Click += MenuButton_Click;
            button.MouseEnter += MenuButton_MouseEnter;
            button.MouseLeave += MenuButton_MouseLeave;
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            if (button.Tag is AppScreen)
            {
                NavigateTo((AppScreen)button.Tag);
            }
        }

        private void MenuButton_MouseEnter(object sender, EventArgs e)
        {
            var button = (Button)sender;
            if (button.Enabled)
            {
                button.BackColor = AppTheme.Accent;
            }
        }

        private void MenuButton_MouseLeave(object sender, EventArgs e)
        {
            UpdateMenuColors();
        }

        // ───────── التنقل (IAppNavigator) ─────────
        public void NavigateTo(AppScreen screen)
        {
            BaseChildForm form = GetOrCreateScreen(screen);
            if (form == null)
                return;

            // إخفاء كل الشاشات الأخرى (الشاشات تُنشأ مرة واحدة وتُخفى — أداء وحفاظ على الحالة)
            foreach (var pair in _screens)
            {
                if (!ReferenceEquals(pair.Value, form) && pair.Value.Visible)
                {
                    pair.Value.Hide();
                }
            }

            if (!form.Visible)
            {
                form.Show();
            }
            form.BringToFront();
            form.RefreshView();

            _currentScreen = screen;
            UpdateMenuColors();
        }

        public void OpenConverter(string fromCode, string toCode)
        {
            NavigateTo(AppScreen.Converter);

            // FR-26: تحديد الزوج مسبقاً في ConverterForm
            BaseChildForm target = null;
            if (_screens.TryGetValue(AppScreen.Converter, out target) && target is ConverterForm converterForm)
            {
                converterForm.SetPair(fromCode, toCode);
            }
        }

        public void Logout()
        {
            // FR-10: إنهاء الجلسة + مسح المفضلة + العودة لشاشة الدخول
            _session.EndSession();
            _loggingOut = true;

            Hide();
            var login = _loginWindow as LoginForm;
            if (login != null)
            {
                login.PrepareForNewAttempt();
            }
            _loginWindow.Show();
            _loginWindow.Activate();
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // إغلاق اللوحة = إنهاء التطبيق (FR-05/FR-10):
            //   • تسجيل الخروج يمرّ بـ _loggingOut=true فلا ننهي التطبيق (نعود لشاشة الدخول)
            //   • استدعاء Application.Exit() نفسه يغلق هذه النافذة بـ ApplicationExitCall
            //     فلا نعيد الاستدعاء (تجنّب التكرار)
            // أي سبب آخر (نقرة ✕، إدارة المهام، إغلاق النظام) = نهاية التطبيق.
            // ملاحظة مُختبَّرة: WinForms قد يُرجع TaskManagerClosing لرسالة إغلاق عادية،
            // لذا لا نقيّد الشرط بـ UserClosing وحده.
            if (_loggingOut)
                return;
            if (e.CloseReason == CloseReason.ApplicationExitCall ||
                e.CloseReason == CloseReason.FormOwnerClosing)
                return;

            Application.Exit();
        }

        // ───────── إنشاء الشاشات عند الطلب (مرة واحدة لكل شاشة) ─────────
        private BaseChildForm GetOrCreateScreen(AppScreen screen)
        {
            BaseChildForm existing;
            if (_screens.TryGetValue(screen, out existing))
                return existing;

            BaseChildForm created = null;
            switch (screen)
            {
                case AppScreen.Home:
                    created = new HomePageForm();
                    break;
                case AppScreen.Rates:
                    created = new RatesForm();
                    break;
                case AppScreen.Converter:
                    created = new ConverterForm();
                    break;
                case AppScreen.Favorites:
                    created = new FavoritesForm();
                    break;
                case AppScreen.Analysis:
                    created = new AnalysisForm();
                    break;
            }

            if (created == null)
                return null;

            created.Navigator = this;
            panelContent.Controls.Add(created);
            _screens[screen] = created;
            return created;
        }

        // ───────── القائمة الجانبية القابلة للطي (FR-06) ─────────
        private void ToggleSidebar()
        {
            _sidebarExpanded = !_sidebarExpanded;
            ApplySidebarState();
        }

        private void ApplySidebarState()
        {
            int width = _sidebarExpanded ? ExpandedWidth : CollapsedWidth;
            int contentWidth = ClientSize.Width - width;

            // القائمة تُرسم بصرياً على اليمين، ومنطقة المحتوى على اليسار (RTL).
            // ملاحظة: RightToLeftLayout=false (قرار D9) → الإحداثيات تُقرأ كما هي مكتوبة.
            panelSidebar.Width = width;
            panelSidebar.Left = ClientSize.Width - width;
            panelContent.Width = contentWidth;
            panelContent.Left = 0;

            // العنوان
            if (_sidebarExpanded)
            {
                lblBrand.Text = "محوّل العملات";
                lblBrand.Location = new System.Drawing.Point(56, 16);
                lblBrand.Size = new System.Drawing.Size(170, 40);
                lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            }
            else
            {
                lblBrand.Text = "CC";
                lblBrand.Location = new System.Drawing.Point(0, 16);
                lblBrand.Size = new System.Drawing.Size(64, 40);
                lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            }

            // نصوص الأزرار: كاملة أو رموز عند الطي
            foreach (var pair in _menuButtons)
            {
                Button b = pair.Value;
                b.Text = _sidebarExpanded ? _fullTexts[b] : _symbols[b];
                b.TextAlign = _sidebarExpanded
                    ? System.Drawing.ContentAlignment.MiddleLeft
                    : System.Drawing.ContentAlignment.MiddleCenter;
            }
            btnLogout.Text = _sidebarExpanded ? _fullTexts[btnLogout] : _symbols[btnLogout];
            btnLogout.TextAlign = _sidebarExpanded
                ? System.Drawing.ContentAlignment.MiddleLeft
                : System.Drawing.ContentAlignment.MiddleCenter;

            UpdateMenuColors();
        }

        private void UpdateMenuColors()
        {
            foreach (var pair in _menuButtons)
            {
                Button b = pair.Value;
                bool active = _currentScreen.HasValue && _currentScreen.Value == pair.Key;
                b.BackColor = active ? AppTheme.AccentHover : AppTheme.Primary;
                b.ForeColor = active ? System.Drawing.Color.White : AppTheme.TextOnPrimary;
            }
        }
    }
}
