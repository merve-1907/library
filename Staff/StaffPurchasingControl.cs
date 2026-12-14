using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffPurchasingControl : UserControl, IStaffModule
	{
		private UserInfo _currentUser;
		private int? _linkedRequestId;
		private bool _isInitializing;

		public StaffPurchasingControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			Panel[] cards = { pnlReqHeader, pnlReqActions, pnlOrderHeader, pnlOrderForm };
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			lblReqTitle.Font = UiTheme.SectionFont;
			lblReqTitle.ForeColor = UiTheme.InkDark;
			lblOrderSection.Font = UiTheme.SectionFont;
			lblOrderSection.ForeColor = UiTheme.InkDark;

			lblSupplier.ForeColor = UiTheme.InkMuted;
			lblOrderBookTitle.ForeColor = UiTheme.InkMuted;
			lblOrderQty.ForeColor = UiTheme.InkMuted;
			lblOrderPrice.ForeColor = UiTheme.InkMuted;
			lblLinkedReq.ForeColor = UiTheme.WarmCedar;

			UiTheme.StyleTextBox(txtReqSearch);
			UiTheme.StyleTextBox(txtSupplier);
			UiTheme.StyleTextBox(txtOrderTitle);
			UiTheme.StyleTextBox(txtOrderPrice);
			UiTheme.StyleComboBox(cmbReqStatus);
			UiTheme.StyleComboBox(cmbOrderStatus);

			UiTheme.StylePrimaryButton(btnReqSearch);
			UiTheme.StyleSecondaryButton(btnReqClear);
			UiTheme.StylePrimaryButton(btnApproveRequest);
			UiTheme.StyleDangerButton(btnRejectRequest);
			UiTheme.StylePrimaryButton(btnCompleteRequest);
			UiTheme.StyleSecondaryButton(btnResetPendingRequest);
			UiTheme.StyleDangerButton(btnDeleteRequest);
			UiTheme.StyleSecondaryButton(btnCopyFromRequest);
			UiTheme.StylePrimaryButton(btnCreateOrder);
			UiTheme.StyleSecondaryButton(btnDeliverOrder);
			UiTheme.StyleDangerButton(btnCancelOrder);

			UiTheme.StyleGrid(dgvRequests);
			UiTheme.StyleGrid(dgvOrders);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			_currentUser = currentUser;
			_isInitializing = true;
			try
			{
				StaffRequestHelper.PopulateStatusFilter(cmbReqStatus);

				cmbOrderStatus.Items.Clear();
				cmbOrderStatus.Items.AddRange(new object[] { "Tümü", "SiparisVerildi", "TeslimAlindi", "Iptal" });
				cmbOrderStatus.SelectedIndex = 0;
			}
			finally
			{
				_isInitializing = false;
			}

			RefreshData();
		}

		public void RefreshData()
		{
			LoadRequests();
			LoadOrders();
		}

		private void LoadRequests()
		{
			string status = StaffRequestHelper.GetStatusFilter(cmbReqStatus);
			dgvRequests.DataSource = DatabaseFunctions.GetAllResourceRequests(status, txtReqSearch.Text);
			StaffRequestHelper.ConfigureGrid(dgvRequests);
		}

		private void LoadOrders()
		{
			string status = cmbOrderStatus.SelectedItem != null && cmbOrderStatus.SelectedItem.ToString() != "Tümü"
				? cmbOrderStatus.SelectedItem.ToString()
				: null;

			dgvOrders.DataSource = DatabaseFunctions.GetPurchaseOrders(status);
			UiTheme.ConfigureColumns(dgvOrders, new[]
			{
				new UiTheme.ColumnSpec("ResourceTitle", "Kaynak Adı", 190F),
				new UiTheme.ColumnSpec("SupplierName", "Tedarikçi", 140F),
				new UiTheme.ColumnSpec("Quantity", "Adet", 50F),
				new UiTheme.ColumnSpec("UnitPrice", "Birim (TL)", 85F, "N2"),
				new UiTheme.ColumnSpec("TotalPrice", "Toplam (TL)", 90F, "N2"),
				new UiTheme.ColumnSpec("Status", "Durum", 95F),
				new UiTheme.ColumnSpec("OrderDate", "Sipariş", 105F, "dd.MM.yyyy"),
				new UiTheme.ColumnSpec("DeliveredDate", "Teslim", 105F, "dd.MM.yyyy")
			});
		}

		private void Filter_Changed(object sender, EventArgs e)
		{
			if (_isInitializing) return;
			RefreshData();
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
			StaffRequestHelper.ExecuteStatusChange(dgvRequests, "Onaylandi", LoadRequests);
		}

		private void btnRejectRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequests, "Reddedildi", LoadRequests);
		}

		private void btnCompleteRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequests, "Tamamlandi", LoadRequests);
		}

		private void btnResetPendingRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteStatusChange(dgvRequests, "Beklemede", LoadRequests);
		}

		private void btnDeleteRequest_Click(object sender, EventArgs e)
		{
			StaffRequestHelper.ExecuteDelete(dgvRequests, LoadRequests);
		}

		private void btnCopyFromRequest_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvRequests);
			if (row == null)
			{
				MessageBox.Show("Lütfen siparişe aktarılacak kaynak talebini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string status = Convert.ToString(row["Status"]);
			if (string.Equals(status, "Reddedildi", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(status, "Tamamlandi", StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Reddedilmiş veya tamamlanmış bir talep için yeni sipariş doldurulamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			_linkedRequestId = Convert.ToInt32(row["RequestId"]);
			txtOrderTitle.Text = Convert.ToString(row["Title"]);
			txtSupplier.Text = row["Publisher"] == DBNull.Value ? string.Empty : Convert.ToString(row["Publisher"]);
			lblLinkedReq.Text = "Bağlı Talep #" + _linkedRequestId.Value + " (" + txtOrderTitle.Text + ")";
		}

		private void btnCreateOrder_Click(object sender, EventArgs e)
		{
			decimal unitPrice;
			if (!decimal.TryParse(txtOrderPrice.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out unitPrice) || unitPrice < 0)
			{
				MessageBox.Show("Birim fiyat 0 veya pozitif bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			if (string.IsNullOrWhiteSpace(txtOrderTitle.Text) || string.IsNullOrWhiteSpace(txtSupplier.Text))
			{
				MessageBox.Show("Lütfen kaynak adı ve tedarikçi bilgisini giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int qty = (int)nudOrderQty.Value;
			decimal total = qty * unitPrice;
			if (!UiTheme.ConfirmAction(
				"Kaynak: " + txtOrderTitle.Text.Trim() + "\nTedarikçi: " + txtSupplier.Text.Trim() +
				"\nAdet: " + qty + "  |  Toplam: " + total.ToString("N2") + " TL\n\nSatın alma siparişi oluşturulsun mu?",
				"Sipariş Oluşturma Onayı"))
				return;

			try
			{
				DatabaseFunctions.CreatePurchaseOrder(
					_linkedRequestId,
					_currentUser.UserId,
					txtSupplier.Text,
					txtOrderTitle.Text,
					(int)nudOrderQty.Value,
					unitPrice);

				_linkedRequestId = null;
				lblLinkedReq.Text = "Bağlı Talep: Yok (Serbest Sipariş)";
				txtSupplier.Clear();
				txtOrderTitle.Clear();
				txtOrderPrice.Text = "0";
				nudOrderQty.Value = 1;

				RefreshData();
				MessageBox.Show("Satın alma siparişi oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void SetSelectedOrderStatus(string status)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvOrders);
			if (row == null)
			{
				MessageBox.Show("Lütfen işlem yapmak istediğiniz siparişi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string title = Convert.ToString(row["ResourceTitle"]);
			bool isCancel = string.Equals(status, "Iptal", StringComparison.OrdinalIgnoreCase);
			bool confirmed = isCancel
				? UiTheme.ConfirmDanger("\"" + title + "\" siparişini iptal etmek istediğinize emin misiniz?", "Sipariş İptal Onayı")
				: UiTheme.ConfirmAction("\"" + title + "\" siparişini teslim alındı olarak işaretlemek (ve bağlı talebi tamamlamak) istediğinize emin misiniz?", "Teslim Alma Onayı");
			if (!confirmed)
				return;

			try
			{
				DatabaseFunctions.UpdatePurchaseOrderStatus(Convert.ToInt32(row["OrderId"]), status);
				RefreshData();
				MessageBox.Show("Sipariş durumu '" + status + "' olarak güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnDeliverOrder_Click(object sender, EventArgs e)
		{
			SetSelectedOrderStatus("TeslimAlindi");
		}

		private void btnCancelOrder_Click(object sender, EventArgs e)
		{
			SetSelectedOrderStatus("Iptal");
		}
	}
}
