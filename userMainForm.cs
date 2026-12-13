using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryOtomation
{
	public partial class userMainForm : Form
	{
		private sealed class ColumnSpec
		{
			public string Name { get; set; }
			public string Header { get; set; }
			public float Weight { get; set; }
			public string Format { get; set; }

			public ColumnSpec(string name, string header, float weight = 100F, string format = null)
			{
				Name = name;
				Header = header;
				Weight = weight;
				Format = format;
			}
		}

		private readonly UserInfo _user;
		private readonly Functions _functions = new Functions();
		private readonly Button[] _navButtons;
		private readonly string[] _sectionSubtitles =
		{
			"Kütüphane kaynaklarını arayın, raf durumunu ve e-kaynak erişimini görüntüleyin",
			"Aktif ödünçlerinizi takip edin, uygun yayınların süresini uzatın ve geçmişi inceleyin",
			"Rezerve ettiğiniz kaynakların sırasını ve banko teslim durumunu yönetin",
			"Gecikme, hasar veya kayıp kaynaklı ceza kayıtlarınızı görüntüleyin",
			"Kişisel okuma listelerinizi oluşturun ve favori kaynaklarınızı düzenleyin",
			"Kütüphaneye kazandırılmasını istediğiniz yeni kaynaklar için talep oluşturun",
			"Üyelik bilgilerinizi görüntüleyin, iletişim ve şifre ayarlarınızı güncelleyin"
		};

		private bool _isInitializing;

		public bool SignedOut { get; private set; }

		public userMainForm() : this(null)
		{
		}

		public userMainForm(UserInfo userInfo)
		{
			_user = userInfo;
			InitializeComponent();

			_navButtons = new[]
			{
				btnNavCatalog,
				btnNavLoans,
				btnNavReservations,
				btnNavFines,
				btnNavReadingLists,
				btnNavRequests,
				btnNavAccount
			};

			ApplyTheme();
		}

		private bool IsGuest
		{
			get { return _user == null; }
		}

		private void ApplyTheme()
		{
			UiTheme.ApplyFormBase(this);

			pnlSidebar.BackColor = UiTheme.WalnutDark;
			pnlBrand.BackColor = UiTheme.WalnutDark;
			pnlUserBadge.BackColor = UiTheme.OakMedium;
			lblBrandTitle.ForeColor = UiTheme.LightCream;
			lblBrandSub.ForeColor = UiTheme.TanBorder;
			lblUserName.ForeColor = UiTheme.LightCream;
			lblUserRole.ForeColor = UiTheme.TanBorder;

			UiTheme.StyleCard(pnlHeader);
			lblPageTitle.Font = UiTheme.TitleFont;
			lblPageTitle.ForeColor = UiTheme.InkDark;
			lblPageSubtitle.Font = UiTheme.SmallFont;
			lblPageSubtitle.ForeColor = UiTheme.InkMuted;
			lblStatusSummary.Font = UiTheme.ButtonFont;
			lblStatusSummary.ForeColor = UiTheme.InkDark;
			UiTheme.StyleSecondaryButton(btnRefresh);

			UiTheme.StyleDangerButton(btnLogout);
			btnLogout.TextAlign = ContentAlignment.MiddleLeft;
			btnLogout.Padding = new Padding(16, 0, 8, 0);

			Panel[] cards =
			{
				pnlCatalogFilter, pnlCatalogActions, pnlLoanQuota, pnlLoansAction,
				pnlReservationInfo, pnlReservationActions, pnlFineSummary,
				pnlNewList, pnlListItemsHeader, pnlListItemsFooter,
				pnlNewRequest, pnlRequestsFooter, pnlProfileCard, pnlUpdateCredsCard
			};
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			Label[] sectionLabels =
			{
				lblLoanRuleTitle, lblActiveLoansTitle, lblLoanHistoryTitle,
				lblUnpaidFineCaption, lblSelectedListTitle, lblNewRequestTitle,
				lblProfileCardTitle, lblUpdateCredsTitle
			};
			foreach (Label lbl in sectionLabels)
			{
				lbl.Font = UiTheme.SectionFont;
				lbl.ForeColor = UiTheme.InkDark;
			}

			Label[] mutedLabels =
			{
				lblSearchKeyword, lblCategoryFilter, lblTypeFilter, lblQuickList,
				lblCatalogDetail, lblLoanRuleSummary, lblLoansHint, lblReservationHint,
				lblFineNote, lblNewList, lblReqTitle, lblReqAuthor, lblReqPublisher,
				lblReqIsbn, lblReqType, lblReqJustification, lblRequestsHint, lblCurrentPassword,
				lblNewPhone, lblNewPassword, lblNewPasswordConfirm, lblPasswordRuleHint
			};
			foreach (Label lbl in mutedLabels)
				lbl.ForeColor = UiTheme.InkMuted;

			TextBox[] inputs =
			{
				txtCatalogSearch, txtNewListName, txtReqTitle, txtReqAuthor,
				txtReqPublisher, txtReqIsbn, txtReqJustification,
				txtCurrentPassword, txtNewPhone, txtNewPassword, txtNewPasswordConfirm
			};
			foreach (TextBox input in inputs)
				UiTheme.StyleTextBox(input);

			ComboBox[] combos = { cmbCatalogCategory, cmbResourceType, cmbQuickReadingList, cmbReqType };
			foreach (ComboBox combo in combos)
				UiTheme.StyleComboBox(combo);

			Button[] primaryButtons =
			{
				btnCatalogSearch, btnReserveResource, btnRenewLoan,
				btnCreateList, btnSubmitRequest, btnUpdateAccount
			};
			foreach (Button btn in primaryButtons)
				UiTheme.StylePrimaryButton(btn);

			Button[] secondaryButtons = { btnCatalogClear, btnOpenElectronic, btnAddToReadingList };
			foreach (Button btn in secondaryButtons)
				UiTheme.StyleSecondaryButton(btn);

			Button[] dangerButtons = { btnCancelReservation, btnDeleteList, btnRemoveListItem, btnRemoveRequest };
			foreach (Button btn in dangerButtons)
				UiTheme.StyleDangerButton(btn);

			DataGridView[] grids =
			{
				dgvCatalog, dgvActiveLoans, dgvLoanHistory, dgvReservations,
				dgvFines, dgvReadingLists, dgvReadingListItems, dgvMyRequests
			};
			foreach (DataGridView grid in grids)
				UiTheme.StyleGrid(grid);

			dgvCatalog.CellFormatting += dgvCatalog_CellFormatting;
		}

		private void userMainForm_Load(object sender, EventArgs e)
		{
			if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
				return;

			UiTheme.HideTabHeaders(mainTabControl);

			_isInitializing = true;
			try
			{
				ConfigureUserMode();
				InitializeFilterCombos();
				LoadCatalog();

				if (!IsGuest)
				{
					LoadAllMemberData();
					SelectSection(_user.MustChangePassword ? 6 : 0);
				}
				else
				{
					SelectSection(0);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				_isInitializing = false;
			}
		}

		private void ConfigureUserMode()
		{
			if (IsGuest)
			{
				Text = "Kütüphane Otomasyonu | Misafir Katalog Görünümü";
				lblBrandSub.Text = "Misafir Erişimi";
				lblUserName.Text = "Misafir Kullanıcı";
				lblUserRole.Text = "Sadece Katalog Arama";
				lblStatusSummary.Text = "Misafir Modu (Ödünç ve rezervasyon için giriş yapınız)";
				lblStatusSummary.ForeColor = UiTheme.InkMuted;
				btnLogout.Text = "  Giriş Ekranına Dön";

				for (int i = 1; i < _navButtons.Length; i++)
					_navButtons[i].Visible = false;

				btnReserveResource.Visible = false;
				lblQuickList.Visible = false;
				cmbQuickReadingList.Visible = false;
				btnAddToReadingList.Visible = false;
			}
			else
			{
				Text = "Kütüphane Otomasyonu | Üye Portalı";
				lblBrandSub.Text = "Okuyucu Portalı";
				lblUserName.Text = _user.FullName;
				lblUserRole.Text = _user.RoleName;
				btnLogout.Text = "  Çıkış Yap";
			}
		}

		private void InitializeFilterCombos()
		{
			DataTable categories = DatabaseFunctions.GetCategories();
			DataRow allRow = categories.NewRow();
			allRow["CategoryId"] = DBNull.Value;
			allRow["CategoryName"] = "Tüm Kategoriler";
			categories.Rows.InsertAt(allRow, 0);

			cmbCatalogCategory.DisplayMember = "CategoryName";
			cmbCatalogCategory.ValueMember = "CategoryId";
			cmbCatalogCategory.DataSource = categories;

			cmbResourceType.Items.Clear();
			cmbResourceType.Items.AddRange(new object[] { "Tümü", "Fiziksel", "Elektronik", "Arsiv" });
			cmbResourceType.SelectedIndex = 0;

			cmbReqType.Items.Clear();
			cmbReqType.Items.AddRange(new object[] { "Fiziksel", "Elektronik", "Arsiv" });
			cmbReqType.SelectedIndex = 0;
		}

		private void SelectSection(int index)
		{
			if (index < 0 || index >= mainTabControl.TabCount)
				return;
			if (IsGuest && index != 0)
				return;

			mainTabControl.SelectedIndex = index;
			lblPageTitle.Text = mainTabControl.TabPages[index].Text;
			lblPageSubtitle.Text = _sectionSubtitles[index];

			for (int i = 0; i < _navButtons.Length; i++)
				UiTheme.StyleSidebarButton(_navButtons[i], i == index);
		}

		private void NavButton_Click(object sender, EventArgs e)
		{
			Button button = sender as Button;
			if (button == null || button.Tag == null) return;
			SelectSection(Convert.ToInt32(button.Tag));
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			if (!IsGuest && !UiTheme.ConfirmAction("Oturumunuzu kapatıp giriş ekranına dönmek istediğinize emin misiniz?", "Çıkış Onayı"))
				return;

			SignedOut = true;
			Close();
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			try
			{
				LoadCatalog();
				if (!IsGuest)
					LoadAllMemberData();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#region Data Loading

		private void LoadAllMemberData()
		{
			LoadLoansAndQuota();
			LoadReservations();
			LoadFines();
			LoadReadingLists();
			LoadResourceRequests();
			LoadProfile();
			UpdateHeaderSummary();
		}

		private void LoadCatalog()
		{
			int? categoryId = null;
			if (cmbCatalogCategory.SelectedValue != null && cmbCatalogCategory.SelectedValue != DBNull.Value)
				categoryId = Convert.ToInt32(cmbCatalogCategory.SelectedValue);

			string resourceType = null;
			if (cmbResourceType.SelectedItem != null && cmbResourceType.SelectedItem.ToString() != "Tümü")
				resourceType = cmbResourceType.SelectedItem.ToString();

			DataTable table = DatabaseFunctions.SearchCatalog(txtCatalogSearch.Text, categoryId, resourceType);
			dgvCatalog.DataSource = table;

			ConfigureColumns(dgvCatalog, new[]
			{
				new ColumnSpec("Title", "Başlık", 220F),
				new ColumnSpec("Author", "Yazar", 140F),
				new ColumnSpec("CategoryName", "Kategori", 130F),
				new ColumnSpec("ResourceType", "Tür", 80F),
				new ColumnSpec("MaterialKind", "Materyal", 95F),
				new ColumnSpec("ShelfCode", "Raf Kodu", 85F),
				new ColumnSpec("Barcode", "Barkod", 90F),
				new ColumnSpec("CopyStatus", "Kopya Durumu", 95F),
				new ColumnSpec("ElectronicSubType", "E-Tür", 85F),
				new ColumnSpec("ElectronicIsActive", "E-Aktif", 60F)
			});

			UpdateSelectedCatalogDetails();
		}

		private void LoadLoansAndQuota()
		{
			DataTable activeLoans = DatabaseFunctions.GetActiveLoansByUser(_user.UserId);
			dgvActiveLoans.DataSource = activeLoans;
			ConfigureColumns(dgvActiveLoans, new[]
			{
				new ColumnSpec("Title", "Kaynak Adı", 220F),
				new ColumnSpec("Barcode", "Barkod", 95F),
				new ColumnSpec("MaterialKind", "Materyal", 95F),
				new ColumnSpec("LoanDate", "Ödünç Tarihi", 120F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("DueDate", "Son Teslim", 120F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("RenewalCount", "Uzatma", 65F),
				new ColumnSpec("OverdueDays", "Gecikme (Gün)", 85F),
				new ColumnSpec("CalculatedLateFine", "Gecikme Cezası (TL)", 110F, "N2")
			});

			DataTable history = DatabaseFunctions.GetLoanHistoryByUser(_user.UserId);
			dgvLoanHistory.DataSource = history;
			ConfigureColumns(dgvLoanHistory, new[]
			{
				new ColumnSpec("Title", "Kaynak Adı", 240F),
				new ColumnSpec("Barcode", "Barkod", 95F),
				new ColumnSpec("MaterialKind", "Materyal", 95F),
				new ColumnSpec("LoanDate", "Ödünç Tarihi", 125F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("DueDate", "Son Teslim", 125F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("ReturnDate", "İade Tarihi", 125F, "dd.MM.yyyy HH:mm")
			});

			DataRow profile = DatabaseFunctions.GetUserProfile(_user.UserId);
			if (profile != null)
			{
				int bookCount = CountActiveByKind(activeLoans, "Kitap");
				int multimediaCount = CountActiveByKind(activeLoans, "Multimedya");
				int reserveCount = CountActiveByKind(activeLoans, "RezervMateryal");

				lblLoanRuleSummary.Text = string.Format(
					"Kural: {0}   |   Kitap: {1}/{2} ({3} gün)   |   Multimedya: {4}/{5} ({6} gün)   |   Rezerv: {7}/{8} ({9} saat)   |   Maks. Uzatma: {10}",
					profile["RuleName"],
					bookCount, profile["MaxBookLoans"], profile["BookLoanDays"],
					multimediaCount, profile["MaxMultimediaLoans"], profile["MultimediaLoanDays"],
					reserveCount, profile["MaxReserveLoans"], profile["ReserveLoanHours"],
					profile["MaxRenewalsPerItem"]);
			}
		}

		private static int CountActiveByKind(DataTable loans, string materialKind)
		{
			int count = 0;
			foreach (DataRow row in loans.Rows)
			{
				if (string.Equals(Convert.ToString(row["MaterialKind"]), materialKind, StringComparison.OrdinalIgnoreCase))
					count++;
			}
			return count;
		}

		private void LoadReservations()
		{
			DataTable table = DatabaseFunctions.GetReservationsByUser(_user.UserId);
			dgvReservations.DataSource = table;
			ConfigureColumns(dgvReservations, new[]
			{
				new ColumnSpec("Title", "Kaynak Adı", 250F),
				new ColumnSpec("Author", "Yazar", 160F),
				new ColumnSpec("ReservedAt", "Talep Tarihi", 130F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("ReadyUntil", "Teslim Son Tarihi", 130F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("Status", "Durum", 100F)
			});
		}

		private void LoadFines()
		{
			DataTable table = DatabaseFunctions.GetFinesByUser(_user.UserId);
			dgvFines.DataSource = table;
			ConfigureColumns(dgvFines, new[]
			{
				new ColumnSpec("Title", "Kaynak Adı", 240F),
				new ColumnSpec("FineType", "Ceza Türü", 95F),
				new ColumnSpec("LateDays", "Gecikme (Gün)", 95F),
				new ColumnSpec("Amount", "Tutar (TL)", 95F, "N2"),
				new ColumnSpec("IsPaid", "Ödendi", 70F),
				new ColumnSpec("PaidAt", "Ödeme Tarihi", 125F, "dd.MM.yyyy HH:mm"),
				new ColumnSpec("CreatedAt", "Oluşturulma", 125F, "dd.MM.yyyy HH:mm")
			});

			decimal unpaidTotal = DatabaseFunctions.GetUnpaidFineTotal(_user.UserId);
			lblUnpaidFineTotal.Text = unpaidTotal.ToString("N2") + " TL";
			lblUnpaidFineTotal.ForeColor = unpaidTotal > 0 ? UiTheme.MahoganyRed : UiTheme.ForestGreen;
		}

		private void LoadReadingLists()
		{
			DataTable lists = DatabaseFunctions.GetReadingListsByUser(_user.UserId);
			dgvReadingLists.DataSource = lists;
			ConfigureColumns(dgvReadingLists, new[]
			{
				new ColumnSpec("ListName", "Liste Adı", 180F),
				new ColumnSpec("ItemCount", "Kaynak", 65F),
				new ColumnSpec("CreatedAt", "Oluşturma", 110F, "dd.MM.yyyy")
			});

			object previousQuickId = cmbQuickReadingList.SelectedValue;
			cmbQuickReadingList.DisplayMember = "ListName";
			cmbQuickReadingList.ValueMember = "ReadingListId";
			cmbQuickReadingList.DataSource = lists.Copy();
			if (previousQuickId != null && previousQuickId != DBNull.Value)
				cmbQuickReadingList.SelectedValue = previousQuickId;

			LoadSelectedReadingListItems();
		}

		private void LoadSelectedReadingListItems()
		{
			DataRowView selectedList = GetSelectedRow(dgvReadingLists);
			if (selectedList == null)
			{
				lblSelectedListTitle.Text = "Seçili Liste İçeriği";
				dgvReadingListItems.DataSource = null;
				return;
			}

			int listId = Convert.ToInt32(selectedList["ReadingListId"]);
			lblSelectedListTitle.Text = "Liste: " + Convert.ToString(selectedList["ListName"]);

			DataTable items = DatabaseFunctions.GetReadingListItems(listId);
			dgvReadingListItems.DataSource = items;
			ConfigureColumns(dgvReadingListItems, new[]
			{
				new ColumnSpec("Title", "Kaynak Adı", 220F),
				new ColumnSpec("Author", "Yazar", 140F),
				new ColumnSpec("CategoryName", "Kategori", 130F),
				new ColumnSpec("ResourceType", "Tür", 85F),
				new ColumnSpec("PublicationYear", "Yıl", 60F),
				new ColumnSpec("AddedAt", "Eklenme", 110F, "dd.MM.yyyy")
			});
		}

		private void LoadResourceRequests()
		{
			DataTable requests = DatabaseFunctions.GetResourceRequestsByUser(_user.UserId);
			dgvMyRequests.DataSource = requests;
			ConfigureColumns(dgvMyRequests, new[]
			{
				new ColumnSpec("Title", "Kaynak Adı", 210F),
				new ColumnSpec("Author", "Yazar", 130F),
				new ColumnSpec("Publisher", "Yayınevi", 120F),
				new ColumnSpec("ISBN_ISSN", "ISBN / ISSN", 110F),
				new ColumnSpec("SuggestedType", "Tür", 85F),
				new ColumnSpec("Status", "Durum", 95F),
				new ColumnSpec("CreatedAt", "Talep Tarihi", 120F, "dd.MM.yyyy HH:mm")
			});
		}

		private void LoadProfile()
		{
			DataRow profile = DatabaseFunctions.GetUserProfile(_user.UserId);
			if (profile == null) return;

			string studentNo = profile["StudentOrStaffNo"] == DBNull.Value ? "-" : Convert.ToString(profile["StudentOrStaffNo"]);
			string phone = profile["Phone"] == DBNull.Value ? "-" : Convert.ToString(profile["Phone"]);

			lblProfileNameVal.Text = "Ad Soyad: " + profile["FullName"];
			lblProfileEmailVal.Text = "E-posta: " + profile["Email"];
			lblProfileNoVal.Text = "Öğrenci / Personel No: " + studentNo;
			lblProfilePhoneVal.Text = "Telefon: " + phone;
			lblProfileRoleVal.Text = "Rol: " + profile["RoleName"];
			lblProfileRuleVal.Text = "Üyelik Kuralı: " + profile["RuleName"] +
				" (Maks. " + profile["MaxBookLoans"] + " kitap / " + profile["BookLoanDays"] + " gün)";

			txtNewPhone.Text = phone == "-" ? string.Empty : phone;
		}

		private void UpdateHeaderSummary()
		{
			DataTable activeLoans = dgvActiveLoans.DataSource as DataTable;
			int activeCount = activeLoans != null ? activeLoans.Rows.Count : 0;
			decimal unpaidTotal = DatabaseFunctions.GetUnpaidFineTotal(_user.UserId);

			lblStatusSummary.Text = string.Format("Aktif Ödünç: {0}  |  Ödenmemiş Ceza: {1:N2} TL", activeCount, unpaidTotal);
			lblStatusSummary.ForeColor = unpaidTotal > 0 ? UiTheme.MahoganyRed : UiTheme.ForestGreen;
		}

		#endregion

		#region Catalog Actions

		private void btnCatalogSearch_Click(object sender, EventArgs e)
		{
			try
			{
				LoadCatalog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnCatalogClear_Click(object sender, EventArgs e)
		{
			_isInitializing = true;
			txtCatalogSearch.Clear();
			cmbCatalogCategory.SelectedIndex = 0;
			cmbResourceType.SelectedIndex = 0;
			_isInitializing = false;

			btnCatalogSearch_Click(sender, e);
		}

		private void CatalogFilter_Changed(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			btnCatalogSearch_Click(sender, e);
		}

		private void txtCatalogSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				btnCatalogSearch_Click(sender, e);
			}
		}

		private void dgvCatalog_SelectionChanged(object sender, EventArgs e)
		{
			UpdateSelectedCatalogDetails();
		}

		private void dgvCatalog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
			if (dgvCatalog.Columns[e.ColumnIndex].Name != "CopyStatus" || e.Value == null) return;

			string status = e.Value.ToString();
			if (status == "Rafta")
				e.CellStyle.ForeColor = UiTheme.ForestGreen;
			else if (status == "Rezerve")
				e.CellStyle.ForeColor = UiTheme.AmberOchre;
			else if (status == "Oduncte" || status == "Hasarli" || status == "Kayip")
				e.CellStyle.ForeColor = UiTheme.MahoganyRed;
		}

		private void UpdateSelectedCatalogDetails()
		{
			DataRowView row = GetSelectedRow(dgvCatalog);
			if (row == null)
			{
				lblCatalogDetail.Text = "Detayları görmek için listeden bir kaynak seçiniz.";
				btnReserveResource.Enabled = false;
				btnOpenElectronic.Enabled = false;
				btnAddToReadingList.Enabled = false;
				return;
			}

			string type = Convert.ToString(row["ResourceType"]);
			string publisher = row["Publisher"] == DBNull.Value ? "-" : Convert.ToString(row["Publisher"]);
			string year = row["PublicationYear"] == DBNull.Value ? "-" : Convert.ToString(row["PublicationYear"]);
			string isbn = row["ISBN_ISSN"] == DBNull.Value ? "-" : Convert.ToString(row["ISBN_ISSN"]);
			string desc = row["Description"] == DBNull.Value ? string.Empty : Convert.ToString(row["Description"]);

			string extraInfo = string.Empty;
			if (type == "Elektronik")
			{
				bool isActive = row["ElectronicIsActive"] != DBNull.Value && Convert.ToBoolean(row["ElectronicIsActive"]);
				string endDate = row["LicenseEndDate"] == DBNull.Value ? "-" : Convert.ToDateTime(row["LicenseEndDate"]).ToString("dd.MM.yyyy");
				extraInfo = "Lisans Bitiş: " + endDate + (isActive ? " (Aktif)" : " (Süresi Dolmuş/Pasif)");
			}
			else if (type == "Arsiv")
			{
				string code = row["ArchiveCode"] == DBNull.Value ? "-" : Convert.ToString(row["ArchiveCode"]);
				string access = row["AccessCondition"] == DBNull.Value ? "-" : Convert.ToString(row["AccessCondition"]);
				extraInfo = "Arşiv Kodu: " + code + " | Erişim: " + access;
			}
			else
			{
				bool loanable = row["IsLoanable"] != DBNull.Value && Convert.ToBoolean(row["IsLoanable"]);
				extraInfo = loanable ? "Ödünç Verilebilir" : "Kütüphane İçi Kullanım (Ödünç Verilemez)";
			}

			lblCatalogDetail.Text = string.Format(
				"Yayınevi: {0} ({1})  |  ISBN/ISSN: {2}  |  {3}\n{4}",
				publisher, year, isbn, extraInfo, desc);

			bool canReserve = !IsGuest
				&& type == "Fiziksel"
				&& row["IsLoanable"] != DBNull.Value
				&& Convert.ToBoolean(row["IsLoanable"]);
			btnReserveResource.Enabled = canReserve;

			bool hasUrl = type == "Elektronik"
				&& row["AccessUrl"] != DBNull.Value
				&& !string.IsNullOrWhiteSpace(Convert.ToString(row["AccessUrl"]));
			btnOpenElectronic.Enabled = hasUrl;

			btnAddToReadingList.Enabled = !IsGuest;
		}

		private void btnReserveResource_Click(object sender, EventArgs e)
		{
			if (IsGuest) return;
			DataRowView row = GetSelectedRow(dgvCatalog);
			if (row == null) return;

			int resourceId = Convert.ToInt32(row["ResourceId"]);
			string title = Convert.ToString(row["Title"]);

			try
			{
				DatabaseFunctions.CreateReservation(resourceId, _user.UserId);
				MessageBox.Show("\"" + title + "\" kaynağı için rezervasyon oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadReservations();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Rezervasyon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnOpenElectronic_Click(object sender, EventArgs e)
		{
			DataRowView row = GetSelectedRow(dgvCatalog);
			if (row == null) return;

			bool isActive = row["ElectronicIsActive"] != DBNull.Value && Convert.ToBoolean(row["ElectronicIsActive"]);
			if (!isActive)
			{
				MessageBox.Show("Bu elektronik kaynağın lisansı aktif değil veya süresi dolmuş.", "Erişim Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string url = Convert.ToString(row["AccessUrl"]);
			Uri uri;
			if (!Uri.TryCreate(url, UriKind.Absolute, out uri)
				|| (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
			{
				MessageBox.Show("Geçerli bir erişim bağlantısı bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
			}
			catch (Exception ex)
			{
				MessageBox.Show("Bağlantı açılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnAddToReadingList_Click(object sender, EventArgs e)
		{
			if (IsGuest) return;
			DataRowView row = GetSelectedRow(dgvCatalog);
			if (row == null) return;

			if (cmbQuickReadingList.SelectedValue == null || cmbQuickReadingList.SelectedValue == DBNull.Value)
			{
				MessageBox.Show("Önce 'Okuma Listelerim' sekmesinden bir okuma listesi oluşturunuz.", "Liste Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			int listId = Convert.ToInt32(cmbQuickReadingList.SelectedValue);
			int resourceId = Convert.ToInt32(row["ResourceId"]);

			try
			{
				DatabaseFunctions.AddReadingListItem(listId, resourceId);
				MessageBox.Show("Kaynak seçili okuma listesine eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadReadingLists();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		#endregion

		#region Member Actions

		private void btnRenewLoan_Click(object sender, EventArgs e)
		{
			DataRowView row = GetSelectedRow(dgvActiveLoans);
			if (row == null)
			{
				MessageBox.Show("Lütfen süresini uzatmak istediğiniz aktif ödünç kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int loanId = Convert.ToInt32(row["LoanId"]);
			string title = Convert.ToString(row["Title"]);
			string barcode = Convert.ToString(row["Barcode"]);
			if (!UiTheme.ConfirmAction("\"" + title + "\" (Barkod: " + barcode + ") kaydının ödünç süresini uzatmak istediğinize emin misiniz?", "Süre Uzatma Onayı"))
				return;

			try
			{
				DatabaseFunctions.RenewLoan(loanId, _user.UserId);
				MessageBox.Show("Ödünç süresi başarıyla uzatıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadLoansAndQuota();
				UpdateHeaderSummary();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uzatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnCancelReservation_Click(object sender, EventArgs e)
		{
			DataRowView row = GetSelectedRow(dgvReservations);
			if (row == null)
			{
				MessageBox.Show("Lütfen iptal etmek istediğiniz rezervasyonu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int reservationId = Convert.ToInt32(row["ReservationId"]);
			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger("\"" + title + "\" rezervasyonunu iptal etmek istediğinize emin misiniz?", "Rezervasyon İptal Onayı"))
				return;

			try
			{
				DatabaseFunctions.CancelReservation(reservationId, _user.UserId);
				MessageBox.Show("Rezervasyon iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadReservations();
				LoadCatalog();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnCreateList_Click(object sender, EventArgs e)
		{
			try
			{
				DatabaseFunctions.CreateReadingList(_user.UserId, txtNewListName.Text);
				txtNewListName.Clear();
				LoadReadingLists();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnDeleteList_Click(object sender, EventArgs e)
		{
			DataRowView row = GetSelectedRow(dgvReadingLists);
			if (row == null)
			{
				MessageBox.Show("Silmek istediğiniz okuma listesini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string listName = Convert.ToString(row["ListName"]);
			if (!UiTheme.ConfirmDanger("\"" + listName + "\" listesini silmek istediğinize emin misiniz?", "Liste Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeleteReadingList(Convert.ToInt32(row["ReadingListId"]), _user.UserId);
				LoadReadingLists();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void dgvReadingLists_SelectionChanged(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			LoadSelectedReadingListItems();
		}

		private void btnRemoveListItem_Click(object sender, EventArgs e)
		{
			DataRowView row = GetSelectedRow(dgvReadingListItems);
			if (row == null)
			{
				MessageBox.Show("Listeden çıkarmak istediğiniz kaynağı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string itemTitle = Convert.ToString(row["Title"]);
			DataRowView selectedList = GetSelectedRow(dgvReadingLists);
			string listPrompt = selectedList != null
				? "\"" + Convert.ToString(selectedList["ListName"]) + "\" listesinden \"" + itemTitle + "\" kaynağını çıkarmak istediğinize emin misiniz?"
				: "\"" + itemTitle + "\" kaynağını listeden çıkarmak istediğinize emin misiniz?";
			if (!UiTheme.ConfirmDanger(listPrompt, "Kaynak Çıkarma Onayı"))
				return;

			try
			{
				DatabaseFunctions.RemoveReadingListItem(Convert.ToInt32(row["ReadingListItemId"]), _user.UserId);
				LoadReadingLists();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private bool EnsureRequiredField(TextBox field, string fieldName)
		{
			if (!string.IsNullOrWhiteSpace(field.Text))
				return true;

			MessageBox.Show(fieldName + " alanı boş bırakılamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			field.Focus();
			return false;
		}

		private void btnSubmitRequest_Click(object sender, EventArgs e)
		{
			if (!EnsureRequiredField(txtReqTitle, "Kaynak Adı")
				|| !EnsureRequiredField(txtReqAuthor, "Yazar")
				|| !EnsureRequiredField(txtReqPublisher, "Yayınevi")
				|| !EnsureRequiredField(txtReqIsbn, "ISBN / ISSN")
				|| !EnsureRequiredField(txtReqJustification, "Talep Gerekçesi / Açıklama"))
			{
				return;
			}
			if (cmbReqType.SelectedItem == null)
			{
				MessageBox.Show("Lütfen önerilen kaynak türünü seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				cmbReqType.Focus();
				return;
			}

			try
			{
				string suggestedType = cmbReqType.SelectedItem.ToString();
				DatabaseFunctions.CreateResourceRequest(
					_user.UserId,
					txtReqTitle.Text,
					txtReqAuthor.Text,
					txtReqPublisher.Text,
					txtReqIsbn.Text,
					suggestedType,
					txtReqJustification.Text);

				txtReqTitle.Clear();
				txtReqAuthor.Clear();
				txtReqPublisher.Clear();
				txtReqIsbn.Clear();
				txtReqJustification.Clear();

				MessageBox.Show("Kaynak talebiniz oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
				LoadResourceRequests();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnRemoveRequest_Click(object sender, EventArgs e)
		{
			DataRowView row = GetSelectedRow(dgvMyRequests);
			if (row == null)
			{
				MessageBox.Show("Lütfen silmek istediğiniz kaynak talebini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string status = Convert.ToString(row["Status"]);
			if (!string.Equals(status, "Beklemede", StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Yalnızca 'Beklemede' durumundaki kaynak talepleri silinebilir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger("\"" + title + "\" kaynak talebini silmek istediğinize emin misiniz?", "Talep Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeleteResourceRequest(Convert.ToInt32(row["RequestId"]), _user.UserId);
				LoadResourceRequests();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnUpdateAccount_Click(object sender, EventArgs e)
		{
			string currentPassword = txtCurrentPassword.Text;
			string newPhone = string.IsNullOrWhiteSpace(txtNewPhone.Text) ? null : txtNewPhone.Text.Trim();
			string newPassword = string.IsNullOrEmpty(txtNewPassword.Text) ? null : txtNewPassword.Text;

			if (string.IsNullOrEmpty(currentPassword))
			{
				MessageBox.Show("Değişiklik yapmak için mevcut şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
				DatabaseFunctions.UpdateAccountCredentials(_user.UserId, currentPassword, null, newPassword, newPhone);

				if (newPassword != null)
					_user.MustChangePassword = false;

				txtCurrentPassword.Clear();
				txtNewPassword.Clear();
				txtNewPasswordConfirm.Clear();

				LoadProfile();
				MessageBox.Show("Hesap bilgileriniz güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		#endregion

		#region Grid Helpers

		private static DataRowView GetSelectedRow(DataGridView grid)
		{
			if (grid == null || grid.CurrentRow == null)
				return null;
			return grid.CurrentRow.DataBoundItem as DataRowView;
		}

		private static void ConfigureColumns(DataGridView grid, ColumnSpec[] specs)
		{
			if (grid == null || grid.Columns.Count == 0)
				return;

			HashSet<string> visibleNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < specs.Length; i++)
				visibleNames.Add(specs[i].Name);

			foreach (DataGridViewColumn col in grid.Columns)
			{
				if (!visibleNames.Contains(col.Name))
					col.Visible = false;
			}

			for (int i = 0; i < specs.Length; i++)
			{
				ColumnSpec spec = specs[i];
				DataGridViewColumn col = grid.Columns[spec.Name];
				if (col == null) continue;

				col.Visible = true;
				col.HeaderText = spec.Header;
				col.DisplayIndex = i;
				col.FillWeight = spec.Weight;
				if (!string.IsNullOrEmpty(spec.Format))
					col.DefaultCellStyle.Format = spec.Format;
			}
		}

		#endregion
	}
}
