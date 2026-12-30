using System;
using System.Windows.Forms;
using CurrencyConverter.Services;
using CurrencyConverter.Utilities;
using CurrencyConverter.Utilities.Validation;

namespace CurrencyConverter.UI.Forms
{
    /// <summary>
    /// شاشة تسجيل الدخول (FR-01 إلى FR-05):
    /// • بيانات الدخول: Admin / 123
    /// • كلمة المرور تُخفي الأحرف
    /// • النجاح → الشاشة الرئيسية
    /// • الفشل → رسالة مناسبة + مسح كلمة المرور فقط
    /// • إغلاق النافذة دون نجاح → إنهاء التطبيق
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly SessionContext _session = SessionContext.Instance;

        public LoginForm()
        {
            InitializeComponent();
            AppTheme.ApplyStandard(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            // ── التحقق من المدخلات (Input Validation) ──
            var rules = new ValidationRule[]
            {
                new RequiredTextRule(txtUsername.Text, Messages.RequiredField),
                new RequiredTextRule(txtPassword.Text, Messages.RequiredField)
            };

            foreach (ValidationRule rule in rules)
            {
                if (!rule.IsValid())
                {
                    ShowError(rule.ErrorMessage);
                    return;
                }
            }

            // ── المصادقة ──
            if (_session.Authentication.Authenticate(txtUsername.Text, txtPassword.Text))
            {
                _session.StartSession(txtUsername.Text.Trim());

                var main = new MainForm(this);
                main.Show();
                this.Hide();
            }
            else
            {
                // AT-02: رسالة خطأ + مسح كلمة المرور (وإبقاء اسم المستخدم)
                ShowError(Messages.LoginFailed);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // FR-05: إغلاق نافذة الدخول دون نجاح = نهاية محاولة الدخول (خروج كامل)
            if (!_session.IsAuthenticated && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        /// <summary>تُستدعى عند العودة من تسجيل الخروج: إعادة الحقول لحالة نظيفة.</summary>
        public void PrepareForNewAttempt()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            lblError.Visible = false;
            txtUsername.Focus();
        }
    }
}
