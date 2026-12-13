using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffCatalogControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
		private bool _isLoading;

		public StaffCatalogControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			Panel[] cards = { pnlResourceSearch, pnlResourceForm, pnlCopiesHeader, pnlCopyForm };
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			Label[] sectionLabels = { lblResFormTitle, lblCopiesHeader, lblCopyFormTitle };
			foreach (Label lbl in sectionLabels)
			{
				lbl.Font = UiTheme.SectionFont;
				lbl.ForeColor = UiTheme.InkDark;
			}

			Label[] muted =
			{
				lblResTitle, lblResAuthor, lblResPublisher, lblResYear, lblResIsbn,
				lblResCategory, lblResPrice, lblResDesc, lblCopyBarcode, lblCopyShelf,
				lblCopyKind, lblCopyStatus
			};
			foreach (Label lbl in muted)
				lbl.ForeColor = UiTheme.InkMuted;

			TextBox[] inputs =
			{
				txtResSearch, txtNewCategory, txtResTitle, txtResAuthor, txtResPublisher,
				txtResYear, txtResIsbn, txtResPrice, txtResDesc, txtCopyBarcode, txtCopyShelf
			};
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			UiTheme.StyleComboBox(cmbResCategory);
			UiTheme.StyleComboBox(cmbCopyKind);
			UiTheme.StyleComboBox(cmbCopyStatus);

			UiTheme.StyleSecondaryButton(btnResSearch);
			UiTheme.StyleSecondaryButton(btnAddCategory);
			UiTheme.StylePrimaryButton(btnAddResource);
			UiTheme.StyleSecondaryButton(btnUpdateResource);
			UiTheme.StyleDangerButton(btnDeleteResource);
			UiTheme.StylePrimaryButton(btnAddCopy);
			UiTheme.StyleSecondaryButton(btnUpdateCopy);
			UiTheme.StyleDangerButton(btnDeleteCopy);

			UiTheme.StyleGrid(dgvResources);
			UiTheme.StyleGrid(dgvCopies);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;

			cmbCopyKind.Items.Clear();
			cmbCopyKind.Items.AddRange(new object[]
			{
				"Kitap", "Multimedya", "RezervMateryal", "Referans", "CiltliDergi", "DevletDokumani"
			});
			cmbCopyKind.SelectedIndex = 0;

			cmbCopyStatus.Items.Clear();
			cmbCopyStatus.Items.AddRange(new object[]
			{
				"Rafta", "Oduncte", "Rezerve", "Hasarli", "Onarimda", "Kayip"
			});
			cmbCopyStatus.SelectedIndex = 0;

			RefreshData();
		}

		public void RefreshData()
		{
			LoadCategories();
			LoadResources();
		}

		private void LoadCategories()
		{
			object prevCat = cmbResCategory.SelectedValue;
			DataTable categories = DatabaseFunctions.GetCategories();
			cmbResCategory.DisplayMember = "CategoryName";
			cmbResCategory.ValueMember = "CategoryId";
			cmbResCategory.DataSource = categories;
			if (prevCat != null && prevCat != DBNull.Value)
				cmbResCategory.SelectedValue = prevCat;
		}

		private void LoadResources()
		{
			_isLoading = true;
			try
			{
				dgvResources.DataSource = DatabaseFunctions.GetPhysicalResources(txtResSearch.Text);
				UiTheme.ConfigureColumns(dgvResources, new[]
				{
					new UiTheme.ColumnSpec("Title", "Başlık", 190F),
					new UiTheme.ColumnSpec("Author", "Yazar", 120F),
					new UiTheme.ColumnSpec("CategoryName", "Kategori", 110F),
					new UiTheme.ColumnSpec("PublicationYear", "Yıl", 50F),
					new UiTheme.ColumnSpec("CopyCount", "Kopya", 50F)
				});
			}
			finally
			{
				_isLoading = false;
			}

			PopulateResourceForm();
			LoadCopiesForSelectedResource();
		}

		private void PopulateResourceForm()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvResources);
			if (row == null)
			{
				txtResTitle.Clear();
				txtResAuthor.Clear();
				txtResPublisher.Clear();
				txtResYear.Clear();
				txtResIsbn.Clear();
				txtResPrice.Text = "0";
				txtResDesc.Clear();
				return;
			}

			txtResTitle.Text = Convert.ToString(row["Title"]);
			txtResAuthor.Text = row["Author"] == DBNull.Value ? string.Empty : Convert.ToString(row["Author"]);
			txtResPublisher.Text = row["Publisher"] == DBNull.Value ? string.Empty : Convert.ToString(row["Publisher"]);
			txtResYear.Text = row["PublicationYear"] == DBNull.Value ? string.Empty : Convert.ToString(row["PublicationYear"]);
			txtResIsbn.Text = row["ISBN_ISSN"] == DBNull.Value ? string.Empty : Convert.ToString(row["ISBN_ISSN"]);
			cmbResCategory.SelectedValue = Convert.ToInt32(row["CategoryId"]);
			txtResPrice.Text = Convert.ToDecimal(row["EstimatedPrice"]).ToString("0.00", CultureInfo.InvariantCulture);
			txtResDesc.Text = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]);
		}

		private void LoadCopiesForSelectedResource()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvResources);
			if (row == null)
			{
				lblCopiesHeader.Text = "Seçili Kaynağın Kopyaları";
				dgvCopies.DataSource = null;
				return;
			}

			int resourceId = Convert.ToInt32(row["ResourceId"]);
			lblCopiesHeader.Text = "Kopyalar: " + Convert.ToString(row["Title"]);

			_isLoading = true;
			try
			{
				dgvCopies.DataSource = DatabaseFunctions.GetCopiesByResource(resourceId);
				UiTheme.ConfigureColumns(dgvCopies, new[]
				{
					new UiTheme.ColumnSpec("Barcode", "Barkod", 90F),
					new UiTheme.ColumnSpec("ShelfCode", "Raf", 75F),
					new UiTheme.ColumnSpec("MaterialKind", "Materyal", 95F),
					new UiTheme.ColumnSpec("IsLoanable", "Ödünç?", 55F),
					new UiTheme.ColumnSpec("Status", "Durum", 75F)
				});
			}
			finally
			{
				_isLoading = false;
			}

			PopulateCopyForm();
		}

		private void PopulateCopyForm()
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvCopies);
			if (row == null)
			{
				txtCopyBarcode.Clear();
				txtCopyShelf.Clear();
				chkCopyLoanable.Checked = true;
				return;
			}

			txtCopyBarcode.Text = Convert.ToString(row["Barcode"]);
			txtCopyShelf.Text = Convert.ToString(row["ShelfCode"]);
			cmbCopyKind.SelectedItem = Convert.ToString(row["MaterialKind"]);
			cmbCopyStatus.SelectedItem = Convert.ToString(row["Status"]);
			chkCopyLoanable.Checked = Convert.ToBoolean(row["IsLoanable"]);
		}

		private bool TryParseResourceNumbers(out int? year, out decimal price)
		{
			year = null;
			if (!string.IsNullOrWhiteSpace(txtResYear.Text))
			{
				int parsedYear;
				if (!int.TryParse(txtResYear.Text.Trim(), out parsedYear) || parsedYear < 1000 || parsedYear > 2100)
				{
					MessageBox.Show("Yayın yılı 1000 ile 2100 arasında geçerli bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					price = 0;
					return false;
				}
				year = parsedYear;
			}

			if (!decimal.TryParse(txtResPrice.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price < 0)
			{
				MessageBox.Show("Tahmini fiyat 0 veya pozitif bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}
			return true;
		}

		private void dgvResources_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateResourceForm();
			LoadCopiesForSelectedResource();
		}

		private void dgvCopies_SelectionChanged(object sender, EventArgs e)
		{
			if (_isLoading) return;
			PopulateCopyForm();
		}

		private void btnResSearch_Click(object sender, EventArgs e)
		{
			try
			{
				LoadResources();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void txtResSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				btnResSearch_Click(sender, e);
			}
		}

		private void btnAddCategory_Click(object sender, EventArgs e)
		{
			try
			{
				DatabaseFunctions.CreateCategory(txtNewCategory.Text, null);
				txtNewCategory.Clear();
				LoadCategories();
				MessageBox.Show("Kategori eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnAddResource_Click(object sender, EventArgs e)
		{
			int? year;
			decimal price;
			if (!TryParseResourceNumbers(out year, out price)) return;
			if (cmbResCategory.SelectedValue == null) return;

			try
			{
				DatabaseFunctions.CreatePhysicalResource(
					txtResTitle.Text, txtResAuthor.Text, txtResPublisher.Text, year,
					txtResIsbn.Text, Convert.ToInt32(cmbResCategory.SelectedValue),
					price, txtResDesc.Text, _currentUser.UserId);
				LoadResources();
				MessageBox.Show("Yeni fiziksel kaynak eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdateResource_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvResources);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz kaynağı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int? year;
			decimal price;
			if (!TryParseResourceNumbers(out year, out price)) return;
			if (cmbResCategory.SelectedValue == null) return;

			string currentTitle = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmAction("\"" + currentTitle + "\" kaynak bilgilerini güncellemek istediğinize emin misiniz?", "Kaynak Güncelleme Onayı"))
				return;

			try
			{
				DatabaseFunctions.UpdatePhysicalResource(
					Convert.ToInt32(row["ResourceId"]), txtResTitle.Text, txtResAuthor.Text,
					txtResPublisher.Text, year, txtResIsbn.Text,
					Convert.ToInt32(cmbResCategory.SelectedValue), price, txtResDesc.Text);
				LoadResources();
				MessageBox.Show("Kaynak bilgileri güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnDeleteResource_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvResources);
			if (row == null)
			{
				MessageBox.Show("Lütfen silmek istediğiniz kaynağı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger("\"" + title + "\" kaynağını silmek istediğinize emin misiniz?", "Kaynak Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeleteResource(Convert.ToInt32(row["ResourceId"]));
				LoadResources();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnAddCopy_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvResources);
			if (row == null)
			{
				MessageBox.Show("Önce sol taraftan bir kaynak seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int resourceId = Convert.ToInt32(row["ResourceId"]);
			string kind = cmbCopyKind.SelectedItem != null ? cmbCopyKind.SelectedItem.ToString() : "Kitap";

			try
			{
				DatabaseFunctions.CreatePhysicalCopy(resourceId, txtCopyBarcode.Text, txtCopyShelf.Text, kind, chkCopyLoanable.Checked);
				LoadResources();
				MessageBox.Show("Yeni kopya eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdateCopy_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvCopies);
			if (row == null)
			{
				MessageBox.Show("Lütfen güncellemek istediğiniz kopyayı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int copyId = Convert.ToInt32(row["CopyId"]);
			string barcode = Convert.ToString(row["Barcode"]);
			string kind = cmbCopyKind.SelectedItem != null ? cmbCopyKind.SelectedItem.ToString() : "Kitap";
			string status = cmbCopyStatus.SelectedItem != null ? cmbCopyStatus.SelectedItem.ToString() : "Rafta";

			if (!UiTheme.ConfirmAction("Barkod \"" + barcode + "\" kopya bilgilerini güncellemek istediğinize emin misiniz?", "Kopya Güncelleme Onayı"))
				return;

			try
			{
				DatabaseFunctions.UpdatePhysicalCopy(copyId, txtCopyBarcode.Text, txtCopyShelf.Text, kind, chkCopyLoanable.Checked, status);
				LoadCopiesForSelectedResource();
				MessageBox.Show("Kopya güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnDeleteCopy_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvCopies);
			if (row == null)
			{
				MessageBox.Show("Lütfen silmek istediğiniz kopyayı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string barcode = Convert.ToString(row["Barcode"]);
			if (!UiTheme.ConfirmDanger("Barkod \"" + barcode + "\" kopyasını silmek istediğinize emin misiniz?", "Kopya Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeletePhysicalCopy(Convert.ToInt32(row["CopyId"]));
				LoadResources();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
