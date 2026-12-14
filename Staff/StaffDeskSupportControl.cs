using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffDeskSupportControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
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

			Panel[] cards = { pnlFinesFilter, pnlFinesActions, pnlResFilter, pnlResActions, pnlDamageFilter, pnlDamageActions, pnlReqFilter, pnlReqActions };
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			lblResStatus.ForeColor = UiTheme.InkMuted;
			lblResolvedStatus.ForeColor = UiTheme.InkMuted;
			lblReqStatusFilter.ForeColor = UiTheme.InkMuted;

			UiTheme.StyleComboBox(cmbResStatus);
			UiTheme.StyleComboBox(cmbResolvedStatus);
			UiTheme.StyleComboBox(cmbReqStatus);
			UiTheme.StyleTextBox(txtReqSearch);

			UiTheme.StylePrimaryButton(btnMarkFinePaid);
			UiTheme.StylePrimaryButton(btnResolveDamage);
			UiTheme.StylePrimaryButton(btnApproveReservation);
			UiTheme.StylePrimaryButton(btnHandoverReservation);
			UiTheme.StyleDangerButton(btnCancelReservation);
			UiTheme.StyleSecondaryButton(btnExpireReady);
			UiTheme.StylePrimaryButton(btnReqSearch);
			UiTheme.StyleSecondaryButton(btnReqClear);
			UiTheme.StylePrimaryButton(btnApproveRequest);
			UiTheme.StyleDangerButton(btnRejectRequest);
			UiTheme.StylePrimaryButton(btnCompleteRequest);
			UiTheme.StyleSecondaryButton(btnResetPendingRequest);
			UiTheme.StyleDangerButton(btnDeleteRequest);

			DataGridView[] grids = { dgvFines, dgvReservations, dgvDamage, dgvRequestsReadOnly };
			foreach (DataGridView grid in grids)
				UiTheme.StyleGrid(grid);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;
			_isInitializing = true;
			try
			{
				cmbResStatus.Items.Clear();
				cmbResStatus.Items.AddRange(new object[] { "Tümü", "Hazir", "Beklemede", "Tamamlandi", "Iptal", "SuresiDoldu" });
				cmbResStatus.SelectedIndex = 0;

				cmbResolvedStatus.Items.Clear();
				cmbResolvedStatus.Items.AddRange(new object[] { "Rafta", "Onarimda", "Kayip" });
				cmbResolvedStatus.SelectedIndex = 0;

				StaffRequestHelper.PopulateStatusFilter(cmbReqStatus);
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
			string status = StaffRequestHelper.GetStatusFilter(cmbReqStatus);
			dgvRequestsReadOnly.DataSource = DatabaseFunctions.GetAllResourceRequests(status, txtReqSearch.Text);
			StaffRequestHelper.ConfigureGrid(dgvRequestsReadOnly);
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

		private void ReqFilter_Changed(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			LoadRequests();
		}

		private void btnReqSearch_Click(object sender, EventArgs e)
		{
			LoadRequests();
		}

		private void btnReqClear_Click(object sender, EventArgs e)
		{
			txtReqSearch.Clear();
			cmbReqStatus.SelectedIndex = 0;
			LoadRequests();
		}

		private void txtReqSearch_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.SuppressKeyPress = true;
				LoadRequests();
			}
		}

		private void btnApproveRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequestsReadOnly, "Onaylandi", LoadRequests);
		}

		private void btnRejectRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequestsReadOnly, "Reddedildi", LoadRequests);
		}

		private void btnCompleteRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequestsReadOnly, "Tamamlandi", LoadRequests);
		}

		private void btnResetPendingRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequestsReadOnly, "Beklemede", LoadRequests);
		}

		private void btnDeleteRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteDelete(dgvRequestsReadOnly, LoadRequests);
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

		private void btnApproveReservation_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvReservations);
			if (row == null)
			{
				MessageBox.Show("Lütfen onaylanacak rezervasyonu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string status = Convert.ToString(row["Status"]);
			if (!string.Equals(status, "Beklemede", StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Yalnızca 'Beklemede' durumundaki rezervasyonlar onaylanıp kopya ayrılabilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			int reservationId = Convert.ToInt32(row["ReservationId"]);
			string fullName = Convert.ToString(row["FullName"]);
			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmAction(
				fullName + " adlı üyenin \"" + title + "\" rezervasyonunu onaylayıp raftaki uygun bir kopyayı bankoda ayırmak istiyor musunuz?",
				"Rezervasyon Onayı"))
				return;

			try
			{
				string barcode = DatabaseFunctions.PreparePendingReservation(reservationId);
				LoadReservations();
				MessageBox.Show(
					"Rezervasyon onaylandı. " + barcode + " barkodlu kopya üye adına 2 gün süreyle ayrıldı ve bilgilendirme e-postası kuyruğa eklendi.",
					"Başarılı",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnHandoverReservation_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvReservations);
			if (row == null)
			{
				MessageBox.Show("Lütfen ödünç teslim edilecek rezervasyonu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (_currentUser == null)
			{
				MessageBox.Show("Oturum açmış personel bilgisi bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string status = Convert.ToString(row["Status"]);
			if (!string.Equals(status, "Hazir", StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Yalnızca 'Hazir' durumundaki (kopyası ayrılmış) rezervasyonlar ödünç teslim edilebilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			string barcode = Convert.ToString(row["AssignedBarcode"]);
			if (string.IsNullOrWhiteSpace(barcode))
			{
				MessageBox.Show("Bu rezervasyona atanmış bir kopya barkodu bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int userId = Convert.ToInt32(row["UserId"]);
			string fullName = Convert.ToString(row["FullName"]);
			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmAction(
				fullName + " adlı üyeye \"" + title + "\" (Barkod: " + barcode + ") kaynağını ödünç olarak teslim etmek istediğinize emin misiniz?",
				"Rezervasyon Teslim Onayı"))
				return;

			try
			{
				DatabaseFunctions.CreateLoan(barcode, userId, _currentUser.UserId);
				LoadReservations();
				MessageBox.Show("\"" + title + "\" (" + barcode + ") ödünç olarak teslim edildi ve rezervasyon tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnCancelReservation_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvReservations);
			if (row == null)
			{
				MessageBox.Show("Lütfen iptal edilecek rezervasyonu seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string status = Convert.ToString(row["Status"]);
			if (!string.Equals(status, "Beklemede", StringComparison.OrdinalIgnoreCase) &&
				!string.Equals(status, "Hazir", StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Yalnızca 'Beklemede' veya 'Hazir' durumundaki rezervasyonlar iptal edilebilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			int reservationId = Convert.ToInt32(row["ReservationId"]);
			int userId = Convert.ToInt32(row["UserId"]);
			string fullName = Convert.ToString(row["FullName"]);
			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger(
				fullName + " adlı üyenin \"" + title + "\" rezervasyonunu iptal etmek istediğinize emin misiniz?\n\nAyrılmış bir kopya varsa rafa iade edilecek veya sıradaki üyeye aktarılacaktır.",
				"Rezervasyon İptal Onayı"))
				return;

			try
			{
				DatabaseFunctions.CancelReservation(reservationId, userId);
				LoadReservations();
				MessageBox.Show("Rezervasyon iptal edildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
