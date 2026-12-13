using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace LibraryOtomation
{
	public partial class ForgotPasswordForm : Form
	{
		private readonly Functions _functions = new Functions();
		private string _requestedEmail;

		public string ResetEmail { get; private set; }

		public ForgotPasswordForm() : this(null)
		{
		}

		public ForgotPasswordForm(string initialEmail)
		{
			InitializeComponent();
			ApplyTheme();

			if (!string.IsNullOrWhiteSpace(initialEmail))
				txtEmail.Text = initialEmail.Trim();
		}

		private void ApplyTheme()
		{
			UiTheme.ApplyFormBase(this);

			pnlBanner.BackColor = UiTheme.WalnutDark;
			lblTitle.Font = UiTheme.TitleFont;
			lblTitle.ForeColor = UiTheme.LightCream;
			lblSubtitle.Font = UiTheme.SmallFont;
			lblSubtitle.ForeColor = UiTheme.TanBorder;

			UiTheme.StyleCard(pnlStepRequest);
			UiTheme.StyleCard(pnlStepReset);

			lblStep1Title.Font = UiTheme.SectionFont;
			lblStep1Title.ForeColor = UiTheme.InkDark;
			lblStep2Title.Font = UiTheme.SectionFont;
			lblStep2Title.ForeColor = UiTheme.InkDark;

			Label[] mutedLabels = { lblEmail, lblCode, lblNewPassword, lblConfirmPassword, lblPasswordHint };
			foreach (Label lbl in mutedLabels)
				lbl.ForeColor = UiTheme.InkMuted;

			lblPasswordHint.Font = UiTheme.SmallFont;
			lblCodeNotice.Font = UiTheme.ButtonFont;
			lblCodeNotice.ForeColor = UiTheme.ForestGreen;

			TextBox[] inputs = { txtEmail, txtCode, txtNewPassword, txtConfirmPassword };
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			UiTheme.StylePrimaryButton(btnSendCode);
			UiTheme.StylePrimaryButton(btnResetPassword);
			UiTheme.StyleSecondaryButton(btnClose);
		}

		private static string GenerateSixDigitCode()
		{
			using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
			{
				byte[] bytes = new byte[4];
				int maxValid = (int.MaxValue / 1000000) * 1000000;
				int value;
				do
				{
					rng.GetBytes(bytes);
					value = BitConverter.ToInt32(bytes, 0) & int.MaxValue;
				}
				while (value >= maxValid);

				return (value % 1000000).ToString("D6");
			}
		}

		private void chkShowResetPasswords_CheckedChanged(object sender, EventArgs e)
		{
			bool show = chkShowResetPasswords.Checked;
			txtNewPassword.UseSystemPasswordChar = !show;
			txtConfirmPassword.UseSystemPasswordChar = !show;
		}

		private void btnSendCode_Click(object sender, EventArgs e)
		{
			string email = txtEmail.Text.Trim();
			if (!_functions.isValidEmail(email))
			{
				MessageBox.Show("Geçerli bir e-posta adresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtEmail.Focus();
				return;
			}

			try
			{
				string code = GenerateSixDigitCode();
				DatabaseFunctions.RequestPasswordResetAndQueueMail(email, code, 5);

				_requestedEmail = email.ToLowerInvariant();
				lblCodeNotice.Text = "Doğrulama kodu MailQueue tablosuna kaydedildi (5 dakika geçerli).\nDemo Kodu: " + code;
				lblCodeNotice.Visible = true;
				pnlStepReset.Enabled = true;
				AcceptButton = btnResetPassword;
				txtCode.Focus();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Kod Gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnResetPassword_Click(object sender, EventArgs e)
		{
			string email = string.IsNullOrEmpty(_requestedEmail) ? txtEmail.Text.Trim() : _requestedEmail;
			string code = txtCode.Text.Trim();
			string newPassword = txtNewPassword.Text;

			if (string.IsNullOrEmpty(code))
			{
				MessageBox.Show("Lütfen doğrulama kodunu giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtCode.Focus();
				return;
			}

			if (!_functions.isValidPassword(newPassword))
			{
				MessageBox.Show("Yeni şifre en az 8 karakter olmalı ve büyük harf, küçük harf, rakam ile özel karakter (!@#$%^&*()-+) içermelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtNewPassword.Focus();
				return;
			}

			if (newPassword != txtConfirmPassword.Text)
			{
				MessageBox.Show("Girilen şifreler uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtConfirmPassword.Focus();
				return;
			}

			if (!UiTheme.ConfirmAction(email.ToLowerInvariant() + " hesabının şifresini sıfırlamak istediğinize emin misiniz?", "Şifre Sıfırlama Onayı"))
				return;

			try
			{
				DatabaseFunctions.ResetPasswordByCode(email, code, newPassword);
				ResetEmail = email.ToLowerInvariant();

				MessageBox.Show("Şifreniz başarıyla sıfırlandı. Yeni şifrenizle giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				DialogResult = DialogResult.OK;
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Şifre Sıfırlama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}
	}
}
