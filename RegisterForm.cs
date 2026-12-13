using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation
{
	public partial class RegisterForm : Form
	{
		private readonly Functions _functions = new Functions();

		public string RegisteredEmail { get; private set; }

		public RegisterForm()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			UiTheme.ApplyFormBase(this);

			pnlBanner.BackColor = UiTheme.WalnutDark;
			lblTitle.Font = UiTheme.TitleFont;
			lblTitle.ForeColor = UiTheme.LightCream;
			lblSubtitle.Font = UiTheme.SmallFont;
			lblSubtitle.ForeColor = UiTheme.TanBorder;

			UiTheme.StyleCard(pnlCard);
			lblCardTitle.Font = UiTheme.SectionFont;
			lblCardTitle.ForeColor = UiTheme.InkDark;

			Label[] mutedLabels =
			{
				lblFullName, lblEmail, lblStudentOrStaffNo, lblPhone,
				lblPassword, lblPasswordConfirm, lblPasswordHint
			};
			foreach (Label lbl in mutedLabels)
				lbl.ForeColor = UiTheme.InkMuted;

			lblAllowedDomains.Font = UiTheme.SmallFont;
			lblAllowedDomains.ForeColor = UiTheme.WarmCedar;
			lblPasswordHint.Font = UiTheme.SmallFont;

			TextBox[] inputs = { txtFullName, txtEmail, txtStudentOrStaffNo, txtPhone, txtPassword, txtPasswordConfirm };
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			UiTheme.StylePrimaryButton(btnRegister);
			UiTheme.StyleSecondaryButton(btnCancel);
		}

		private void RegisterForm_Load(object sender, EventArgs e)
		{
			if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
				return;

			LoadAllowedDomainsHint();
		}

		private void LoadAllowedDomainsHint()
		{
			try
			{
				DataTable table = DatabaseFunctions.GetAllowedSelfRegistrationDomains();
				if (table.Rows.Count == 0)
				{
					lblAllowedDomains.Text = "Şu anda bireysel kayıt açık bir e-posta uzantısı bulunmuyor.";
					return;
				}

				List<string> items = new List<string>();
				foreach (DataRow row in table.Rows)
					items.Add(row["DomainName"] + " (" + row["RoleName"] + ")");

				lblAllowedDomains.Text = "İzin verilenler: " + string.Join(", ", items.ToArray());
			}
			catch
			{
				lblAllowedDomains.Text = "Okul e-posta adresiniz ile kayıt olabilirsiniz.";
			}
		}

		private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
		{
			bool show = chkShowPassword.Checked;
			txtPassword.UseSystemPasswordChar = !show;
			txtPasswordConfirm.UseSystemPasswordChar = !show;
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}

		private void btnRegister_Click(object sender, EventArgs e)
		{
			string fullName = txtFullName.Text.Trim();
			string email = txtEmail.Text.Trim();
			string studentNo = string.IsNullOrWhiteSpace(txtStudentOrStaffNo.Text) ? null : txtStudentOrStaffNo.Text.Trim();
			string phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
			string password = txtPassword.Text;

			if (string.IsNullOrEmpty(fullName))
			{
				MessageBox.Show("Lütfen adınızı ve soyadınızı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtFullName.Focus();
				return;
			}

			if (!_functions.isValidEmail(email))
			{
				MessageBox.Show("Geçerli bir e-posta adresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtEmail.Focus();
				return;
			}

			if (!_functions.isValidPassword(password))
			{
				MessageBox.Show("Şifre en az 8 karakter olmalı ve büyük harf, küçük harf, rakam ile özel karakter (!@#$%^&*()-+) içermelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtPassword.Focus();
				return;
			}

			if (password != txtPasswordConfirm.Text)
			{
				MessageBox.Show("Girilen şifreler uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtPasswordConfirm.Focus();
				return;
			}

			try
			{
				DatabaseFunctions.RegisterMember(fullName, email, password, studentNo, phone);
				RegisteredEmail = email.ToLowerInvariant();

				MessageBox.Show("Kaydınız başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				DialogResult = DialogResult.OK;
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
