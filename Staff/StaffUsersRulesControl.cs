using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffUsersRulesControl : UserControl, IStaffModule
	{
		private readonly Functions _functions = new Functions();
		private bool _isLoading;

		public StaffUsersRulesControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			foreach (TabPage page in subTabs.TabPages)
				page.BackColor = UiTheme.ParchmentBg;

			Panel[] cards = { pnlUserSearch, pnlUserForm, pnlRuleEdit, pnlDomainForm };
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			Label[] section = { lblUserFormTitle, lblSelectedRuleName, lblDomainFormTitle };
			foreach (Label lbl in section)
			{
				lbl.Font = UiTheme.SectionFont;
				lbl.ForeColor = UiTheme.InkDark;
			}

			Label[] muted =
			{
				lblUserFullName, lblUserEmail, lblUserNo, lblUserPhone, lblUserRole,
				lblUserRule, lblTempPassword, lblMaxBooks, lblBookDays, lblBookRenDays,
				lblMaxMulti, lblMultiDays, lblMultiRenDays, lblMaxReserves, lblReserveHours,
				lblReserveRenHours, lblMaxRenewals, lblRecallDays, lblBookLostDays,
				lblMultiLostDays, lblRuleFee, lblDomainName, lblDomainRole, lblDomainRule
			};
			foreach (Label lbl in muted)
				lbl.ForeColor = UiTheme.InkMuted;

			TextBox[] inputs =
			{
				txtUserSearch, txtUserFullName, txtUserEmail, txtUserNo, txtUserPhone,
				txtTempPassword, txtRuleFee, txtDomainName
			};
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			ComboBox[] combos = { cmbUserRole, cmbUserRule, cmbDomainRole, cmbDomainRule };
			foreach (ComboBox cb in combos)
				UiTheme.StyleComboBox(cb);

			UiTheme.StyleSecondaryButton(btnUserSearch);
			UiTheme.StylePrimaryButton(btnCreateUser);
			UiTheme.StyleSecondaryButton(btnUpdateUser);
			UiTheme.StyleDangerButton(btnResetUserPass);
			UiTheme.StylePrimaryButton(btnUpdateRule);
			UiTheme.StylePrimaryButton(btnAddDomain);
			UiTheme.StyleSecondaryButton(btnUpdateDomain);

			UiTheme.StyleGrid(dgvUsers);
			UiTheme.StyleGrid(dgvMemberRules);
			UiTheme.StyleGrid(dgvDomains);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			RefreshData();
		}

		public void RefreshData()
		{
			LoadLookups();
			LoadUsers();
			LoadMemberRules();
			LoadDomainRules();
		}

		private void LoadLookups()
		{
			DataTable roles = DatabaseFunctions.GetRoles();
			cmbUserRole.DisplayMember = "RoleName";
			cmbUserRole.ValueMember = "RoleId";
			cmbUserRole.DataSource = roles;

			cmbDomainRole.DisplayMember = "RoleName";
			cmbDomainRole.ValueMember = "RoleId";
			cmbDomainRole.DataSource = roles.Copy();

			DataTable rules = DatabaseFunctions.GetMemberRules();
			cmbUserRule.DisplayMember = "RuleName";
			cmbUserRule.ValueMember = "MemberRuleId";
			cmbUserRule.DataSource = rules;

			cmbDomainRule.DisplayMember = "RuleName";
			cmbDomainRule.ValueMember = "MemberRuleId";
			cmbDomainRule.DataSource = rules.Copy();
		}

		private void LoadUsers()
		{
			_isLoading = true;
			try
			{
				dgvUsers.DataSource = DatabaseFunctions.GetAllUsers(txtUserSearch.Text);
				UiTheme.ConfigureColumns(dgvUsers, new[]
				{
					new UiTheme.ColumnSpec("FullName", "Ad Soyad", 140F),
					new UiTheme.ColumnSpec("Email", "E-posta", 170F),
					new UiTheme.ColumnSpec("RoleName", "Rol", 110F),
					new UiTheme.ColumnSpec("RuleName", "Üyelik Kuralı", 115F),
					new UiTheme.ColumnSpec("IsActive", "Aktif", 50F)
				});
			}
			finally
			{
				_isLoading = false;
			}
			PopulateUserForm();
		}

		private void PopulateUserForm()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvUsers);
			if (row == null) return;

			txtUserFullName.Text = Convert.ToString(row["FullName"]);
			txtUserEmail.Text = Convert.ToString(row["Email"]);
			txtUserNo.Text = row["StudentOrStaffNo"] == DBNull.Value ? string.Empty : Convert.ToString(row["StudentOrStaffNo"]);
			txtUserPhone.Text = row["Phone"] == DBNull.Value ? string.Empty : Convert.ToString(row["Phone"]);
			cmbUserRole.SelectedValue = Convert.ToInt32(row["RoleId"]);
			cmbUserRule.SelectedValue = Convert.ToInt32(row["MemberRuleId"]);
			chkUserActive.Checked = Convert.ToBoolean(row["IsActive"]);
			txtTempPassword.Clear();
		}

		private void LoadMemberRules()
		{
			_isLoading = true;
			try
			{
				dgvMemberRules.DataSource = DatabaseFunctions.GetMemberRules();
				UiTheme.ConfigureColumns(dgvMemberRules, new[]
				{
					new UiTheme.ColumnSpec("RuleName", "Kural Adı", 130F),
					new UiTheme.ColumnSpec("MaxBookLoans", "Kitap Limit", 75F),
					new UiTheme.ColumnSpec("BookLoanDays", "Kitap Gün", 70F),
					new UiTheme.ColumnSpec("MaxMultimediaLoans", "MMD Limit", 75F),
					new UiTheme.ColumnSpec("MultimediaLoanDays", "MMD Gün", 70F),
					new UiTheme.ColumnSpec("MaxReserveLoans", "Rezerv Limit", 80F),
					new UiTheme.ColumnSpec("ReserveLoanHours", "Rezerv Saat", 80F),
					new UiTheme.ColumnSpec("MaxRenewalsPerItem", "Uzatma", 65F),
					new UiTheme.ColumnSpec("ProcessingFeeAmount", "İşlem Ücr.", 80F, "N2")
				});
			}
			finally
			{
				_isLoading = false;
			}
			PopulateRuleForm();
		}

		private void PopulateRuleForm()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvMemberRules);
			if (row == null) return;

			lblSelectedRuleName.Text = "Kural Düzenle: " + row["RuleName"];
			nudMaxBooks.Value = Convert.ToDecimal(row["MaxBookLoans"]);
			nudBookDays.Value = Convert.ToDecimal(row["BookLoanDays"]);
			nudBookRenDays.Value = Convert.ToDecimal(row["BookRenewalDays"]);
			nudMaxMulti.Value = Convert.ToDecimal(row["MaxMultimediaLoans"]);
			nudMultiDays.Value = Convert.ToDecimal(row["MultimediaLoanDays"]);
			nudMultiRenDays.Value = Convert.ToDecimal(row["MultimediaRenewalDays"]);
			nudMaxReserves.Value = Convert.ToDecimal(row["MaxReserveLoans"]);
			nudReserveHours.Value = Convert.ToDecimal(row["ReserveLoanHours"]);
			nudReserveRenHours.Value = Convert.ToDecimal(row["ReserveRenewalHours"]);
			nudMaxRenewals.Value = Convert.ToDecimal(row["MaxRenewalsPerItem"]);
			nudRecallDays.Value = Convert.ToDecimal(row["RecallAfterDays"]);
			nudBookLostDays.Value = Convert.ToDecimal(row["BookLostAfterDays"]);
			nudMultiLostDays.Value = Convert.ToDecimal(row["MultimediaLostAfterDays"]);
			txtRuleFee.Text = Convert.ToDecimal(row["ProcessingFeeAmount"]).ToString("0.00", CultureInfo.InvariantCulture);
		}

		private void LoadDomainRules()
		{
			_isLoading = true;
			try
			{
				dgvDomains.DataSource = DatabaseFunctions.GetEmailDomainRules();
				UiTheme.ConfigureColumns(dgvDomains, new[]
				{
					new UiTheme.ColumnSpec("DomainName", "Alan Adı", 180F),
					new UiTheme.ColumnSpec("RoleName", "Varsayılan Rol", 140F),
					new UiTheme.ColumnSpec("RuleName", "Varsayılan Kural", 150F),
					new UiTheme.ColumnSpec("IsSelfRegistrationAllowed", "Bireysel Kayıt", 100F),
					new UiTheme.ColumnSpec("IsActive", "Aktif", 60F)
				});
			}
			finally
			{
				_isLoading = false;
			}
			PopulateDomainForm();
		}

		private void PopulateDomainForm()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvDomains);
			if (row == null) return;

			txtDomainName.Text = Convert.ToString(row["DomainName"]);
			cmbDomainRole.SelectedValue = Convert.ToInt32(row["DefaultRoleId"]);
			cmbDomainRule.SelectedValue = Convert.ToInt32(row["DefaultMemberRuleId"]);
			chkDomainSelfReg.Checked = Convert.ToBoolean(row["IsSelfRegistrationAllowed"]);
			chkDomainActive.Checked = Convert.ToBoolean(row["IsActive"]);
		}

		private void dgvUsers_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateUserForm();
		}

		private void dgvMemberRules_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateRuleForm();
		}

		private void dgvDomains_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateDomainForm();
		}

		private void btnUserSearch_Click(object sender, EventArgs e)
		{
			LoadUsers();
		}

		private void txtUserSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				LoadUsers();
			}
		}

		private void btnCreateUser_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUserFullName.Text))
			{
				MessageBox.Show("Ad soyad zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (!_functions.isValidEmail(txtUserEmail.Text.Trim()))
			{
				MessageBox.Show("Geçerli bir e-posta adresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (!_functions.isValidPassword(txtTempPassword.Text))
			{
				MessageBox.Show("Geçici şifre en az 8 karakter olmalı ve büyük harf, küçük harf, rakam ile özel karakter içermelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!UiTheme.ConfirmAction(
				"Ad Soyad: " + txtUserFullName.Text.Trim() +
				"\nE-posta: " + txtUserEmail.Text.Trim() +
				"\nRol: " + cmbUserRole.Text +
				"\n\nYeni kullanıcı hesabı oluşturulsun mu?",
				"Kullanıcı Oluşturma Onayı"))
				return;

			try
			{
				DatabaseFunctions.CreateUserByAdmin(
					txtUserFullName.Text, txtUserEmail.Text, txtTempPassword.Text,
					txtUserNo.Text, txtUserPhone.Text,
					Convert.ToInt32(cmbUserRole.SelectedValue),
					Convert.ToInt32(cmbUserRule.SelectedValue),
					chkMustChangePass.Checked);

				txtTempPassword.Clear();
				LoadUsers();
				MessageBox.Show("Yeni kullanıcı hesabı oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdateUser_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvUsers);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz kullanıcıyı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!_functions.isValidEmail(txtUserEmail.Text.Trim()))
			{
				MessageBox.Show("Geçerli bir e-posta adresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string statusText = chkUserActive.Checked ? "Aktif" : "Pasif";
			if (!UiTheme.ConfirmAction(
				"E-posta: " + txtUserEmail.Text.Trim() +
				"\nRol: " + cmbUserRole.Text +
				"\nDurum: " + statusText +
				"\n\nKullanıcı bilgilerini güncellemek istediğinize emin misiniz?",
				"Kullanıcı Güncelleme Onayı"))
				return;

			try
			{
				DatabaseFunctions.UpdateUserByAdmin(
					Convert.ToInt32(row["UserId"]),
					txtUserFullName.Text, txtUserEmail.Text, txtUserNo.Text, txtUserPhone.Text,
					Convert.ToInt32(cmbUserRole.SelectedValue),
					Convert.ToInt32(cmbUserRule.SelectedValue),
					chkUserActive.Checked);

				LoadUsers();
				MessageBox.Show("Kullanıcı bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnResetUserPass_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvUsers);
			if (row == null)
			{
				MessageBox.Show("Lütfen şifresini sıfırlamak istediğiniz kullanıcıyı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (!_functions.isValidPassword(txtTempPassword.Text))
			{
				MessageBox.Show("Yeni geçici şifre en az 8 karakter olmalı ve büyük harf, küçük harf, rakam ile özel karakter içermelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string userEmail = Convert.ToString(row["Email"]);
			if (!UiTheme.ConfirmDanger(
				userEmail + " kullanıcısının şifresi sıfırlanacak.\n\nDevam etmek istediğinize emin misiniz?",
				"Kullanıcı Şifre Sıfırlama"))
				return;

			try
			{
				DatabaseFunctions.AdminResetUserPassword(Convert.ToInt32(row["UserId"]), txtTempPassword.Text, chkMustChangePass.Checked);
				txtTempPassword.Clear();
				LoadUsers();
				MessageBox.Show("Kullanıcı şifresi sıfırlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdateRule_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvMemberRules);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz üyelik kuralını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			decimal fee;
			if (!decimal.TryParse(txtRuleFee.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out fee) || fee < 0)
			{
				MessageBox.Show("İşlem ücreti 0 veya pozitif bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string ruleName = Convert.ToString(row["RuleName"]);
			if (!UiTheme.ConfirmAction(
				"\"" + ruleName + "\" üyelik kuralı güncellenecek ve yeni sınırlar bu kuraldaki üyelere uygulanacaktır.\n\nDevam etmek istiyor musunuz?",
				"Üyelik Kuralı Güncelleme"))
				return;

			try
			{
				DatabaseFunctions.UpdateMemberRule(
					Convert.ToInt32(row["MemberRuleId"]),
					(int)nudMaxBooks.Value, (int)nudBookDays.Value, (int)nudBookRenDays.Value,
					(int)nudMaxMulti.Value, (int)nudMultiDays.Value, (int)nudMultiRenDays.Value,
					(int)nudMaxReserves.Value, (int)nudReserveHours.Value, (int)nudReserveRenHours.Value,
					(int)nudMaxRenewals.Value, (int)nudRecallDays.Value, fee,
					(int)nudBookLostDays.Value, (int)nudMultiLostDays.Value);

				LoadMemberRules();
				MessageBox.Show("Üyelik kuralı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnAddDomain_Click(object sender, EventArgs e)
		{
			try
			{
				DatabaseFunctions.CreateEmailDomainRule(
					txtDomainName.Text,
					Convert.ToInt32(cmbDomainRole.SelectedValue),
					Convert.ToInt32(cmbDomainRule.SelectedValue),
					chkDomainSelfReg.Checked,
					chkDomainActive.Checked);

				LoadDomainRules();
				MessageBox.Show("Yeni e-posta alan adı kuralı eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdateDomain_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvDomains);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz alan adı kuralını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string domainName = Convert.ToString(row["DomainName"]);
			if (!UiTheme.ConfirmAction(
				"\"" + domainName + "\" alan adı kuralı güncellensin mi?",
				"Alan Adı Kuralı Güncelleme"))
				return;

			try
			{
				DatabaseFunctions.UpdateEmailDomainRule(
					Convert.ToInt32(row["DomainRuleId"]),
					Convert.ToInt32(cmbDomainRole.SelectedValue),
					Convert.ToInt32(cmbDomainRule.SelectedValue),
					chkDomainSelfReg.Checked,
					chkDomainActive.Checked);

				LoadDomainRules();
				MessageBox.Show("Alan adı kuralı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
