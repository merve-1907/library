namespace LibraryOtomation.Staff
{
	partial class StaffDeskSupportControl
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
			this.subTabs = new System.Windows.Forms.TabControl();
			this.tabFinesMgmt = new System.Windows.Forms.TabPage();
			this.dgvFines = new System.Windows.Forms.DataGridView();
			this.pnlFinesActions = new System.Windows.Forms.Panel();
			this.btnMarkFinePaid = new System.Windows.Forms.Button();
			this.pnlFinesFilter = new System.Windows.Forms.Panel();
			this.chkUnpaidFinesOnly = new System.Windows.Forms.CheckBox();
			this.tabReservationsMgmt = new System.Windows.Forms.TabPage();
			this.dgvReservations = new System.Windows.Forms.DataGridView();
			this.pnlResActions = new System.Windows.Forms.Panel();
			this.btnApproveReservation = new System.Windows.Forms.Button();
			this.btnHandoverReservation = new System.Windows.Forms.Button();
			this.btnCancelReservation = new System.Windows.Forms.Button();
			this.btnExpireReady = new System.Windows.Forms.Button();
			this.pnlResFilter = new System.Windows.Forms.Panel();
			this.cmbResStatus = new System.Windows.Forms.ComboBox();
			this.lblResStatus = new System.Windows.Forms.Label();
			this.tabDamageMgmt = new System.Windows.Forms.TabPage();
			this.dgvDamage = new System.Windows.Forms.DataGridView();
			this.pnlDamageActions = new System.Windows.Forms.Panel();
			this.btnResolveDamage = new System.Windows.Forms.Button();
			this.cmbResolvedStatus = new System.Windows.Forms.ComboBox();
			this.lblResolvedStatus = new System.Windows.Forms.Label();
			this.pnlDamageFilter = new System.Windows.Forms.Panel();
			this.chkUnresolvedDamageOnly = new System.Windows.Forms.CheckBox();
			this.tabRequestsView = new System.Windows.Forms.TabPage();
			this.dgvRequestsReadOnly = new System.Windows.Forms.DataGridView();
			this.pnlReqActions = new System.Windows.Forms.Panel();
			this.btnApproveRequest = new System.Windows.Forms.Button();
			this.btnRejectRequest = new System.Windows.Forms.Button();
			this.btnCompleteRequest = new System.Windows.Forms.Button();
			this.btnResetPendingRequest = new System.Windows.Forms.Button();
			this.btnDeleteRequest = new System.Windows.Forms.Button();
			this.pnlReqFilter = new System.Windows.Forms.Panel();
			this.lblReqStatusFilter = new System.Windows.Forms.Label();
			this.cmbReqStatus = new System.Windows.Forms.ComboBox();
			this.txtReqSearch = new System.Windows.Forms.TextBox();
			this.btnReqSearch = new System.Windows.Forms.Button();
			this.btnReqClear = new System.Windows.Forms.Button();
			this.subTabs.SuspendLayout();
			this.tabFinesMgmt.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvFines)).BeginInit();
			this.pnlFinesActions.SuspendLayout();
			this.pnlFinesFilter.SuspendLayout();
			this.tabReservationsMgmt.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
			this.pnlResActions.SuspendLayout();
			this.pnlResFilter.SuspendLayout();
			this.tabDamageMgmt.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvDamage)).BeginInit();
			this.pnlDamageActions.SuspendLayout();
			this.pnlDamageFilter.SuspendLayout();
			this.tabRequestsView.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRequestsReadOnly)).BeginInit();
			this.pnlReqActions.SuspendLayout();
			this.pnlReqFilter.SuspendLayout();
			this.SuspendLayout();
			// 
			// subTabs
			// 
			this.subTabs.Controls.Add(this.tabFinesMgmt);
			this.subTabs.Controls.Add(this.tabReservationsMgmt);
			this.subTabs.Controls.Add(this.tabDamageMgmt);
			this.subTabs.Controls.Add(this.tabRequestsView);
			this.subTabs.Dock = System.Windows.Forms.DockStyle.Fill;
			this.subTabs.Location = new System.Drawing.Point(0, 0);
			this.subTabs.Name = "subTabs";
			this.subTabs.SelectedIndex = 0;
			this.subTabs.Size = new System.Drawing.Size(900, 600);
			this.subTabs.TabIndex = 0;
			// 
			// tabFinesMgmt
			// 
			this.tabFinesMgmt.Controls.Add(this.dgvFines);
			this.tabFinesMgmt.Controls.Add(this.pnlFinesActions);
			this.tabFinesMgmt.Controls.Add(this.pnlFinesFilter);
			this.tabFinesMgmt.Location = new System.Drawing.Point(4, 22);
			this.tabFinesMgmt.Name = "tabFinesMgmt";
			this.tabFinesMgmt.Size = new System.Drawing.Size(892, 574);
			this.tabFinesMgmt.TabIndex = 0;
			this.tabFinesMgmt.Text = "Ceza Tahsilat";
			// 
			// dgvFines
			// 
			this.dgvFines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvFines.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvFines.Location = new System.Drawing.Point(0, 46);
			this.dgvFines.Name = "dgvFines";
			this.dgvFines.Size = new System.Drawing.Size(892, 472);
			this.dgvFines.TabIndex = 1;
			// 
			// pnlFinesActions
			// 
			this.pnlFinesActions.Controls.Add(this.btnMarkFinePaid);
			this.pnlFinesActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlFinesActions.Location = new System.Drawing.Point(0, 518);
			this.pnlFinesActions.Name = "pnlFinesActions";
			this.pnlFinesActions.Size = new System.Drawing.Size(892, 56);
			this.pnlFinesActions.TabIndex = 2;
			// 
			// btnMarkFinePaid
			// 
			this.btnMarkFinePaid.Location = new System.Drawing.Point(14, 11);
			this.btnMarkFinePaid.Name = "btnMarkFinePaid";
			this.btnMarkFinePaid.Size = new System.Drawing.Size(210, 34);
			this.btnMarkFinePaid.TabIndex = 0;
			this.btnMarkFinePaid.Text = "Seçili Cezayı Ödendi İşaretle";
			this.btnMarkFinePaid.Click += new System.EventHandler(this.btnMarkFinePaid_Click);
			// 
			// pnlFinesFilter
			// 
			this.pnlFinesFilter.Controls.Add(this.chkUnpaidFinesOnly);
			this.pnlFinesFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlFinesFilter.Location = new System.Drawing.Point(0, 0);
			this.pnlFinesFilter.Name = "pnlFinesFilter";
			this.pnlFinesFilter.Size = new System.Drawing.Size(892, 46);
			this.pnlFinesFilter.TabIndex = 0;
			// 
			// chkUnpaidFinesOnly
			// 
			this.chkUnpaidFinesOnly.AutoSize = true;
			this.chkUnpaidFinesOnly.Checked = true;
			this.chkUnpaidFinesOnly.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkUnpaidFinesOnly.Location = new System.Drawing.Point(14, 14);
			this.chkUnpaidFinesOnly.Name = "chkUnpaidFinesOnly";
			this.chkUnpaidFinesOnly.Size = new System.Drawing.Size(188, 17);
			this.chkUnpaidFinesOnly.TabIndex = 0;
			this.chkUnpaidFinesOnly.Text = "Sadece ödenmemiş cezaları göster";
			this.chkUnpaidFinesOnly.UseVisualStyleBackColor = true;
			this.chkUnpaidFinesOnly.CheckedChanged += new System.EventHandler(this.FinesFilter_Changed);
			// 
			// tabReservationsMgmt
			// 
			this.tabReservationsMgmt.Controls.Add(this.dgvReservations);
			this.tabReservationsMgmt.Controls.Add(this.pnlResActions);
			this.tabReservationsMgmt.Controls.Add(this.pnlResFilter);
			this.tabReservationsMgmt.Location = new System.Drawing.Point(4, 22);
			this.tabReservationsMgmt.Name = "tabReservationsMgmt";
			this.tabReservationsMgmt.Size = new System.Drawing.Size(892, 574);
			this.tabReservationsMgmt.TabIndex = 1;
			this.tabReservationsMgmt.Text = "Rezervasyonlar";
			// 
			// dgvReservations
			// 
			this.dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvReservations.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvReservations.Location = new System.Drawing.Point(0, 48);
			this.dgvReservations.Name = "dgvReservations";
			this.dgvReservations.Size = new System.Drawing.Size(892, 470);
			this.dgvReservations.TabIndex = 1;
			// 
			// pnlResActions
			// 
			this.pnlResActions.Controls.Add(this.btnApproveReservation);
			this.pnlResActions.Controls.Add(this.btnHandoverReservation);
			this.pnlResActions.Controls.Add(this.btnCancelReservation);
			this.pnlResActions.Controls.Add(this.btnExpireReady);
			this.pnlResActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlResActions.Location = new System.Drawing.Point(0, 518);
			this.pnlResActions.Name = "pnlResActions";
			this.pnlResActions.Size = new System.Drawing.Size(892, 56);
			this.pnlResActions.TabIndex = 2;
			// 
			// btnApproveReservation
			// 
			this.btnApproveReservation.Location = new System.Drawing.Point(14, 11);
			this.btnApproveReservation.Name = "btnApproveReservation";
			this.btnApproveReservation.Size = new System.Drawing.Size(195, 34);
			this.btnApproveReservation.TabIndex = 0;
			this.btnApproveReservation.Text = "Onayla / Kopya Ayır";
			this.btnApproveReservation.Click += new System.EventHandler(this.btnApproveReservation_Click);
			// 
			// btnHandoverReservation
			// 
			this.btnHandoverReservation.Location = new System.Drawing.Point(219, 11);
			this.btnHandoverReservation.Name = "btnHandoverReservation";
			this.btnHandoverReservation.Size = new System.Drawing.Size(170, 34);
			this.btnHandoverReservation.TabIndex = 1;
			this.btnHandoverReservation.Text = "Ödünç Teslim Et";
			this.btnHandoverReservation.Click += new System.EventHandler(this.btnHandoverReservation_Click);
			// 
			// btnCancelReservation
			// 
			this.btnCancelReservation.Location = new System.Drawing.Point(399, 11);
			this.btnCancelReservation.Name = "btnCancelReservation";
			this.btnCancelReservation.Size = new System.Drawing.Size(185, 34);
			this.btnCancelReservation.TabIndex = 2;
			this.btnCancelReservation.Text = "Rezervasyonu İptal Et";
			this.btnCancelReservation.Click += new System.EventHandler(this.btnCancelReservation_Click);
			// 
			// btnExpireReady
			// 
			this.btnExpireReady.Location = new System.Drawing.Point(594, 11);
			this.btnExpireReady.Name = "btnExpireReady";
			this.btnExpireReady.Size = new System.Drawing.Size(284, 34);
			this.btnExpireReady.TabIndex = 3;
			this.btnExpireReady.Text = "Süresi Dolan Hazır Rezervasyonları Kapat";
			this.btnExpireReady.Click += new System.EventHandler(this.btnExpireReady_Click);
			// 
			// pnlResFilter
			// 
			this.pnlResFilter.Controls.Add(this.cmbResStatus);
			this.pnlResFilter.Controls.Add(this.lblResStatus);
			this.pnlResFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlResFilter.Location = new System.Drawing.Point(0, 0);
			this.pnlResFilter.Name = "pnlResFilter";
			this.pnlResFilter.Size = new System.Drawing.Size(892, 48);
			this.pnlResFilter.TabIndex = 0;
			// 
			// cmbResStatus
			// 
			this.cmbResStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbResStatus.FormattingEnabled = true;
			this.cmbResStatus.Location = new System.Drawing.Point(124, 13);
			this.cmbResStatus.Name = "cmbResStatus";
			this.cmbResStatus.Size = new System.Drawing.Size(180, 21);
			this.cmbResStatus.TabIndex = 1;
			this.cmbResStatus.SelectedIndexChanged += new System.EventHandler(this.ResFilter_Changed);
			// 
			// lblResStatus
			// 
			this.lblResStatus.AutoSize = true;
			this.lblResStatus.Location = new System.Drawing.Point(14, 16);
			this.lblResStatus.Name = "lblResStatus";
			this.lblResStatus.Size = new System.Drawing.Size(96, 13);
			this.lblResStatus.TabIndex = 0;
			this.lblResStatus.Text = "Durum Filtresi:";
			// 
			// tabDamageMgmt
			// 
			this.tabDamageMgmt.Controls.Add(this.dgvDamage);
			this.tabDamageMgmt.Controls.Add(this.pnlDamageActions);
			this.tabDamageMgmt.Controls.Add(this.pnlDamageFilter);
			this.tabDamageMgmt.Location = new System.Drawing.Point(4, 22);
			this.tabDamageMgmt.Name = "tabDamageMgmt";
			this.tabDamageMgmt.Size = new System.Drawing.Size(892, 574);
			this.tabDamageMgmt.TabIndex = 2;
			this.tabDamageMgmt.Text = "Hasar Raporları";
			// 
			// dgvDamage
			// 
			this.dgvDamage.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDamage.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvDamage.Location = new System.Drawing.Point(0, 46);
			this.dgvDamage.Name = "dgvDamage";
			this.dgvDamage.Size = new System.Drawing.Size(892, 472);
			this.dgvDamage.TabIndex = 1;
			// 
			// pnlDamageActions
			// 
			this.pnlDamageActions.Controls.Add(this.btnResolveDamage);
			this.pnlDamageActions.Controls.Add(this.cmbResolvedStatus);
			this.pnlDamageActions.Controls.Add(this.lblResolvedStatus);
			this.pnlDamageActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlDamageActions.Location = new System.Drawing.Point(0, 518);
			this.pnlDamageActions.Name = "pnlDamageActions";
			this.pnlDamageActions.Size = new System.Drawing.Size(892, 56);
			this.pnlDamageActions.TabIndex = 2;
			// 
			// btnResolveDamage
			// 
			this.btnResolveDamage.Location = new System.Drawing.Point(344, 11);
			this.btnResolveDamage.Name = "btnResolveDamage";
			this.btnResolveDamage.Size = new System.Drawing.Size(195, 34);
			this.btnResolveDamage.TabIndex = 2;
			this.btnResolveDamage.Text = "Hasar Kaydını Çözümle";
			this.btnResolveDamage.Click += new System.EventHandler(this.btnResolveDamage_Click);
			// 
			// cmbResolvedStatus
			// 
			this.cmbResolvedStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbResolvedStatus.FormattingEnabled = true;
			this.cmbResolvedStatus.Location = new System.Drawing.Point(168, 17);
			this.cmbResolvedStatus.Name = "cmbResolvedStatus";
			this.cmbResolvedStatus.Size = new System.Drawing.Size(160, 21);
			this.cmbResolvedStatus.TabIndex = 1;
			// 
			// lblResolvedStatus
			// 
			this.lblResolvedStatus.AutoSize = true;
			this.lblResolvedStatus.Location = new System.Drawing.Point(14, 20);
			this.lblResolvedStatus.Name = "lblResolvedStatus";
			this.lblResolvedStatus.Size = new System.Drawing.Size(145, 13);
			this.lblResolvedStatus.TabIndex = 0;
			this.lblResolvedStatus.Text = "Yeni Kopya Durumu:";
			// 
			// pnlDamageFilter
			// 
			this.pnlDamageFilter.Controls.Add(this.chkUnresolvedDamageOnly);
			this.pnlDamageFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlDamageFilter.Location = new System.Drawing.Point(0, 0);
			this.pnlDamageFilter.Name = "pnlDamageFilter";
			this.pnlDamageFilter.Size = new System.Drawing.Size(892, 46);
			this.pnlDamageFilter.TabIndex = 0;
			// 
			// chkUnresolvedDamageOnly
			// 
			this.chkUnresolvedDamageOnly.AutoSize = true;
			this.chkUnresolvedDamageOnly.Checked = true;
			this.chkUnresolvedDamageOnly.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkUnresolvedDamageOnly.Location = new System.Drawing.Point(14, 14);
			this.chkUnresolvedDamageOnly.Name = "chkUnresolvedDamageOnly";
			this.chkUnresolvedDamageOnly.Size = new System.Drawing.Size(210, 17);
			this.chkUnresolvedDamageOnly.TabIndex = 0;
			this.chkUnresolvedDamageOnly.Text = "Sadece açık hasar raporlarını göster";
			this.chkUnresolvedDamageOnly.UseVisualStyleBackColor = true;
			this.chkUnresolvedDamageOnly.CheckedChanged += new System.EventHandler(this.DamageFilter_Changed);
			// 
			// tabRequestsView
			// 
			this.tabRequestsView.Controls.Add(this.dgvRequestsReadOnly);
			this.tabRequestsView.Controls.Add(this.pnlReqActions);
			this.tabRequestsView.Controls.Add(this.pnlReqFilter);
			this.tabRequestsView.Location = new System.Drawing.Point(4, 22);
			this.tabRequestsView.Name = "tabRequestsView";
			this.tabRequestsView.Size = new System.Drawing.Size(892, 574);
			this.tabRequestsView.TabIndex = 3;
			this.tabRequestsView.Text = "Kaynak Talepleri";
			// 
			// dgvRequestsReadOnly
			// 
			this.dgvRequestsReadOnly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRequestsReadOnly.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvRequestsReadOnly.Location = new System.Drawing.Point(0, 46);
			this.dgvRequestsReadOnly.Name = "dgvRequestsReadOnly";
			this.dgvRequestsReadOnly.Size = new System.Drawing.Size(892, 472);
			this.dgvRequestsReadOnly.TabIndex = 1;
			// 
			// pnlReqActions
			// 
			this.pnlReqActions.Controls.Add(this.btnApproveRequest);
			this.pnlReqActions.Controls.Add(this.btnRejectRequest);
			this.pnlReqActions.Controls.Add(this.btnCompleteRequest);
			this.pnlReqActions.Controls.Add(this.btnResetPendingRequest);
			this.pnlReqActions.Controls.Add(this.btnDeleteRequest);
			this.pnlReqActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlReqActions.Location = new System.Drawing.Point(0, 518);
			this.pnlReqActions.Name = "pnlReqActions";
			this.pnlReqActions.Size = new System.Drawing.Size(892, 56);
			this.pnlReqActions.TabIndex = 2;
			// 
			// btnApproveRequest
			// 
			this.btnApproveRequest.Location = new System.Drawing.Point(14, 11);
			this.btnApproveRequest.Name = "btnApproveRequest";
			this.btnApproveRequest.Size = new System.Drawing.Size(120, 34);
			this.btnApproveRequest.TabIndex = 0;
			this.btnApproveRequest.Text = "Onayla";
			this.btnApproveRequest.Click += new System.EventHandler(this.btnApproveRequest_Click);
			// 
			// btnRejectRequest
			// 
			this.btnRejectRequest.Location = new System.Drawing.Point(144, 11);
			this.btnRejectRequest.Name = "btnRejectRequest";
			this.btnRejectRequest.Size = new System.Drawing.Size(120, 34);
			this.btnRejectRequest.TabIndex = 1;
			this.btnRejectRequest.Text = "Reddet";
			this.btnRejectRequest.Click += new System.EventHandler(this.btnRejectRequest_Click);
			// 
			// btnCompleteRequest
			// 
			this.btnCompleteRequest.Location = new System.Drawing.Point(274, 11);
			this.btnCompleteRequest.Name = "btnCompleteRequest";
			this.btnCompleteRequest.Size = new System.Drawing.Size(170, 34);
			this.btnCompleteRequest.TabIndex = 2;
			this.btnCompleteRequest.Text = "Tamamlandı İşaretle";
			this.btnCompleteRequest.Click += new System.EventHandler(this.btnCompleteRequest_Click);
			// 
			// btnResetPendingRequest
			// 
			this.btnResetPendingRequest.Location = new System.Drawing.Point(454, 11);
			this.btnResetPendingRequest.Name = "btnResetPendingRequest";
			this.btnResetPendingRequest.Size = new System.Drawing.Size(130, 34);
			this.btnResetPendingRequest.TabIndex = 3;
			this.btnResetPendingRequest.Text = "Beklemeye Al";
			this.btnResetPendingRequest.Click += new System.EventHandler(this.btnResetPendingRequest_Click);
			// 
			// btnDeleteRequest
			// 
			this.btnDeleteRequest.Location = new System.Drawing.Point(594, 11);
			this.btnDeleteRequest.Name = "btnDeleteRequest";
			this.btnDeleteRequest.Size = new System.Drawing.Size(120, 34);
			this.btnDeleteRequest.TabIndex = 4;
			this.btnDeleteRequest.Text = "Talebi Sil";
			this.btnDeleteRequest.Click += new System.EventHandler(this.btnDeleteRequest_Click);
			// 
			// pnlReqFilter
			// 
			this.pnlReqFilter.Controls.Add(this.btnReqClear);
			this.pnlReqFilter.Controls.Add(this.btnReqSearch);
			this.pnlReqFilter.Controls.Add(this.txtReqSearch);
			this.pnlReqFilter.Controls.Add(this.cmbReqStatus);
			this.pnlReqFilter.Controls.Add(this.lblReqStatusFilter);
			this.pnlReqFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlReqFilter.Location = new System.Drawing.Point(0, 0);
			this.pnlReqFilter.Name = "pnlReqFilter";
			this.pnlReqFilter.Size = new System.Drawing.Size(892, 46);
			this.pnlReqFilter.TabIndex = 0;
			// 
			// lblReqStatusFilter
			// 
			this.lblReqStatusFilter.AutoSize = true;
			this.lblReqStatusFilter.Location = new System.Drawing.Point(14, 15);
			this.lblReqStatusFilter.Name = "lblReqStatusFilter";
			this.lblReqStatusFilter.Size = new System.Drawing.Size(42, 13);
			this.lblReqStatusFilter.TabIndex = 0;
			this.lblReqStatusFilter.Text = "Durum:";
			// 
			// cmbReqStatus
			// 
			this.cmbReqStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbReqStatus.FormattingEnabled = true;
			this.cmbReqStatus.Location = new System.Drawing.Point(64, 12);
			this.cmbReqStatus.Name = "cmbReqStatus";
			this.cmbReqStatus.Size = new System.Drawing.Size(145, 21);
			this.cmbReqStatus.TabIndex = 1;
			this.cmbReqStatus.SelectedIndexChanged += new System.EventHandler(this.ReqFilter_Changed);
			// 
			// txtReqSearch
			// 
			this.txtReqSearch.Location = new System.Drawing.Point(221, 12);
			this.txtReqSearch.Name = "txtReqSearch";
			this.txtReqSearch.Size = new System.Drawing.Size(310, 20);
			this.txtReqSearch.TabIndex = 2;
			this.txtReqSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtReqSearch_KeyDown);
			// 
			// btnReqSearch
			// 
			this.btnReqSearch.Location = new System.Drawing.Point(541, 10);
			this.btnReqSearch.Name = "btnReqSearch";
			this.btnReqSearch.Size = new System.Drawing.Size(90, 26);
			this.btnReqSearch.TabIndex = 3;
			this.btnReqSearch.Text = "Ara";
			this.btnReqSearch.Click += new System.EventHandler(this.btnReqSearch_Click);
			// 
			// btnReqClear
			// 
			this.btnReqClear.Location = new System.Drawing.Point(639, 10);
			this.btnReqClear.Name = "btnReqClear";
			this.btnReqClear.Size = new System.Drawing.Size(95, 26);
			this.btnReqClear.TabIndex = 4;
			this.btnReqClear.Text = "Temizle";
			this.btnReqClear.Click += new System.EventHandler(this.btnReqClear_Click);
			// 
			// StaffDeskSupportControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.subTabs);
			this.Name = "StaffDeskSupportControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.subTabs.ResumeLayout(false);
			this.tabFinesMgmt.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvFines)).EndInit();
			this.pnlFinesActions.ResumeLayout(false);
			this.pnlFinesFilter.ResumeLayout(false);
			this.pnlFinesFilter.PerformLayout();
			this.tabReservationsMgmt.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
			this.pnlResActions.ResumeLayout(false);
			this.pnlResFilter.ResumeLayout(false);
			this.pnlResFilter.PerformLayout();
			this.tabDamageMgmt.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvDamage)).EndInit();
			this.pnlDamageActions.ResumeLayout(false);
			this.pnlDamageActions.PerformLayout();
			this.pnlDamageFilter.ResumeLayout(false);
			this.pnlDamageFilter.PerformLayout();
			this.tabRequestsView.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvRequestsReadOnly)).EndInit();
			this.pnlReqActions.ResumeLayout(false);
			this.pnlReqFilter.ResumeLayout(false);
			this.pnlReqFilter.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TabControl subTabs;
		private System.Windows.Forms.TabPage tabFinesMgmt;
		private System.Windows.Forms.Panel pnlFinesFilter;
		private System.Windows.Forms.CheckBox chkUnpaidFinesOnly;
		private System.Windows.Forms.DataGridView dgvFines;
		private System.Windows.Forms.Panel pnlFinesActions;
		private System.Windows.Forms.Button btnMarkFinePaid;
		private System.Windows.Forms.TabPage tabReservationsMgmt;
		private System.Windows.Forms.Panel pnlResFilter;
		private System.Windows.Forms.Label lblResStatus;
		private System.Windows.Forms.ComboBox cmbResStatus;
		private System.Windows.Forms.DataGridView dgvReservations;
		private System.Windows.Forms.Panel pnlResActions;
		private System.Windows.Forms.Button btnApproveReservation;
		private System.Windows.Forms.Button btnHandoverReservation;
		private System.Windows.Forms.Button btnCancelReservation;
		private System.Windows.Forms.Button btnExpireReady;
		private System.Windows.Forms.TabPage tabDamageMgmt;
		private System.Windows.Forms.Panel pnlDamageFilter;
		private System.Windows.Forms.CheckBox chkUnresolvedDamageOnly;
		private System.Windows.Forms.DataGridView dgvDamage;
		private System.Windows.Forms.Panel pnlDamageActions;
		private System.Windows.Forms.Label lblResolvedStatus;
		private System.Windows.Forms.ComboBox cmbResolvedStatus;
		private System.Windows.Forms.Button btnResolveDamage;
		private System.Windows.Forms.TabPage tabRequestsView;
		private System.Windows.Forms.Panel pnlReqFilter;
		private System.Windows.Forms.Label lblReqStatusFilter;
		private System.Windows.Forms.ComboBox cmbReqStatus;
		private System.Windows.Forms.TextBox txtReqSearch;
		private System.Windows.Forms.Button btnReqSearch;
		private System.Windows.Forms.Button btnReqClear;
		private System.Windows.Forms.DataGridView dgvRequestsReadOnly;
		private System.Windows.Forms.Panel pnlReqActions;
		private System.Windows.Forms.Button btnApproveRequest;
		private System.Windows.Forms.Button btnRejectRequest;
		private System.Windows.Forms.Button btnCompleteRequest;
		private System.Windows.Forms.Button btnResetPendingRequest;
		private System.Windows.Forms.Button btnDeleteRequest;
	}
}
