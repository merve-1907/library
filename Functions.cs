using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryOtomation
{
	internal class Functions
	{

		public bool isValidEmail(string email)
		{
			try
			{
				var addr = new System.Net.Mail.MailAddress(email);
				return addr.Address == email;
			}
			catch
			{
				return false;
			}
		}

		public bool isValidPassword(string password)
		{
			// the password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character
			if (password.Length < 8)
				return false;

			bool hasUppercase = false;
			bool hasLowercase = false;
			bool hasDigit = false;
			bool hasSpecial = false;
			string specialCharacters = "!@#$%^&*()-+";

			foreach (char c in password)
			{
				hasUppercase |= char.IsUpper(c);
				hasLowercase |= char.IsLower(c);
				hasDigit |= char.IsDigit(c);
				hasSpecial |= specialCharacters.Contains(c);
			}

			return hasUppercase && hasLowercase && hasDigit && hasSpecial;
		}






	}
}
