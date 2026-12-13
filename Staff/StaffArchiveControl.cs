using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffArchiveControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
		private bool _isLoading;

		public StaffArchiveControl()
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
				lblTitle, lblArchiveCode, lblAuthor, lblPublisher, lblYear, lblCategory,
				lblCollection, lblDocDate, lblAccess, lblLocation, lblDigitalPath, lblDescription
			};
			foreach (Label lbl in muted)
				lbl.ForeColor = UiTheme.InkMuted;

			TextBox[] inputs =
			{
				txtSearch, txtTitle, txtArchiveCode, txtAuthor, txtPublisher, txtYear,
				txtCollection, txtDocDate, txtLocation, txtDigitalPath, txtDescription
			};
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			UiTheme.StyleComboBox(cmbCategory);
			UiTheme.StyleComboBox(cmbAccess);
			UiTheme.StyleSecondaryButton(btnSearch);
			UiTheme.StylePrimaryButton(btnAdd);
			UiTheme.StyleSecondaryButton(btnUpdate);
			UiTheme.StyleDangerButton(btnDelete);
			UiTheme.StyleGrid(dgvArchive);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;
			cmbAccess.Items.Clear();
			cmbAccess.Items.AddRange(new object[] { "Kutuphane Ici", "Izinle", "Dijital Erisim" });
			cmbAccess.SelectedIndex = 0;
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

			LoadArchiveItems();
		}

		private void LoadArchiveItems()
		{
			_isLoading = true;
			try
			{
				dgvArchive.DataSource = DatabaseFunctions.GetArchiveItems(txtSearch.Text);
				UiTheme.ConfigureColumns(dgvArchive, new[]
				{
					new UiTheme.ColumnSpec("ArchiveCode", "Arşiv Kodu", 95F),
					new UiTheme.ColumnSpec("Title", "Belge Adı", 180F),
					new UiTheme.ColumnSpec("CollectionName", "Koleksiyon", 130F),
					new UiTheme.ColumnSpec("DocumentDateStr", "Tarih", 65F),
					new UiTheme.ColumnSpec("AccessCondition", "Erişim", 95F)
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
			DataRowView row = UiTheme.GetSelectedRow(dgvArchive);
			if (row == null)
			{
				txtTitle.Clear();
				txtArchiveCode.Clear();
				txtAuthor.Clear();
				txtPublisher.Clear();
				txtYear.Clear();
				txtCollection.Clear();
				txtDocDate.Clear();
				txtLocation.Clear();
				txtDigitalPath.Clear();
				txtDescription.Clear();
				return;
			}

			txtTitle.Text = Convert.ToString(row["Title"]);
			txtArchiveCode.Text = Convert.ToString(row["ArchiveCode"]);
			txtAuthor.Text = row["Author"] == DBNull.Value ? string.Empty : Convert.ToString(row["Author"]);
			txtPublisher.Text = row["Publisher"] == DBNull.Value ? string.Empty : Convert.ToString(row["Publisher"]);
			txtYear.Text = row["PublicationYear"] == DBNull.Value ? string.Empty : Convert.ToString(row["PublicationYear"]);
			cmbCategory.SelectedValue = Convert.ToInt32(row["CategoryId"]);
			txtCollection.Text = Convert.ToString(row["CollectionName"]);
			txtDocDate.Text = row["DocumentDateStr"] == DBNull.Value ? string.Empty : Convert.ToString(row["DocumentDateStr"]);
			cmbAccess.SelectedItem = Convert.ToString(row["AccessCondition"]);
			txtLocation.Text = row["PhysicalLocation"] == DBNull.Value ? string.Empty : Convert.ToString(row["PhysicalLocation"]);
			txtDigitalPath.Text = row["DigitalFilePath"] == DBNull.Value ? string.Empty : Convert.ToString(row["DigitalFilePath"]);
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

		private void dgvArchive_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateForm();
		}

		private void btnSearch_Click(object sender, EventArgs e)
		{
			LoadArchiveItems();
		}

		private void txtSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				LoadArchiveItems();
			}
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			int? year;
			if (!TryParseYear(out year) || cmbCategory.SelectedValue == null) return;

			string access = cmbAccess.SelectedItem != null ? cmbAccess.SelectedItem.ToString() : "Kutuphane Ici";
			try
			{
				DatabaseFunctions.CreateArchiveItem(
					txtTitle.Text, txtAuthor.Text, txtPublisher.Text, year,
					Convert.ToInt32(cmbCategory.SelectedValue), txtDescription.Text,
					txtArchiveCode.Text, txtCollection.Text, txtDocDate.Text,
					txtLocation.Text, txtDigitalPath.Text, access, _currentUser.UserId);
				LoadArchiveItems();
				MessageBox.Show("Yeni arşiv kaydı eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvArchive);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz arşiv kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int? year;
			if (!TryParseYear(out year) || cmbCategory.SelectedValue == null) return;

			string label = Convert.ToString(row["ArchiveCode"]) + " - " + Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmAction("\"" + label + "\" arşiv kaydını güncellemek istediğinize emin misiniz?", "Arşiv Güncelleme Onayı"))
				return;

			string access = cmbAccess.SelectedItem != null ? cmbAccess.SelectedItem.ToString() : "Kutuphane Ici";
			try
			{
				DatabaseFunctions.UpdateArchiveItem(
					Convert.ToInt32(row["ResourceId"]), txtTitle.Text, txtAuthor.Text, txtPublisher.Text, year,
					Convert.ToInt32(cmbCategory.SelectedValue), txtDescription.Text,
					txtArchiveCode.Text, txtCollection.Text, txtDocDate.Text,
					txtLocation.Text, txtDigitalPath.Text, access);
				LoadArchiveItems();
				MessageBox.Show("Arşiv kaydı güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvArchive);
			if (row == null)
			{
				MessageBox.Show("Lütfen silmek istediğiniz arşiv kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string label = Convert.ToString(row["ArchiveCode"]) + " - " + Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger("\"" + label + "\" arşiv kaydını silmek istediğinize emin misiniz?", "Arşiv Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeleteArchiveItem(Convert.ToInt32(row["ResourceId"]));
				LoadArchiveItems();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
