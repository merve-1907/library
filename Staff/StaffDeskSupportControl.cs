using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffDeskSupportControl : UserControl, IStaffModule
	{
		private bool _isInitializing;

		public StaffDeskSupportControl()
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

			Panel[] cards = { pnlFinesFilter, pnlFinesActions, pnlResFilter, pnlResActions, pnlDamageFilter, pnlDamageActions };
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			lblResStatus.ForeColor = UiTheme.InkMuted;
			lblResolvedStatus.ForeColor = UiTheme.InkMuted;

			UiTheme.StyleComboBox(cmbResStatus);
			UiTheme.StyleComboBox(cmbResolvedStatus);

			UiTheme.StylePrimaryButton(btnMarkFinePaid);
			UiTheme.StylePrimaryButton(btnResolveDamage);
			UiTheme.StyleSecondaryButton(btnExpireReady);

			DataGridView[] grids = { dgvFines, dgvReservations, dgvDamage, dgvRequestsReadOnly };
			foreach (DataGridView grid in grids)
				UiTheme.StyleGrid(grid);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_isInitializing = true;
			try
			{
				cmbResStatus.Items.Clear();
				cmbResStatus.Items.AddRange(new object[] { "Tümü", "Hazir", "Beklemede", "Tamamlandi", "Iptal", "SuresiDoldu" });
				cmbResStatus.SelectedIndex = 0;

				cmbResolvedStatus.Items.Clear();
				cmbResolvedStatus.Items.AddRange(new object[] { "Rafta", "Onarimda", "Kayip" });
				cmbResolvedStatus.SelectedIndex = 0;
			}
			finally
			{
				_isInitializing = false;
			}

			RefreshData();
		}

		public void RefreshData()
		{
			LoadFines();
			LoadReservations();
			LoadDamageReports();
			LoadRequests();
		}

		private void LoadFines()
		{
			dgvFines.DataSource = DatabaseFunctions.GetAllFines(chkUnpaidFinesOnly.Checked);
			UiTheme.ConfigureColumns(dgvFines, new[]
			{
				new UiTheme.ColumnSpec("FullName", "Okuyucu", 130F),
				new UiTheme.ColumnSpec("Email", "E-posta", 150F),
				new UiTheme.ColumnSpec("Title", "Kaynak Adı", 180F),
				new UiTheme.ColumnSpec("FineType", "Ceza Türü", 85F),
				new UiTheme.ColumnSpec("LateDays", "Gecikme", 70F),
				new UiTheme.ColumnSpec("Amount", "Tutar (TL)", 85F, "N2"),
				new UiTheme.ColumnSpec("IsPaid", "Ödendi", 65F),
				new UiTheme.ColumnSpec("PaidAt", "Ödeme Tarihi", 110F, "dd.MM.yyyy HH:mm"),
				new UiTheme.ColumnSpec("CreatedAt", "Oluşturulma", 110F, "dd.MM.yyyy HH:mm")
			});
		}

		private void LoadReservations()
		{
			string status = cmbResStatus.SelectedItem != null && cmbResStatus.SelectedItem.ToString() != "Tümü"
				? cmbResStatus.SelectedItem.ToString()
				: null;

			dgvReservations.DataSource = DatabaseFunctions.GetAllReservations(status);
			UiTheme.ConfigureColumns(dgvReservations, new[]
			{
				new UiTheme.ColumnSpec("Title", "Kaynak Adı", 200F),
				new UiTheme.ColumnSpec("FullName", "Okuyucu", 130F),
				new UiTheme.ColumnSpec("Email", "E-posta", 150F),
				new UiTheme.ColumnSpec("AssignedBarcode", "Ayrılan Barkod", 100F),
				new UiTheme.ColumnSpec("ReservedAt", "Talep Tarihi", 115F, "dd.MM.yyyy HH:mm"),
				new UiTheme.ColumnSpec("ReadyUntil", "Teslim Son", 115F, "dd.MM.yyyy HH:mm"),
				new UiTheme.ColumnSpec("Status", "Durum", 85F)
			});
		}

		private void LoadDamageReports()
		{
			dgvDamage.DataSource = DatabaseFunctions.GetDamageReports(chkUnresolvedDamageOnly.Checked);
			UiTheme.ConfigureColumns(dgvDamage, new[]
			{
				new UiTheme.ColumnSpec("Barcode", "Barkod", 85F),
				new UiTheme.ColumnSpec("Title", "Kaynak Adı", 180F),
				new UiTheme.ColumnSpec("CopyStatus", "Kopya Durumu", 95F),
				new UiTheme.ColumnSpec("Severity", "Derece", 70F),
				new UiTheme.ColumnSpec("DamageDescription", "Hasar Açıklaması", 230F),
				new UiTheme.ColumnSpec("ReportedBy", "Bildiren", 115F),
				new UiTheme.ColumnSpec("ReportedAt", "Tarih", 110F, "dd.MM.yyyy HH:mm"),
				new UiTheme.ColumnSpec("IsResolved", "Çözüldü", 65F)
			});
		}

		private void LoadRequests()
		{
			dgvRequestsReadOnly.DataSource = DatabaseFunctions.GetAllResourceRequests(null);
			UiTheme.ConfigureColumns(dgvRequestsReadOnly, new[]
			{
				new UiTheme.ColumnSpec("Title", "Kaynak Adı", 190F),
				new UiTheme.ColumnSpec("Author", "Yazar", 130F),
				new UiTheme.ColumnSpec("RequestedBy", "Talep Eden", 130F),
				new UiTheme.ColumnSpec("SuggestedType", "Tür", 80F),
				new UiTheme.ColumnSpec("Status", "Durum", 90F),
				new UiTheme.ColumnSpec("Justification", "Gerekçe", 190F),
				new UiTheme.ColumnSpec("CreatedAt", "Tarih", 110F, "dd.MM.yyyy HH:mm")
			});
		}

		private void FinesFilter_Changed(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			LoadFines();
		}

		private void ResFilter_Changed(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			LoadReservations();
		}

		private void DamageFilter_Changed(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			LoadDamageReports();
		}

		private void btnMarkFinePaid_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvFines);
			if (row == null)
			{
				MessageBox.Show("Lütfen ödendi işaretlenecek cezayı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int fineId = Convert.ToInt32(row["FineId"]);
			string reader = Convert.ToString(row["FullName"]);
			decimal amount = row["Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(row["Amount"]);
			if (!UiTheme.ConfirmAction(
				reader + " adlı üyenin " + amount.ToString("N2") + " TL tutarındaki cezasını ödendi olarak işaretlemek istediğinize emin misiniz?",
				"Ceza Tahsilat Onayı"))
				return;

			try
			{
				DatabaseFunctions.MarkFinePaid(fineId);
				LoadFines();
				MessageBox.Show("Ceza tahsil edildi olarak işaretlendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnExpireReady_Click(object sender, EventArgs e)
		{
			if (!UiTheme.ConfirmDanger(
				"Teslim alma süresi dolmuş tüm hazır rezervasyonlar iptal edilip kopya durumları güncellenecektir.\n\nDevam etmek istediğinize emin misiniz?",
				"Süresi Dolan Rezervasyonlar"))
				return;

			try
			{
				int count = DatabaseFunctions.ExpireOverdueReadyReservations();
				LoadReservations();
				MessageBox.Show(count + " adet süresi dolmuş hazır rezervasyon kapatıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnResolveDamage_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvDamage);
			if (row == null)
			{
				MessageBox.Show("Lütfen çözümlenecek hasar raporunu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int reportId = Convert.ToInt32(row["DamageReportId"]);
			string newStatus = cmbResolvedStatus.SelectedItem != null ? cmbResolvedStatus.SelectedItem.ToString() : "Rafta";
			string barcode = Convert.ToString(row["Barcode"]);
			string title = Convert.ToString(row["Title"]);
			string prompt = "\"" + title + "\" (Barkod: " + barcode + ") hasar raporu çözümlenecek ve kopya durumu \"" + newStatus + "\" olarak güncellenecektir.";
			bool confirmed = string.Equals(newStatus, "Kayip", StringComparison.OrdinalIgnoreCase)
				? UiTheme.ConfirmDanger(prompt + "\n\nKopya kayıp durumuna geçirilecektir. Emin misiniz?", "Hasar Çözümleme Onayı")
				: UiTheme.ConfirmAction(prompt + "\n\nDevam etmek istiyor musunuz?", "Hasar Çözümleme Onayı");
			if (!confirmed)
				return;

			try
			{
				DatabaseFunctions.ResolveDamageReport(reportId, newStatus);
				LoadDamageReports();
				MessageBox.Show("Hasar raporu çözümlendi ve kopya durumu '" + newStatus + "' olarak güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
