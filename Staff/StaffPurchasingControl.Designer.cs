namespace LibraryOtomation.Staff
{
	partial class StaffPurchasingControl
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		private void InitializeComponent()
		{
			this.splitMain = new System.Windows.Forms.SplitContainer();
			this.dgvRequests = new System.Windows.Forms.DataGridView();
			this.pnlReqActions = new System.Windows.Forms.Panel();
			this.btnCopyFromRequest = new System.Windows.Forms.Button();
			this.btnDeleteRequest = new System.Windows.Forms.Button();
			this.btnResetPendingRequest = new System.Windows.Forms.Button();
			this.btnCompleteRequest = new System.Windows.Forms.Button();
			this.btnRejectRequest = new System.Windows.Forms.Button();
			this.btnApproveRequest = new System.Windows.Forms.Button();
			this.pnlReqHeader = new System.Windows.Forms.Panel();
			this.btnReqClear = new System.Windows.Forms.Button();
			this.btnReqSearch = new System.Windows.Forms.Button();
			this.txtReqSearch = new System.Windows.Forms.TextBox();
			this.cmbReqStatus = new System.Windows.Forms.ComboBox();
			this.lblReqTitle = new System.Windows.Forms.Label();
			this.dgvOrders = new System.Windows.Forms.DataGridView();
			this.pnlOrderForm = new System.Windows.Forms.Panel();
			this.btnCancelOrder = new System.Windows.Forms.Button();
			this.btnDeliverOrder = new System.Windows.Forms.Button();
			this.btnCreateOrder = new System.Windows.Forms.Button();
			this.txtOrderPrice = new System.Windows.Forms.TextBox();
			this.lblOrderPrice = new System.Windows.Forms.Label();
			this.nudOrderQty = new System.Windows.Forms.NumericUpDown();
			this.lblOrderQty = new System.Windows.Forms.Label();
			this.txtOrderTitle = new System.Windows.Forms.TextBox();
			this.lblOrderBookTitle = new System.Windows.Forms.Label();
			this.txtSupplier = new System.Windows.Forms.TextBox();
			this.lblSupplier = new System.Windows.Forms.Label();
			this.lblLinkedReq = new System.Windows.Forms.Label();
			this.pnlOrderHeader = new System.Windows.Forms.Panel();
			this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
			this.lblOrderSection = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
			this.splitMain.Panel1.SuspendLayout();
			this.splitMain.Panel2.SuspendLayout();
			this.splitMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
			this.pnlReqActions.SuspendLayout();
			this.pnlReqHeader.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
			this.pnlOrderForm.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudOrderQty)).BeginInit();
			this.pnlOrderHeader.SuspendLayout();
			this.SuspendLayout();
			// 
			// splitMain
			// 
			this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitMain.Location = new System.Drawing.Point(0, 0);
			this.splitMain.Name = "splitMain";
			this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// splitMain.Panel1
			// 
			this.splitMain.Panel1.Controls.Add(this.dgvRequests);
			this.splitMain.Panel1.Controls.Add(this.pnlReqActions);
			this.splitMain.Panel1.Controls.Add(this.pnlReqHeader);
			// 
			// splitMain.Panel2
			// 
			this.splitMain.Panel2.Controls.Add(this.dgvOrders);
			this.splitMain.Panel2.Controls.Add(this.pnlOrderForm);
			this.splitMain.Panel2.Controls.Add(this.pnlOrderHeader);
			this.splitMain.Size = new System.Drawing.Size(900, 600);
			this.splitMain.SplitterDistance = 265;
			this.splitMain.TabIndex = 0;
			// 
			// dgvRequests
			// 
			this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRequests.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvRequests.Location = new System.Drawing.Point(0, 44);
			this.dgvRequests.Name = "dgvRequests";
			this.dgvRequests.Size = new System.Drawing.Size(900, 171);
			this.dgvRequests.TabIndex = 1;
			// 
			// pnlReqActions
			// 
			this.pnlReqActions.Controls.Add(this.btnCopyFromRequest);
			this.pnlReqActions.Controls.Add(this.btnDeleteRequest);
			this.pnlReqActions.Controls.Add(this.btnResetPendingRequest);
			this.pnlReqActions.Controls.Add(this.btnCompleteRequest);
			this.pnlReqActions.Controls.Add(this.btnRejectRequest);
			this.pnlReqActions.Controls.Add(this.btnApproveRequest);
			this.pnlReqActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlReqActions.Location = new System.Drawing.Point(0, 215);
			this.pnlReqActions.Name = "pnlReqActions";
			this.pnlReqActions.Size = new System.Drawing.Size(900, 50);
			this.pnlReqActions.TabIndex = 2;
			// 
			// btnCopyFromRequest
			// 
			this.btnCopyFromRequest.Location = new System.Drawing.Point(662, 9);
			this.btnCopyFromRequest.Name = "btnCopyFromRequest";
			this.btnCopyFromRequest.Size = new System.Drawing.Size(224, 32);
			this.btnCopyFromRequest.TabIndex = 5;
			this.btnCopyFromRequest.Text = "Sipariş Bilgisi Doldur";
			this.btnCopyFromRequest.Click += new System.EventHandler(this.btnCopyFromRequest_Click);
			// 
			// btnDeleteRequest
			// 
			this.btnDeleteRequest.Location = new System.Drawing.Point(544, 9);
			this.btnDeleteRequest.Name = "btnDeleteRequest";
			this.btnDeleteRequest.Size = new System.Drawing.Size(105, 32);
			this.btnDeleteRequest.TabIndex = 4;
			this.btnDeleteRequest.Text = "Talebi Sil";
			this.btnDeleteRequest.Click += new System.EventHandler(this.btnDeleteRequest_Click);
			// 
			// btnResetPendingRequest
			// 
			this.btnResetPendingRequest.Location = new System.Drawing.Point(416, 9);
			this.btnResetPendingRequest.Name = "btnResetPendingRequest";
			this.btnResetPendingRequest.Size = new System.Drawing.Size(120, 32);
			this.btnResetPendingRequest.TabIndex = 3;
			this.btnResetPendingRequest.Text = "Beklemeye Al";
			this.btnResetPendingRequest.Click += new System.EventHandler(this.btnResetPendingRequest_Click);
			// 
			// btnCompleteRequest
			// 
			this.btnCompleteRequest.Location = new System.Drawing.Point(248, 9);
			this.btnCompleteRequest.Name = "btnCompleteRequest";
			this.btnCompleteRequest.Size = new System.Drawing.Size(160, 32);
			this.btnCompleteRequest.TabIndex = 2;
			this.btnCompleteRequest.Text = "Tamamlandı İşaretle";
			this.btnCompleteRequest.Click += new System.EventHandler(this.btnCompleteRequest_Click);
			// 
			// btnRejectRequest
			// 
			this.btnRejectRequest.Location = new System.Drawing.Point(130, 9);
			this.btnRejectRequest.Name = "btnRejectRequest";
			this.btnRejectRequest.Size = new System.Drawing.Size(110, 32);
			this.btnRejectRequest.TabIndex = 1;
			this.btnRejectRequest.Text = "Reddet";
			this.btnRejectRequest.Click += new System.EventHandler(this.btnRejectRequest_Click);
			// 
			// btnApproveRequest
			// 
			this.btnApproveRequest.Location = new System.Drawing.Point(12, 9);
			this.btnApproveRequest.Name = "btnApproveRequest";
			this.btnApproveRequest.Size = new System.Drawing.Size(110, 32);
			this.btnApproveRequest.TabIndex = 0;
			this.btnApproveRequest.Text = "Onayla";
			this.btnApproveRequest.Click += new System.EventHandler(this.btnApproveRequest_Click);
			// 
			// pnlReqHeader
			// 
			this.pnlReqHeader.Controls.Add(this.btnReqClear);
			this.pnlReqHeader.Controls.Add(this.btnReqSearch);
			this.pnlReqHeader.Controls.Add(this.txtReqSearch);
			this.pnlReqHeader.Controls.Add(this.cmbReqStatus);
			this.pnlReqHeader.Controls.Add(this.lblReqTitle);
			this.pnlReqHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlReqHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlReqHeader.Name = "pnlReqHeader";
			this.pnlReqHeader.Size = new System.Drawing.Size(900, 44);
			this.pnlReqHeader.TabIndex = 0;
			// 
			// btnReqClear
			// 
			this.btnReqClear.Location = new System.Drawing.Point(591, 9);
			this.btnReqClear.Name = "btnReqClear";
			this.btnReqClear.Size = new System.Drawing.Size(95, 26);
			this.btnReqClear.TabIndex = 4;
			this.btnReqClear.Text = "Temizle";
			this.btnReqClear.Click += new System.EventHandler(this.btnReqClear_Click);
			// 
			// btnReqSearch
			// 
			this.btnReqSearch.Location = new System.Drawing.Point(488, 9);
			this.btnReqSearch.Name = "btnReqSearch";
			this.btnReqSearch.Size = new System.Drawing.Size(95, 26);
			this.btnReqSearch.TabIndex = 3;
			this.btnReqSearch.Text = "Ara";
			this.btnReqSearch.Click += new System.EventHandler(this.btnReqSearch_Click);
			// 
			// txtReqSearch
			// 
			this.txtReqSearch.Location = new System.Drawing.Point(210, 11);
			this.txtReqSearch.Name = "txtReqSearch";
			this.txtReqSearch.Size = new System.Drawing.Size(270, 20);
			this.txtReqSearch.TabIndex = 2;
			this.txtReqSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtReqSearch_KeyDown);
			// 
			// cmbReqStatus
			// 
			this.cmbReqStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbReqStatus.FormattingEnabled = true;
			this.cmbReqStatus.Location = new System.Drawing.Point(716, 11);
			this.cmbReqStatus.Name = "cmbReqStatus";
			this.cmbReqStatus.Size = new System.Drawing.Size(170, 21);
			this.cmbReqStatus.TabIndex = 1;
			this.cmbReqStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
			// 
			// lblReqTitle
			// 
			this.lblReqTitle.AutoSize = true;
			this.lblReqTitle.Location = new System.Drawing.Point(12, 13);
			this.lblReqTitle.Name = "lblReqTitle";
			this.lblReqTitle.Size = new System.Drawing.Size(160, 13);
			this.lblReqTitle.TabIndex = 0;
			this.lblReqTitle.Text = "Üye Kaynak Talepleri";
			// 
			// dgvOrders
			// 
			this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvOrders.Location = new System.Drawing.Point(0, 44);
			this.dgvOrders.Name = "dgvOrders";
			this.dgvOrders.Size = new System.Drawing.Size(900, 169);
			this.dgvOrders.TabIndex = 1;
			// 
			// pnlOrderForm
			// 
			this.pnlOrderForm.Controls.Add(this.btnCancelOrder);
			this.pnlOrderForm.Controls.Add(this.btnDeliverOrder);
			this.pnlOrderForm.Controls.Add(this.btnCreateOrder);
			this.pnlOrderForm.Controls.Add(this.txtOrderPrice);
			this.pnlOrderForm.Controls.Add(this.lblOrderPrice);
			this.pnlOrderForm.Controls.Add(this.nudOrderQty);
			this.pnlOrderForm.Controls.Add(this.lblOrderQty);
			this.pnlOrderForm.Controls.Add(this.txtOrderTitle);
			this.pnlOrderForm.Controls.Add(this.lblOrderBookTitle);
			this.pnlOrderForm.Controls.Add(this.txtSupplier);
			this.pnlOrderForm.Controls.Add(this.lblSupplier);
			this.pnlOrderForm.Controls.Add(this.lblLinkedReq);
			this.pnlOrderForm.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlOrderForm.Location = new System.Drawing.Point(0, 213);
			this.pnlOrderForm.Name = "pnlOrderForm";
			this.pnlOrderForm.Size = new System.Drawing.Size(900, 118);
			this.pnlOrderForm.TabIndex = 2;
			// 
			// btnCancelOrder
			// 
			this.btnCancelOrder.Location = new System.Drawing.Point(752, 74);
			this.btnCancelOrder.Name = "btnCancelOrder";
			this.btnCancelOrder.Size = new System.Drawing.Size(134, 34);
			this.btnCancelOrder.TabIndex = 11;
			this.btnCancelOrder.Text = "Siparişi İptal Et";
			this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
			// 
			// btnDeliverOrder
			// 
			this.btnDeliverOrder.Location = new System.Drawing.Point(568, 74);
			this.btnDeliverOrder.Name = "btnDeliverOrder";
			this.btnDeliverOrder.Size = new System.Drawing.Size(174, 34);
			this.btnDeliverOrder.TabIndex = 10;
			this.btnDeliverOrder.Text = "Teslim Alındı İşaretle";
			this.btnDeliverOrder.Click += new System.EventHandler(this.btnDeliverOrder_Click);
			// 
			// btnCreateOrder
			// 
			this.btnCreateOrder.Location = new System.Drawing.Point(14, 74);
			this.btnCreateOrder.Name = "btnCreateOrder";
			this.btnCreateOrder.Size = new System.Drawing.Size(186, 34);
			this.btnCreateOrder.TabIndex = 9;
			this.btnCreateOrder.Text = "Yeni Sipariş Oluştur";
			this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
			// 
			// txtOrderPrice
			// 
			this.txtOrderPrice.Location = new System.Drawing.Point(778, 36);
			this.txtOrderPrice.Name = "txtOrderPrice";
			this.txtOrderPrice.Size = new System.Drawing.Size(108, 20);
			this.txtOrderPrice.TabIndex = 8;
			this.txtOrderPrice.Text = "0";
			// 
			// lblOrderPrice
			// 
			this.lblOrderPrice.AutoSize = true;
			this.lblOrderPrice.Location = new System.Drawing.Point(776, 18);
			this.lblOrderPrice.Name = "lblOrderPrice";
			this.lblOrderPrice.Size = new System.Drawing.Size(80, 13);
			this.lblOrderPrice.TabIndex = 7;
			this.lblOrderPrice.Text = "Birim Fiyat (TL)";
			// 
			// nudOrderQty
			// 
			this.nudOrderQty.Location = new System.Drawing.Point(690, 36);
			this.nudOrderQty.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
			this.nudOrderQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			this.nudOrderQty.Name = "nudOrderQty";
			this.nudOrderQty.Size = new System.Drawing.Size(76, 20);
			this.nudOrderQty.TabIndex = 6;
			this.nudOrderQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
			// 
			// lblOrderQty
			// 
			this.lblOrderQty.AutoSize = true;
			this.lblOrderQty.Location = new System.Drawing.Point(688, 18);
			this.lblOrderQty.Name = "lblOrderQty";
			this.lblOrderQty.Size = new System.Drawing.Size(34, 13);
			this.lblOrderQty.TabIndex = 5;
			this.lblOrderQty.Text = "Adet";
			// 
			// txtOrderTitle
			// 
			this.txtOrderTitle.Location = new System.Drawing.Point(272, 36);
			this.txtOrderTitle.Name = "txtOrderTitle";
			this.txtOrderTitle.Size = new System.Drawing.Size(404, 20);
			this.txtOrderTitle.TabIndex = 4;
			// 
			// lblOrderBookTitle
			// 
			this.lblOrderBookTitle.AutoSize = true;
			this.lblOrderBookTitle.Location = new System.Drawing.Point(270, 18);
			this.lblOrderBookTitle.Name = "lblOrderBookTitle";
			this.lblOrderBookTitle.Size = new System.Drawing.Size(86, 13);
			this.lblOrderBookTitle.TabIndex = 3;
			this.lblOrderBookTitle.Text = "Kaynak Başlığı *";
			// 
			// txtSupplier
			// 
			this.txtSupplier.Location = new System.Drawing.Point(14, 36);
			this.txtSupplier.Name = "txtSupplier";
			this.txtSupplier.Size = new System.Drawing.Size(244, 20);
			this.txtSupplier.TabIndex = 2;
			// 
			// lblSupplier
			// 
			this.lblSupplier.AutoSize = true;
			this.lblSupplier.Location = new System.Drawing.Point(12, 18);
			this.lblSupplier.Name = "lblSupplier";
			this.lblSupplier.Size = new System.Drawing.Size(115, 13);
			this.lblSupplier.TabIndex = 1;
			this.lblSupplier.Text = "Tedarikçi / Yayınevi *";
			// 
			// lblLinkedReq
			// 
			this.lblLinkedReq.AutoSize = true;
			this.lblLinkedReq.Location = new System.Drawing.Point(214, 84);
			this.lblLinkedReq.Name = "lblLinkedReq";
			this.lblLinkedReq.Size = new System.Drawing.Size(195, 13);
			this.lblLinkedReq.TabIndex = 0;
			this.lblLinkedReq.Text = "Bağlı Talep: Yok (Serbest Sipariş)";
			// 
			// pnlOrderHeader
			// 
			this.pnlOrderHeader.Controls.Add(this.cmbOrderStatus);
			this.pnlOrderHeader.Controls.Add(this.lblOrderSection);
			this.pnlOrderHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlOrderHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlOrderHeader.Name = "pnlOrderHeader";
			this.pnlOrderHeader.Size = new System.Drawing.Size(900, 44);
			this.pnlOrderHeader.TabIndex = 0;
			// 
			// cmbOrderStatus
			// 
			this.cmbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbOrderStatus.FormattingEnabled = true;
			this.cmbOrderStatus.Location = new System.Drawing.Point(716, 11);
			this.cmbOrderStatus.Name = "cmbOrderStatus";
			this.cmbOrderStatus.Size = new System.Drawing.Size(170, 21);
			this.cmbOrderStatus.TabIndex = 1;
			this.cmbOrderStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
			// 
			// lblOrderSection
			// 
			this.lblOrderSection.AutoSize = true;
			this.lblOrderSection.Location = new System.Drawing.Point(12, 13);
			this.lblOrderSection.Name = "lblOrderSection";
			this.lblOrderSection.Size = new System.Drawing.Size(130, 13);
			this.lblOrderSection.TabIndex = 0;
			this.lblOrderSection.Text = "Satın Alma Siparişleri";
			// 
			// StaffPurchasingControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.splitMain);
			this.Name = "StaffPurchasingControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.splitMain.Panel1.ResumeLayout(false);
			this.splitMain.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
			this.splitMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
			this.pnlReqActions.ResumeLayout(false);
			this.pnlReqHeader.ResumeLayout(false);
			this.pnlReqHeader.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
			this.pnlOrderForm.ResumeLayout(false);
			this.pnlOrderForm.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudOrderQty)).EndInit();
			this.pnlOrderHeader.ResumeLayout(false);
			this.pnlOrderHeader.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.SplitContainer splitMain;
		private System.Windows.Forms.Panel pnlReqHeader;
		private System.Windows.Forms.Label lblReqTitle;
		private System.Windows.Forms.TextBox txtReqSearch;
		private System.Windows.Forms.Button btnReqSearch;
		private System.Windows.Forms.Button btnReqClear;
		private System.Windows.Forms.ComboBox cmbReqStatus;
		private System.Windows.Forms.DataGridView dgvRequests;
		private System.Windows.Forms.Panel pnlReqActions;
		private System.Windows.Forms.Button btnApproveRequest;
		private System.Windows.Forms.Button btnRejectRequest;
		private System.Windows.Forms.Button btnCompleteRequest;
		private System.Windows.Forms.Button btnResetPendingRequest;
		private System.Windows.Forms.Button btnDeleteRequest;
		private System.Windows.Forms.Button btnCopyFromRequest;
		private System.Windows.Forms.Panel pnlOrderHeader;
		private System.Windows.Forms.Label lblOrderSection;
		private System.Windows.Forms.ComboBox cmbOrderStatus;
		private System.Windows.Forms.DataGridView dgvOrders;
		private System.Windows.Forms.Panel pnlOrderForm;
		private System.Windows.Forms.Label lblSupplier;
		private System.Windows.Forms.TextBox txtSupplier;
		private System.Windows.Forms.Label lblOrderBookTitle;
		private System.Windows.Forms.TextBox txtOrderTitle;
		private System.Windows.Forms.Label lblOrderQty;
		private System.Windows.Forms.NumericUpDown nudOrderQty;
		private System.Windows.Forms.Label lblOrderPrice;
		private System.Windows.Forms.TextBox txtOrderPrice;
		private System.Windows.Forms.Button btnCreateOrder;
		private System.Windows.Forms.Label lblLinkedReq;
		private System.Windows.Forms.Button btnDeliverOrder;
		private System.Windows.Forms.Button btnCancelOrder;
	}
}
