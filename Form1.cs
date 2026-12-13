using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace LibraryOtomation
{
	public partial class SignInForm : Form
	{
		Functions functions = new Functions();
		public SignInForm()
		{
			InitializeComponent();
		}

		private void label1_Click(object sender, EventArgs e)
		{
			
		}

		private void signInBtn_Click(object sender, EventArgs e)
		{
			string email = emailTxtBox.Text.Trim();
			string password = passwordTxtBox.Text;

			if (!functions.isValidEmail(email))
			{
				MessageBox.Show("Geçersiz e-posta");
				return;
			}

			if (string.IsNullOrEmpty(password))
			{
				MessageBox.Show("Lütfen şifrenizi giriniz.");
				return;
			}

			try
			{
				UserInfo user = DatabaseFunctions.Login(email, password);
				if (user == null)
				{
					MessageBox.Show("E-posta veya şifre hatalı.");
					return;
				}

				MessageBox.Show("Giriş başarılı! Hoş geldiniz, " + user.FullName + " (" + user.RoleName + ")");

				if (user.MustChangePassword)
					MessageBox.Show("Güvenliğiniz için lütfen şifrenizi değiştiriniz.");

				// TODO: open the role-specific main form here
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
