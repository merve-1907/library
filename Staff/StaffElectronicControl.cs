using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffElectronicControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
		private bool _isLoading;

		public StaffElectronicControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			UiTheme.StyleCard(pnlSearch);
			UiTheme.StyleCard(pnlForm);

			lblFormTitle.Font = UiTheme.SectionFont;
			lblFormTitle.ForeColor = UiTheme.InkDark;

			Label[] muted =
			{
				lblTitle, lblAuthor, lblPublisher, lblYear, lblIssn, lblSubType,
				lblCategory, lblAccessUrl, lblStartDate, lblEndDate, lblDescription
			};
			foreach (Label lbl in muted)
				lbl.ForeColor = UiTheme.InkMuted;

			TextBox[] inputs = { txtSearch, txtTitle, txtAuthor, txtPublisher, txtYear, txtIssn, txtAccessUrl, txtDescription };
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			UiTheme.StyleComboBox(cmbCategory);
			UiTheme.StyleComboBox(cmbSubType);
			UiTheme.StyleSecondaryButton(btnSearch);
			UiTheme.StylePrimaryButton(btnAdd);
			UiTheme.StyleSecondaryButton(btnUpdate);
			UiTheme.StyleDangerButton(btnDelete);
			UiTheme.StyleGrid(dgvElectronic);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;
			cmbSubType.Items.Clear();
			cmbSubType.Items.AddRange(new object[] { "E-Kitap", "E-Dergi", "Veritabani", "Sureli Yayin" });
			cmbSubType.SelectedIndex = 0;
			RefreshData();
		}

		public void RefreshData()
		{
			object prevCat = cmbCategory.SelectedValue;
			DataTable categories = DatabaseFunctions.GetCategories();
			cmbCategory.DisplayMember = "CategoryName";
			cmbCategory.ValueMember = "CategoryId";
			cmbCategory.DataSource = categories;
			if (prevCat != null && prevCat != DBNull.Value)
				cmbCategory.SelectedValue = prevCat;

			LoadElectronicResources();
		}

		private void LoadElectronicResources()
		{
			_isLoading = true;
			try
			{
				dgvElectronic.DataSource = DatabaseFunctions.GetElectronicResources(txtSearch.Text);
				UiTheme.ConfigureColumns(dgvElectronic, new[]
				{
					new UiTheme.ColumnSpec("Title", "E-Kaynak Adı", 185F),
					new UiTheme.ColumnSpec("SubType", "Alt Tür", 90F),
					new UiTheme.ColumnSpec("CategoryName", "Kategori", 110F),
					new UiTheme.ColumnSpec("LicenseEndDate", "Lisans Bitiş", 90F, "dd.MM.yyyy"),
					new UiTheme.ColumnSpec("IsActive", "Aktif", 50F)
				});
			}
			finally
			{
				_isLoading = false;
			}

			PopulateForm();
		}

		private void PopulateForm()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvElectronic);
			if (row == null)
			{
				txtTitle.Clear();
				txtAuthor.Clear();
				txtPublisher.Clear();
				txtYear.Clear();
				txtIssn.Clear();
				txtAccessUrl.Clear();
				txtDescription.Clear();
				dtpStart.Value = DateTime.Today;
				dtpEnd.Value = DateTime.Today.AddYears(1);
				chkIsActive.Checked = true;
				return;
			}

			txtTitle.Text = Convert.ToString(row["Title"]);
			txtAuthor.Text = row["Author"] == DBNull.Value ? string.Empty : Convert.ToString(row["Author"]);
			txtPublisher.Text = row["Publisher"] == DBNull.Value ? string.Empty : Convert.ToString(row["Publisher"]);
			txtYear.Text = row["PublicationYear"] == DBNull.Value ? string.Empty : Convert.ToString(row["PublicationYear"]);
			txtIssn.Text = row["ISBN_ISSN"] == DBNull.Value ? string.Empty : Convert.ToString(row["ISBN_ISSN"]);
			cmbCategory.SelectedValue = Convert.ToInt32(row["CategoryId"]);
			cmbSubType.SelectedItem = Convert.ToString(row["SubType"]);
			txtAccessUrl.Text = Convert.ToString(row["AccessUrl"]);
			dtpStart.Value = Convert.ToDateTime(row["LicenseStartDate"]);
			dtpEnd.Value = Convert.ToDateTime(row["LicenseEndDate"]);
			chkIsActive.Checked = Convert.ToBoolean(row["IsActive"]);
			txtDescription.Text = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]);
		}

		private bool TryParseYear(out int? year)
		{
			year = null;
			if (string.IsNullOrWhiteSpace(txtYear.Text))
				return true;

			int parsed;
			if (!int.TryParse(txtYear.Text.Trim(), out parsed) || parsed < 1000 || parsed > 2100)
			{
				MessageBox.Show("Yayın yılı 1000 ile 2100 arasında olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}
			year = parsed;
			return true;
		}

		private void dgvElectronic_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateForm();
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			LoadElectronicResources();
		}

		private void txtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				LoadElectronicResources();
			}
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			int? year;
			if (!TryParseYear(out year) || cmbCategory.SelectedValue == null) return;

			string subType = cmbSubType.SelectedItem != null ? cmbSubType.SelectedItem.ToString() : "E-Kitap";
			try
			{
				DatabaseFunctions.CreateElectronicResource(
					txtTitle.Text, txtAuthor.Text, txtPublisher.Text, year, txtIssn.Text,
					Convert.ToInt32(cmbCategory.SelectedValue), txtDescription.Text,
					subType, txtAccessUrl.Text, dtpStart.Value, dtpEnd.Value, chkIsActive.Checked, _currentUser.UserId);
				LoadElectronicResources();
				MessageBox.Show("Yeni elektronik kaynak eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvElectronic);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz elektronik kaynağı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int? year;
			if (!TryParseYear(out year) || cmbCategory.SelectedValue == null) return;

			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmAction("\"" + title + "\" elektronik kaynağını güncellemek istediğinize emin misiniz?", "E-Kaynak Güncelleme Onayı"))
				return;

			string subType = cmbSubType.SelectedItem != null ? cmbSubType.SelectedItem.ToString() : "E-Kitap";
			try
			{
				DatabaseFunctions.UpdateElectronicResource(
					Convert.ToInt32(row["ResourceId"]), txtTitle.Text, txtAuthor.Text, txtPublisher.Text, year, txtIssn.Text,
					Convert.ToInt32(cmbCategory.SelectedValue), txtDescription.Text,
					subType, txtAccessUrl.Text, dtpStart.Value, dtpEnd.Value, chkIsActive.Checked);
				LoadElectronicResources();
				MessageBox.Show("Elektronik kaynak güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvElectronic);
			if (row == null)
			{
				MessageBox.Show("Lütfen silmek istediğiniz elektronik kaynağı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger("\"" + title + "\" elektronik kaynağını silmek istediğinize emin misiniz?", "E-Kaynak Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeleteElectronicResource(Convert.ToInt32(row["ResourceId"]));
				LoadElectronicResources();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
