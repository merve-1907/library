using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffAccountControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
		private readonly Functions _functions = new Functions();

		public StaffAccountControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			UiTheme.StyleCard(pnlProfileCard);
			UiTheme.StyleCard(pnlUpdateCredsCard);

			lblProfileCardTitle.Font = UiTheme.SectionFont;
			lblProfileCardTitle.ForeColor = UiTheme.InkDark;
			lblUpdateCredsTitle.Font = UiTheme.SectionFont;
			lblUpdateCredsTitle.ForeColor = UiTheme.InkDark;

			Label[] muted =
			{
				lblCurrentPassword, lblNewEmail, lblNewPhone, lblNewPassword,
				lblNewPasswordConfirm, lblPasswordRuleHint
			};
			foreach (Label lbl in muted)
				lbl.ForeColor = UiTheme.InkMuted;

			TextBox[] inputs = { txtCurrentPassword, txtNewEmail, txtNewPhone, txtNewPassword, txtNewPasswordConfirm };
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			UiTheme.StylePrimaryButton(btnUpdateAccount);
		}

		private bool IsAdminUser
		{
			get { return _currentUser != null && _currentUser.RoleId == 1; }
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;
			ConfigureEmailChangeVisibility();
			RefreshData();
		}

		private void ConfigureEmailChangeVisibility()
		{
			bool isAdmin = IsAdminUser;
			lblNewEmail.Visible = isAdmin;
			txtNewEmail.Visible = isAdmin;
			if (!isAdmin)
				txtNewEmail.Clear();

			lblUpdateCredsTitle.Text = isAdmin ? "İletişim ve Şifre Güncelleme" : "Telefon ve Şifre Güncelleme";

			int offset = isAdmin ? 0 : -54;
			lblNewPhone.Top = 168 + offset;
			txtNewPhone.Top = 188 + offset;
			lblNewPassword.Top = 220 + offset;
			txtNewPassword.Top = 240 + offset;
			lblNewPasswordConfirm.Top = 272 + offset;
			txtNewPasswordConfirm.Top = 292 + offset;
			lblPasswordRuleHint.Top = 326 + offset;
			btnUpdateAccount.Top = 372 + offset;
		}

		public void RefreshData()
		{
			if (_currentUser == null) return;
			DataRow profile = DatabaseFunctions.GetUserProfile(_currentUser.UserId);
			if (profile == null) return;

			string staffNo = profile["StudentOrStaffNo"] == DBNull.Value ? "-" : Convert.ToString(profile["StudentOrStaffNo"]);
			string phone = profile["Phone"] == DBNull.Value ? "-" : Convert.ToString(profile["Phone"]);

			lblProfileNameVal.Text = "Ad Soyad: " + profile["FullName"];
			lblProfileEmailVal.Text = "E-posta: " + profile["Email"];
			lblProfileNoVal.Text = "Personel No: " + staffNo;
			lblProfilePhoneVal.Text = "Telefon: " + phone;
			lblProfileRoleVal.Text = "Rol: " + profile["RoleName"];
			lblProfileRuleVal.Text = "Üyelik Kuralı: " + profile["RuleName"];

			txtNewPhone.Text = phone == "-" ? string.Empty : phone;
		}

		private void btnUpdateAccount_Click(object sender, EventArgs e)
		{
			string currentPassword = txtCurrentPassword.Text;
			string newEmail = IsAdminUser && !string.IsNullOrWhiteSpace(txtNewEmail.Text)
				? txtNewEmail.Text.Trim()
				: null;
			string newPhone = string.IsNullOrWhiteSpace(txtNewPhone.Text) ? null : txtNewPhone.Text.Trim();
			string newPassword = string.IsNullOrEmpty(txtNewPassword.Text) ? null : txtNewPassword.Text;

			if (string.IsNullOrEmpty(currentPassword))
			{
				MessageBox.Show("Değişiklik yapmak için mevcut şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (newEmail != null && !_functions.isValidEmail(newEmail))
			{
				MessageBox.Show("Geçerli bir e-posta adresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (newPassword != null)
			{
				if (!_functions.isValidPassword(newPassword))
				{
					MessageBox.Show("Yeni şifre en az 8 karakter olmalı ve büyük harf, küçük harf, rakam ile özel karakter (!@#$%^&*()-+) içermelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
				if (newPassword != txtNewPasswordConfirm.Text)
				{
					MessageBox.Show("Yeni şifre ile tekrarı uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
			}

			string confirmMsg = newPassword != null
				? "Hesap bilgilerinizi ve şifrenizi güncellemek istediğinize emin misiniz?"
				: "Hesap bilgilerinizi güncellemek istediğinize emin misiniz?";
			if (!UiTheme.ConfirmAction(confirmMsg, "Hesap Güncelleme Onayı"))
				return;

			try
			{
				DatabaseFunctions.UpdateAccountCredentials(_currentUser.UserId, currentPassword, newEmail, newPassword, newPhone);
				if (newEmail != null) _currentUser.Email = newEmail.ToLowerInvariant();
				if (newPassword != null) _currentUser.MustChangePassword = false;

				txtCurrentPassword.Clear();
				txtNewEmail.Clear();
				txtNewPassword.Clear();
				txtNewPasswordConfirm.Clear();

				RefreshData();
				MessageBox.Show("Hesap bilgileriniz güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
