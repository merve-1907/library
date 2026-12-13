using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffDeskControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
		private DataTable _activeLoansTable;
		private bool _isLoadingLookups;

		public StaffDeskControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			UiTheme.StyleCard(pnlIssueLoan);
			UiTheme.StyleCard(pnlLoanFilter);
			UiTheme.StyleCard(pnlReturnLoan);

			lblIssueTitle.Font = UiTheme.SectionFont;
			lblIssueTitle.ForeColor = UiTheme.InkDark;
			lblBarcode.ForeColor = UiTheme.InkMuted;
			lblCopyPicker.ForeColor = UiTheme.InkMuted;
			lblMember.ForeColor = UiTheme.InkMuted;
			lblLoanFilter.ForeColor = UiTheme.InkMuted;
			lblDamageNote.ForeColor = UiTheme.InkMuted;

			UiTheme.StyleTextBox(txtBarcode);
			UiTheme.StyleTextBox(txtMemberSearch);
			UiTheme.StyleTextBox(txtLoanFilter);
			UiTheme.StyleTextBox(txtDamageNote);
			UiTheme.StyleComboBox(cmbAvailableCopies);
			UiTheme.StyleComboBox(cmbMembers);

			UiTheme.StylePrimaryButton(btnIssueLoan);
			UiTheme.StylePrimaryButton(btnReturnLoan);
			UiTheme.StyleSecondaryButton(btnFindMember);
			UiTheme.StyleSecondaryButton(btnRecallLoan);

			UiTheme.StyleGrid(dgvActiveLoans);
			dgvActiveLoans.CellFormatting += dgvActiveLoans_CellFormatting;
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;
			RefreshData();
		}

		public void RefreshData()
		{
			LoadAvailableCopies();
			LoadMembers();
			LoadActiveLoans();
		}

		private void LoadAvailableCopies()
		{
			_isLoadingLookups = true;
			try
			{
				DataTable copies = DatabaseFunctions.GetLoanableCopies(string.Empty);
				copies.Columns.Add("DisplayLabel", typeof(string));
				foreach (DataRow row in copies.Rows)
				{
					row["DisplayLabel"] = string.Format("{0} | {1} [{2}]",
						row["Barcode"], row["Title"], row["Status"]);
				}

				DataRow emptyRow = copies.NewRow();
				emptyRow["Barcode"] = string.Empty;
				emptyRow["DisplayLabel"] = "-- Kopya seçiniz --";
				copies.Rows.InsertAt(emptyRow, 0);

				cmbAvailableCopies.DisplayMember = "DisplayLabel";
				cmbAvailableCopies.ValueMember = "Barcode";
				cmbAvailableCopies.DataSource = copies;
			}
			finally
			{
				_isLoadingLookups = false;
			}
		}

		private void LoadMembers()
		{
			DataTable members = DatabaseFunctions.GetMembersLookup(txtMemberSearch.Text);
			members.Columns.Add("DisplayLabel", typeof(string));
			foreach (DataRow row in members.Rows)
			{
				row["DisplayLabel"] = string.Format("{0} ({1}) - {2}",
					row["FullName"], row["Email"], row["RoleName"]);
			}

			cmbMembers.DisplayMember = "DisplayLabel";
			cmbMembers.ValueMember = "UserId";
			cmbMembers.DataSource = members;
		}

		private void LoadActiveLoans()
		{
			_activeLoansTable = DatabaseFunctions.GetAllActiveLoans();
			ApplyLoanFilter();
		}

		private void ApplyLoanFilter()
		{
			if (_activeLoansTable == null) return;

			DataView view = _activeLoansTable.DefaultView;
			string keyword = (txtLoanFilter.Text ?? string.Empty).Trim().Replace("'", "''");
			string filter = string.Empty;

			if (!string.IsNullOrEmpty(keyword))
			{
				filter = string.Format(
					"(Title LIKE '%{0}%' OR Barcode LIKE '%{0}%' OR FullName LIKE '%{0}%' OR Email LIKE '%{0}%')",
					keyword);
			}

			if (chkOverdueOnly.Checked)
			{
				string overdueClause = "OverdueDays > 0";
				filter = string.IsNullOrEmpty(filter) ? overdueClause : filter + " AND " + overdueClause;
			}

			view.RowFilter = filter;
			dgvActiveLoans.DataSource = view;

			UiTheme.ConfigureColumns(dgvActiveLoans, new[]
			{
				new UiTheme.ColumnSpec("Barcode", "Barkod", 85F),
				new UiTheme.ColumnSpec("Title", "Kaynak Adı", 200F),
				new UiTheme.ColumnSpec("FullName", "Okuyucu", 130F),
				new UiTheme.ColumnSpec("Email", "E-posta", 150F),
				new UiTheme.ColumnSpec("MaterialKind", "Materyal", 85F),
				new UiTheme.ColumnSpec("LoanDate", "Ödünç", 110F, "dd.MM.yyyy HH:mm"),
				new UiTheme.ColumnSpec("DueDate", "Son Teslim", 110F, "dd.MM.yyyy HH:mm"),
				new UiTheme.ColumnSpec("OverdueDays", "Gecikme", 65F),
				new UiTheme.ColumnSpec("CalculatedLateFine", "Ceza (TL)", 80F, "N2"),
				new UiTheme.ColumnSpec("IsRecalled", "Geri Çağrıldı", 80F)
			});
		}

		private void dgvActiveLoans_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
			if (dgvActiveLoans.Columns[e.ColumnIndex].Name == "OverdueDays" && e.Value != null)
			{
				int days = Convert.ToInt32(e.Value);
				if (days > 0)
					e.CellStyle.ForeColor = UiTheme.MahoganyRed;
			}
		}

		private void cmbAvailableCopies_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (_isLoadingLookups) return;
			string barcode = Convert.ToString(cmbAvailableCopies.SelectedValue);
			if (!string.IsNullOrEmpty(barcode))
				txtBarcode.Text = barcode;
		}

		private void btnFindMember_Click(object sender, EventArgs e)
		{
			try
			{
				LoadMembers();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtMemberSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				btnFindMember_Click(sender, e);
			}
		}

		private void btnIssueLoan_Click(object sender, EventArgs e)
		{
			string barcode = txtBarcode.Text.Trim();
			if (string.IsNullOrEmpty(barcode))
			{
				MessageBox.Show("Lütfen materyal barkodunu giriniz veya seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (cmbMembers.SelectedValue == null || cmbMembers.SelectedValue == DBNull.Value)
			{
				MessageBox.Show("Lütfen ödünç verilecek üyeyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int memberId = Convert.ToInt32(cmbMembers.SelectedValue);
			string memberText = cmbMembers.Text;
			if (!UiTheme.ConfirmAction(
				"Barkod: " + barcode + "\nÜye: " + memberText + "\n\nBu kopyayı ödünç vermek istediğinize emin misiniz?",
				"Ödünç Verme Onayı"))
				return;

			try
			{
				DatabaseFunctions.CreateLoan(barcode, memberId, _currentUser.UserId);
				txtBarcode.Clear();
				RefreshData();
				MessageBox.Show("Ödünç verme işlemi tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Ödünç Verme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void LoanFilter_Changed(object sender, EventArgs e)
		{
			ApplyLoanFilter();
		}

		private void chkReturnDamaged_CheckedChanged(object sender, EventArgs e)
		{
			txtDamageNote.Enabled = chkReturnDamaged.Checked;
			if (!chkReturnDamaged.Checked)
				txtDamageNote.Clear();
		}

		private void btnReturnLoan_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvActiveLoans);
			if (row == null)
			{
				MessageBox.Show("Lütfen iade alınacak ödünç kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int loanId = Convert.ToInt32(row["LoanId"]);
			bool damaged = chkReturnDamaged.Checked;
			string note = damaged && !string.IsNullOrWhiteSpace(txtDamageNote.Text) ? txtDamageNote.Text.Trim() : null;
			string title = Convert.ToString(row["Title"]);
			string barcode = Convert.ToString(row["Barcode"]);
			string reader = Convert.ToString(row["FullName"]);
			string prompt = "\"" + title + "\" (Barkod: " + barcode + ", Okuyucu: " + reader + ") kaydı için iade alınacak.";
			bool confirmed = damaged
				? UiTheme.ConfirmDanger(prompt + "\n\nDİKKAT: Hasarlı iade olarak işaretlenecektir. Devam etmek istiyor musunuz?", "Hasarlı İade Onayı")
				: UiTheme.ConfirmAction(prompt + "\n\nİade işlemini onaylıyor musunuz?", "İade Onayı");
			if (!confirmed)
				return;

			try
			{
				DatabaseFunctions.ReturnLoan(loanId, _currentUser.UserId, damaged, note);
				chkReturnDamaged.Checked = false;
				txtDamageNote.Clear();
				RefreshData();
				MessageBox.Show("İade işlemi tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "İade Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnRecallLoan_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvActiveLoans);
			if (row == null)
			{
				MessageBox.Show("Lütfen geri çağrılacak ödünç kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int loanId = Convert.ToInt32(row["LoanId"]);
			string title = Convert.ToString(row["Title"]);
			string barcode = Convert.ToString(row["Barcode"]);
			string reader = Convert.ToString(row["FullName"]);
			if (!UiTheme.ConfirmDanger(
				"\"" + title + "\" (Barkod: " + barcode + ", Okuyucu: " + reader + ") ödünç kaydı geri çağrılacak ve bildirim kuyruğuna e-posta eklenecektir.\n\nDevam etmek istediğinize emin misiniz?",
				"Geri Çağırma Onayı"))
				return;

			try
			{
				DatabaseFunctions.RecallLoan(loanId);
				LoadActiveLoans();
				MessageBox.Show("Geri çağırma işaretlendi ve MailQueue tablosuna bildirim eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
