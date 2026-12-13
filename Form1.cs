using System;
using System.Windows.Forms;

namespace LibraryOtomation
{
	public partial class SignInForm : Form
	{
		private readonly Functions functions = new Functions();

		public SignInForm()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			UiTheme.ApplyFormBase(this);
			pnlBanner.BackColor = UiTheme.WalnutDark;
			lblAppTitle.Font = UiTheme.TitleFont;
			lblAppTitle.ForeColor = UiTheme.LightCream;
			lblAppSubtitle.Font = UiTheme.BodyFont;
			lblAppSubtitle.ForeColor = UiTheme.TanBorder;

			UiTheme.StyleCard(pnlLoginCard);
			lblCardTitle.Font = UiTheme.SectionFont;
			lblCardTitle.ForeColor = UiTheme.InkDark;
			label1.ForeColor = UiTheme.InkMuted;
			label2.ForeColor = UiTheme.InkMuted;

			UiTheme.StyleTextBox(emailTxtBox);
			UiTheme.StyleTextBox(passwordTxtBox);
			UiTheme.StylePrimaryButton(signInBtn);
			UiTheme.StyleSecondaryButton(signInAsGuestBtn);
			UiTheme.StyleLinkLabel(lnkRegister);
			UiTheme.StyleLinkLabel(lnkForgotPassword);
		}

		private void label1_Click(object sender, EventArgs e)
		{
		}

		private void togglePswVisibilityCheckBox_CheckedChanged(object sender, EventArgs e)
		{
			passwordTxtBox.UseSystemPasswordChar = !togglePswVisibilityCheckBox.Checked;
		}

		private void OpenWorkspace(Form workspace, Func<bool> wasSignedOut)
		{
			workspace.FormClosed += (s, args) =>
			{
				if (wasSignedOut())
				{
					passwordTxtBox.Clear();
					this.Show();
					emailTxtBox.Focus();
				}
				else
				{
					this.Close();
				}
			};
			this.Hide();
			workspace.Show();
		}

		private void signInAsGuestBtn_Click(object sender, EventArgs e)
		{
			userMainForm guestForm = new userMainForm(null);
			OpenWorkspace(guestForm, () => guestForm.SignedOut);
		}

		private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			using (RegisterForm registerForm = new RegisterForm())
			{
				if (registerForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(registerForm.RegisteredEmail))
				{
					emailTxtBox.Text = registerForm.RegisteredEmail;
					passwordTxtBox.Clear();
					passwordTxtBox.Focus();
				}
			}
		}

		private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			using (ForgotPasswordForm forgotForm = new ForgotPasswordForm(emailTxtBox.Text.Trim()))
			{
				if (forgotForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(forgotForm.ResetEmail))
				{
					emailTxtBox.Text = forgotForm.ResetEmail;
					passwordTxtBox.Clear();
					passwordTxtBox.Focus();
				}
			}
		}

		private void signInBtn_Click(object sender, EventArgs e)
		{
			string email = emailTxtBox.Text.Trim();
			string password = passwordTxtBox.Text;

			if (!functions.isValidEmail(email))
			{
				MessageBox.Show("Geçersiz e-posta adresi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Lütfen şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				UserInfo user = DatabaseFunctions.Login(email, password);
				if (user == null)
				{
					MessageBox.Show("E-posta veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (user.MustChangePassword)
					MessageBox.Show("Güvenliğiniz için lütfen şifrenizi değiştiriniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

				if (user.RoleId == 7 || user.RoleId == 8)
				{
					userMainForm memberForm = new userMainForm(user);
					OpenWorkspace(memberForm, () => memberForm.SignedOut);
				}
				else if (user.RoleId >= 1 && user.RoleId <= 6)
				{
					staffMainForm staffForm = new staffMainForm(user);
					OpenWorkspace(staffForm, () => staffForm.SignedOut);
				}
				else
				{
					MessageBox.Show("Tanımsız kullanıcı rolü: " + user.RoleName, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
