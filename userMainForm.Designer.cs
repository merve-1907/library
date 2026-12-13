namespace LibraryOtomation
{
	partial class userMainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.pnlSidebar = new System.Windows.Forms.Panel();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnNavAccount = new System.Windows.Forms.Button();
			this.btnNavRequests = new System.Windows.Forms.Button();
			this.btnNavReadingLists = new System.Windows.Forms.Button();
			this.btnNavFines = new System.Windows.Forms.Button();
			this.btnNavReservations = new System.Windows.Forms.Button();
			this.btnNavLoans = new System.Windows.Forms.Button();
			this.btnNavCatalog = new System.Windows.Forms.Button();
			this.pnlUserBadge = new System.Windows.Forms.Panel();
			this.lblUserRole = new System.Windows.Forms.Label();
			this.lblUserName = new System.Windows.Forms.Label();
			this.pnlBrand = new System.Windows.Forms.Panel();
			this.lblBrandSub = new System.Windows.Forms.Label();
			this.lblBrandTitle = new System.Windows.Forms.Label();
			this.pnlHeader = new System.Windows.Forms.Panel();
			this.btnRefresh = new System.Windows.Forms.Button();
			this.lblStatusSummary = new System.Windows.Forms.Label();
			this.lblPageSubtitle = new System.Windows.Forms.Label();
			this.lblPageTitle = new System.Windows.Forms.Label();
			this.pnlContent = new System.Windows.Forms.Panel();
			this.mainTabControl = new System.Windows.Forms.TabControl();
			this.tabCatalog = new System.Windows.Forms.TabPage();
			this.dgvCatalog = new System.Windows.Forms.DataGridView();
			this.pnlCatalogActions = new System.Windows.Forms.Panel();
			this.btnAddToReadingList = new System.Windows.Forms.Button();
			this.cmbQuickReadingList = new System.Windows.Forms.ComboBox();
			this.lblQuickList = new System.Windows.Forms.Label();
			this.btnOpenElectronic = new System.Windows.Forms.Button();
			this.btnReserveResource = new System.Windows.Forms.Button();
			this.lblCatalogDetail = new System.Windows.Forms.Label();
			this.pnlCatalogFilter = new System.Windows.Forms.Panel();
			this.btnCatalogClear = new System.Windows.Forms.Button();
			this.btnCatalogSearch = new System.Windows.Forms.Button();
			this.cmbResourceType = new System.Windows.Forms.ComboBox();
			this.lblTypeFilter = new System.Windows.Forms.Label();
			this.cmbCatalogCategory = new System.Windows.Forms.ComboBox();
			this.lblCategoryFilter = new System.Windows.Forms.Label();
			this.txtCatalogSearch = new System.Windows.Forms.TextBox();
			this.lblSearchKeyword = new System.Windows.Forms.Label();
			this.tabLoans = new System.Windows.Forms.TabPage();
			this.splitLoans = new System.Windows.Forms.SplitContainer();
			this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
			this.lblActiveLoansTitle = new System.Windows.Forms.Label();
			this.dgvLoanHistory = new System.Windows.Forms.DataGridView();
			this.lblLoanHistoryTitle = new System.Windows.Forms.Label();
			this.pnlLoansAction = new System.Windows.Forms.Panel();
			this.lblLoansHint = new System.Windows.Forms.Label();
			this.btnRenewLoan = new System.Windows.Forms.Button();
			this.pnlLoanQuota = new System.Windows.Forms.Panel();
			this.lblLoanRuleSummary = new System.Windows.Forms.Label();
			this.lblLoanRuleTitle = new System.Windows.Forms.Label();
			this.tabReservations = new System.Windows.Forms.TabPage();
			this.dgvReservations = new System.Windows.Forms.DataGridView();
			this.pnlReservationActions = new System.Windows.Forms.Panel();
			this.btnCancelReservation = new System.Windows.Forms.Button();
			this.pnlReservationInfo = new System.Windows.Forms.Panel();
			this.lblReservationHint = new System.Windows.Forms.Label();
			this.tabFines = new System.Windows.Forms.TabPage();
			this.dgvFines = new System.Windows.Forms.DataGridView();
			this.pnlFineSummary = new System.Windows.Forms.Panel();
			this.lblFineNote = new System.Windows.Forms.Label();
			this.lblUnpaidFineTotal = new System.Windows.Forms.Label();
			this.lblUnpaidFineCaption = new System.Windows.Forms.Label();
			this.tabReadingLists = new System.Windows.Forms.TabPage();
			this.splitReadingLists = new System.Windows.Forms.SplitContainer();
			this.dgvReadingLists = new System.Windows.Forms.DataGridView();
			this.pnlNewList = new System.Windows.Forms.Panel();
			this.btnDeleteList = new System.Windows.Forms.Button();
			this.btnCreateList = new System.Windows.Forms.Button();
			this.txtNewListName = new System.Windows.Forms.TextBox();
			this.lblNewList = new System.Windows.Forms.Label();
			this.dgvReadingListItems = new System.Windows.Forms.DataGridView();
			this.pnlListItemsFooter = new System.Windows.Forms.Panel();
			this.btnRemoveListItem = new System.Windows.Forms.Button();
			this.pnlListItemsHeader = new System.Windows.Forms.Panel();
			this.lblSelectedListTitle = new System.Windows.Forms.Label();
			this.tabRequests = new System.Windows.Forms.TabPage();
			this.dgvMyRequests = new System.Windows.Forms.DataGridView();
			this.pnlRequestsFooter = new System.Windows.Forms.Panel();
			this.lblRequestsHint = new System.Windows.Forms.Label();
			this.btnRemoveRequest = new System.Windows.Forms.Button();
			this.pnlNewRequest = new System.Windows.Forms.Panel();
			this.btnSubmitRequest = new System.Windows.Forms.Button();
			this.txtReqJustification = new System.Windows.Forms.TextBox();
			this.lblReqJustification = new System.Windows.Forms.Label();
			this.cmbReqType = new System.Windows.Forms.ComboBox();
			this.lblReqType = new System.Windows.Forms.Label();
			this.txtReqIsbn = new System.Windows.Forms.TextBox();
			this.lblReqIsbn = new System.Windows.Forms.Label();
			this.txtReqPublisher = new System.Windows.Forms.TextBox();
			this.lblReqPublisher = new System.Windows.Forms.Label();
			this.txtReqAuthor = new System.Windows.Forms.TextBox();
			this.lblReqAuthor = new System.Windows.Forms.Label();
			this.txtReqTitle = new System.Windows.Forms.TextBox();
			this.lblReqTitle = new System.Windows.Forms.Label();
			this.lblNewRequestTitle = new System.Windows.Forms.Label();
			this.tabAccount = new System.Windows.Forms.TabPage();
			this.pnlUpdateCredsCard = new System.Windows.Forms.Panel();
			this.btnUpdateAccount = new System.Windows.Forms.Button();
			this.lblPasswordRuleHint = new System.Windows.Forms.Label();
			this.txtNewPasswordConfirm = new System.Windows.Forms.TextBox();
			this.lblNewPasswordConfirm = new System.Windows.Forms.Label();
			this.txtNewPassword = new System.Windows.Forms.TextBox();
			this.lblNewPassword = new System.Windows.Forms.Label();
			this.txtNewPhone = new System.Windows.Forms.TextBox();
			this.lblNewPhone = new System.Windows.Forms.Label();
			this.txtCurrentPassword = new System.Windows.Forms.TextBox();
			this.lblCurrentPassword = new System.Windows.Forms.Label();
			this.lblUpdateCredsTitle = new System.Windows.Forms.Label();
			this.pnlProfileCard = new System.Windows.Forms.Panel();
			this.lblProfileRuleVal = new System.Windows.Forms.Label();
			this.lblProfileRoleVal = new System.Windows.Forms.Label();
			this.lblProfilePhoneVal = new System.Windows.Forms.Label();
			this.lblProfileNoVal = new System.Windows.Forms.Label();
			this.lblProfileEmailVal = new System.Windows.Forms.Label();
			this.lblProfileNameVal = new System.Windows.Forms.Label();
			this.lblProfileCardTitle = new System.Windows.Forms.Label();
			this.pnlSidebar.SuspendLayout();
			this.pnlUserBadge.SuspendLayout();
			this.pnlBrand.SuspendLayout();
			this.pnlHeader.SuspendLayout();
			this.pnlContent.SuspendLayout();
			this.mainTabControl.SuspendLayout();
			this.tabCatalog.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvCatalog)).BeginInit();
			this.pnlCatalogActions.SuspendLayout();
			this.pnlCatalogFilter.SuspendLayout();
			this.tabLoans.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.splitLoans)).BeginInit();
			this.splitLoans.Panel1.SuspendLayout();
			this.splitLoans.Panel2.SuspendLayout();
			this.splitLoans.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvLoanHistory)).BeginInit();
			this.pnlLoansAction.SuspendLayout();
			this.pnlLoanQuota.SuspendLayout();
			this.tabReservations.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
			this.pnlReservationActions.SuspendLayout();
			this.pnlReservationInfo.SuspendLayout();
			this.tabFines.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvFines)).BeginInit();
			this.pnlFineSummary.SuspendLayout();
			this.tabReadingLists.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.splitReadingLists)).BeginInit();
			this.splitReadingLists.Panel1.SuspendLayout();
			this.splitReadingLists.Panel2.SuspendLayout();
			this.splitReadingLists.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvReadingLists)).BeginInit();
			this.pnlNewList.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvReadingListItems)).BeginInit();
			this.pnlListItemsFooter.SuspendLayout();
			this.pnlListItemsHeader.SuspendLayout();
			this.tabRequests.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvMyRequests)).BeginInit();
			this.pnlRequestsFooter.SuspendLayout();
			this.pnlNewRequest.SuspendLayout();
			this.tabAccount.SuspendLayout();
			this.pnlUpdateCredsCard.SuspendLayout();
			this.pnlProfileCard.SuspendLayout();
			this.SuspendLayout();
			// 
			// pnlSidebar
			// 
			this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
			this.pnlSidebar.Controls.Add(this.btnLogout);
			this.pnlSidebar.Controls.Add(this.btnNavAccount);
			this.pnlSidebar.Controls.Add(this.btnNavRequests);
			this.pnlSidebar.Controls.Add(this.btnNavReadingLists);
			this.pnlSidebar.Controls.Add(this.btnNavFines);
			this.pnlSidebar.Controls.Add(this.btnNavReservations);
			this.pnlSidebar.Controls.Add(this.btnNavLoans);
			this.pnlSidebar.Controls.Add(this.btnNavCatalog);
			this.pnlSidebar.Controls.Add(this.pnlUserBadge);
			this.pnlSidebar.Controls.Add(this.pnlBrand);
			this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
			this.pnlSidebar.Name = "pnlSidebar";
			this.pnlSidebar.Size = new System.Drawing.Size(225, 720);
			this.pnlSidebar.TabIndex = 0;
			// 
			// btnLogout
			// 
			this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnLogout.Location = new System.Drawing.Point(0, 674);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(225, 46);
			this.btnLogout.TabIndex = 9;
			this.btnLogout.Text = "  Çıkış Yap";
			this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
			// 
			// btnNavAccount
			// 
			this.btnNavAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavAccount.Location = new System.Drawing.Point(0, 410);
			this.btnNavAccount.Name = "btnNavAccount";
			this.btnNavAccount.Size = new System.Drawing.Size(225, 44);
			this.btnNavAccount.TabIndex = 8;
			this.btnNavAccount.Tag = 6;
			this.btnNavAccount.Text = "  Hesabım";
			this.btnNavAccount.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavRequests
			// 
			this.btnNavRequests.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavRequests.Location = new System.Drawing.Point(0, 366);
			this.btnNavRequests.Name = "btnNavRequests";
			this.btnNavRequests.Size = new System.Drawing.Size(225, 44);
			this.btnNavRequests.TabIndex = 7;
			this.btnNavRequests.Tag = 5;
			this.btnNavRequests.Text = "  Kaynak Talebi";
			this.btnNavRequests.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavReadingLists
			// 
			this.btnNavReadingLists.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavReadingLists.Location = new System.Drawing.Point(0, 322);
			this.btnNavReadingLists.Name = "btnNavReadingLists";
			this.btnNavReadingLists.Size = new System.Drawing.Size(225, 44);
			this.btnNavReadingLists.TabIndex = 6;
			this.btnNavReadingLists.Tag = 4;
			this.btnNavReadingLists.Text = "  Okuma Listelerim";
			this.btnNavReadingLists.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavFines
			// 
			this.btnNavFines.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavFines.Location = new System.Drawing.Point(0, 278);
			this.btnNavFines.Name = "btnNavFines";
			this.btnNavFines.Size = new System.Drawing.Size(225, 44);
			this.btnNavFines.TabIndex = 5;
			this.btnNavFines.Tag = 3;
			this.btnNavFines.Text = "  Cezalarım";
			this.btnNavFines.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavReservations
			// 
			this.btnNavReservations.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavReservations.Location = new System.Drawing.Point(0, 234);
			this.btnNavReservations.Name = "btnNavReservations";
			this.btnNavReservations.Size = new System.Drawing.Size(225, 44);
			this.btnNavReservations.TabIndex = 4;
			this.btnNavReservations.Tag = 2;
			this.btnNavReservations.Text = "  Rezervasyonlarım";
			this.btnNavReservations.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavLoans
			// 
			this.btnNavLoans.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavLoans.Location = new System.Drawing.Point(0, 190);
			this.btnNavLoans.Name = "btnNavLoans";
			this.btnNavLoans.Size = new System.Drawing.Size(225, 44);
			this.btnNavLoans.TabIndex = 3;
			this.btnNavLoans.Tag = 1;
			this.btnNavLoans.Text = "  Ödünç İşlemlerim";
			this.btnNavLoans.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavCatalog
			// 
			this.btnNavCatalog.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavCatalog.Location = new System.Drawing.Point(0, 146);
			this.btnNavCatalog.Name = "btnNavCatalog";
			this.btnNavCatalog.Size = new System.Drawing.Size(225, 44);
			this.btnNavCatalog.TabIndex = 2;
			this.btnNavCatalog.Tag = 0;
			this.btnNavCatalog.Text = "  Katalog Arama";
			this.btnNavCatalog.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// pnlUserBadge
			// 
			this.pnlUserBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
			this.pnlUserBadge.Controls.Add(this.lblUserRole);
			this.pnlUserBadge.Controls.Add(this.lblUserName);
			this.pnlUserBadge.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlUserBadge.Location = new System.Drawing.Point(0, 66);
			this.pnlUserBadge.Name = "pnlUserBadge";
			this.pnlUserBadge.Size = new System.Drawing.Size(225, 80);
			this.pnlUserBadge.TabIndex = 1;
			// 
			// lblUserRole
			// 
			this.lblUserRole.AutoSize = true;
			this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
			this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(199)))), ((int)(((byte)(178)))));
			this.lblUserRole.Location = new System.Drawing.Point(16, 42);
			this.lblUserRole.MaximumSize = new System.Drawing.Size(193, 0);
			this.lblUserRole.Name = "lblUserRole";
			this.lblUserRole.Size = new System.Drawing.Size(80, 15);
			this.lblUserRole.TabIndex = 1;
			this.lblUserRole.Text = "Üye Hesabı";
			// 
			// lblUserName
			// 
			this.lblUserName.AutoSize = true;
			this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.lblUserName.Location = new System.Drawing.Point(16, 16);
			this.lblUserName.MaximumSize = new System.Drawing.Size(193, 24);
			this.lblUserName.Name = "lblUserName";
			this.lblUserName.Size = new System.Drawing.Size(96, 19);
			this.lblUserName.TabIndex = 0;
			this.lblUserName.Text = "Kullanıcı Adı";
			// 
			// pnlBrand
			// 
			this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
			this.pnlBrand.Controls.Add(this.lblBrandSub);
			this.pnlBrand.Controls.Add(this.lblBrandTitle);
			this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlBrand.Location = new System.Drawing.Point(0, 0);
			this.pnlBrand.Name = "pnlBrand";
			this.pnlBrand.Size = new System.Drawing.Size(225, 66);
			this.pnlBrand.TabIndex = 0;
			// 
			// lblBrandSub
			// 
			this.lblBrandSub.AutoSize = true;
			this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
			this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(199)))), ((int)(((byte)(178)))));
			this.lblBrandSub.Location = new System.Drawing.Point(16, 38);
			this.lblBrandSub.Name = "lblBrandSub";
			this.lblBrandSub.Size = new System.Drawing.Size(124, 15);
			this.lblBrandSub.TabIndex = 1;
			this.lblBrandSub.Text = "Okuyucu Portalı";
			// 
			// lblBrandTitle
			// 
			this.lblBrandTitle.AutoSize = true;
			this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.lblBrandTitle.Location = new System.Drawing.Point(15, 14);
			this.lblBrandTitle.Name = "lblBrandTitle";
			this.lblBrandTitle.Size = new System.Drawing.Size(178, 20);
			this.lblBrandTitle.TabIndex = 0;
			this.lblBrandTitle.Text = "Kütüphane Otomasyonu";
			// 
			// pnlHeader
			// 
			this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlHeader.Controls.Add(this.btnRefresh);
			this.pnlHeader.Controls.Add(this.lblStatusSummary);
			this.pnlHeader.Controls.Add(this.lblPageSubtitle);
			this.pnlHeader.Controls.Add(this.lblPageTitle);
			this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new System.Drawing.Point(225, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new System.Drawing.Size(935, 62);
			this.pnlHeader.TabIndex = 1;
			// 
			// btnRefresh
			// 
			this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnRefresh.Location = new System.Drawing.Point(825, 14);
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.Size = new System.Drawing.Size(92, 32);
			this.btnRefresh.TabIndex = 3;
			this.btnRefresh.Text = "Yenile";
			this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
			// 
			// lblStatusSummary
			// 
			this.lblStatusSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblStatusSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.lblStatusSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(30)))), ((int)(((byte)(22)))));
			this.lblStatusSummary.Location = new System.Drawing.Point(445, 20);
			this.lblStatusSummary.Name = "lblStatusSummary";
			this.lblStatusSummary.Size = new System.Drawing.Size(366, 22);
			this.lblStatusSummary.TabIndex = 2;
			this.lblStatusSummary.Text = "Aktif Ödünç: 0  |  Ödenmemiş Ceza: 0,00 TL";
			this.lblStatusSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// lblPageSubtitle
			// 
			this.lblPageSubtitle.AutoSize = true;
			this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
			this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(91)))), ((int)(((byte)(79)))));
			this.lblPageSubtitle.Location = new System.Drawing.Point(18, 37);
			this.lblPageSubtitle.Name = "lblPageSubtitle";
			this.lblPageSubtitle.Size = new System.Drawing.Size(260, 15);
			this.lblPageSubtitle.TabIndex = 1;
			this.lblPageSubtitle.Text = "Kütüphane kaynaklarını arayın ve durumunu görün";
			// 
			// lblPageTitle
			// 
			this.lblPageTitle.AutoSize = true;
			this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
			this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(30)))), ((int)(((byte)(22)))));
			this.lblPageTitle.Location = new System.Drawing.Point(16, 10);
			this.lblPageTitle.Name = "lblPageTitle";
			this.lblPageTitle.Size = new System.Drawing.Size(158, 25);
			this.lblPageTitle.TabIndex = 0;
			this.lblPageTitle.Text = "Katalog Arama";
			// 
			// pnlContent
			// 
			this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.pnlContent.Controls.Add(this.mainTabControl);
			this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlContent.Location = new System.Drawing.Point(225, 62);
			this.pnlContent.Name = "pnlContent";
			this.pnlContent.Padding = new System.Windows.Forms.Padding(16);
			this.pnlContent.Size = new System.Drawing.Size(935, 658);
			this.pnlContent.TabIndex = 2;
			// 
			// mainTabControl
			// 
			this.mainTabControl.Controls.Add(this.tabCatalog);
			this.mainTabControl.Controls.Add(this.tabLoans);
			this.mainTabControl.Controls.Add(this.tabReservations);
			this.mainTabControl.Controls.Add(this.tabFines);
			this.mainTabControl.Controls.Add(this.tabReadingLists);
			this.mainTabControl.Controls.Add(this.tabRequests);
			this.mainTabControl.Controls.Add(this.tabAccount);
			this.mainTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this.mainTabControl.Location = new System.Drawing.Point(16, 16);
			this.mainTabControl.Name = "mainTabControl";
			this.mainTabControl.SelectedIndex = 0;
			this.mainTabControl.Size = new System.Drawing.Size(903, 626);
			this.mainTabControl.TabIndex = 0;
			// 
			// tabCatalog
			// 
			this.tabCatalog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabCatalog.Controls.Add(this.dgvCatalog);
			this.tabCatalog.Controls.Add(this.pnlCatalogActions);
			this.tabCatalog.Controls.Add(this.pnlCatalogFilter);
			this.tabCatalog.Location = new System.Drawing.Point(4, 22);
			this.tabCatalog.Name = "tabCatalog";
			this.tabCatalog.Size = new System.Drawing.Size(895, 600);
			this.tabCatalog.TabIndex = 0;
			this.tabCatalog.Text = "Katalog Arama";
			// 
			// dgvCatalog
			// 
			this.dgvCatalog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvCatalog.Location = new System.Drawing.Point(0, 78);
			this.dgvCatalog.Name = "dgvCatalog";
			this.dgvCatalog.Size = new System.Drawing.Size(895, 412);
			this.dgvCatalog.TabIndex = 1;
			this.dgvCatalog.SelectionChanged += new System.EventHandler(this.dgvCatalog_SelectionChanged);
			// 
			// pnlCatalogActions
			// 
			this.pnlCatalogActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlCatalogActions.Controls.Add(this.btnAddToReadingList);
			this.pnlCatalogActions.Controls.Add(this.cmbQuickReadingList);
			this.pnlCatalogActions.Controls.Add(this.lblQuickList);
			this.pnlCatalogActions.Controls.Add(this.btnOpenElectronic);
			this.pnlCatalogActions.Controls.Add(this.btnReserveResource);
			this.pnlCatalogActions.Controls.Add(this.lblCatalogDetail);
			this.pnlCatalogActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlCatalogActions.Location = new System.Drawing.Point(0, 490);
			this.pnlCatalogActions.Name = "pnlCatalogActions";
			this.pnlCatalogActions.Size = new System.Drawing.Size(895, 110);
			this.pnlCatalogActions.TabIndex = 2;
			// 
			// btnAddToReadingList
			// 
			this.btnAddToReadingList.Location = new System.Drawing.Point(688, 62);
			this.btnAddToReadingList.Name = "btnAddToReadingList";
			this.btnAddToReadingList.Size = new System.Drawing.Size(145, 34);
			this.btnAddToReadingList.TabIndex = 5;
			this.btnAddToReadingList.Text = "Listeye Ekle";
			this.btnAddToReadingList.Click += new System.EventHandler(this.btnAddToReadingList_Click);
			// 
			// cmbQuickReadingList
			// 
			this.cmbQuickReadingList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbQuickReadingList.FormattingEnabled = true;
			this.cmbQuickReadingList.Location = new System.Drawing.Point(476, 67);
			this.cmbQuickReadingList.Name = "cmbQuickReadingList";
			this.cmbQuickReadingList.Size = new System.Drawing.Size(202, 21);
			this.cmbQuickReadingList.TabIndex = 4;
			// 
			// lblQuickList
			// 
			this.lblQuickList.AutoSize = true;
			this.lblQuickList.Location = new System.Drawing.Point(378, 70);
			this.lblQuickList.Name = "lblQuickList";
			this.lblQuickList.Size = new System.Drawing.Size(88, 13);
			this.lblQuickList.TabIndex = 3;
			this.lblQuickList.Text = "Okuma Listesi:";
			// 
			// btnOpenElectronic
			// 
			this.btnOpenElectronic.Location = new System.Drawing.Point(186, 62);
			this.btnOpenElectronic.Name = "btnOpenElectronic";
			this.btnOpenElectronic.Size = new System.Drawing.Size(160, 34);
			this.btnOpenElectronic.TabIndex = 2;
			this.btnOpenElectronic.Text = "E-Kaynağı Aç";
			this.btnOpenElectronic.Click += new System.EventHandler(this.btnOpenElectronic_Click);
			// 
			// btnReserveResource
			// 
			this.btnReserveResource.Location = new System.Drawing.Point(14, 62);
			this.btnReserveResource.Name = "btnReserveResource";
			this.btnReserveResource.Size = new System.Drawing.Size(160, 34);
			this.btnReserveResource.TabIndex = 1;
			this.btnReserveResource.Text = "Rezervasyon Yap";
			this.btnReserveResource.Click += new System.EventHandler(this.btnReserveResource_Click);
			// 
			// lblCatalogDetail
			// 
			this.lblCatalogDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lblCatalogDetail.Location = new System.Drawing.Point(14, 12);
			this.lblCatalogDetail.Name = "lblCatalogDetail";
			this.lblCatalogDetail.Size = new System.Drawing.Size(866, 40);
			this.lblCatalogDetail.TabIndex = 0;
			this.lblCatalogDetail.Text = "Detayları görmek için listeden bir kaynak seçiniz.";
			// 
			// pnlCatalogFilter
			// 
			this.pnlCatalogFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlCatalogFilter.Controls.Add(this.btnCatalogClear);
			this.pnlCatalogFilter.Controls.Add(this.btnCatalogSearch);
			this.pnlCatalogFilter.Controls.Add(this.cmbResourceType);
			this.pnlCatalogFilter.Controls.Add(this.lblTypeFilter);
			this.pnlCatalogFilter.Controls.Add(this.cmbCatalogCategory);
			this.pnlCatalogFilter.Controls.Add(this.lblCategoryFilter);
			this.pnlCatalogFilter.Controls.Add(this.txtCatalogSearch);
			this.pnlCatalogFilter.Controls.Add(this.lblSearchKeyword);
			this.pnlCatalogFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlCatalogFilter.Location = new System.Drawing.Point(0, 0);
			this.pnlCatalogFilter.Name = "pnlCatalogFilter";
			this.pnlCatalogFilter.Size = new System.Drawing.Size(895, 78);
			this.pnlCatalogFilter.TabIndex = 0;
			// 
			// btnCatalogClear
			// 
			this.btnCatalogClear.Location = new System.Drawing.Point(776, 32);
			this.btnCatalogClear.Name = "btnCatalogClear";
			this.btnCatalogClear.Size = new System.Drawing.Size(96, 32);
			this.btnCatalogClear.TabIndex = 7;
			this.btnCatalogClear.Text = "Temizle";
			this.btnCatalogClear.Click += new System.EventHandler(this.btnCatalogClear_Click);
			// 
			// btnCatalogSearch
			// 
			this.btnCatalogSearch.Location = new System.Drawing.Point(670, 32);
			this.btnCatalogSearch.Name = "btnCatalogSearch";
			this.btnCatalogSearch.Size = new System.Drawing.Size(96, 32);
			this.btnCatalogSearch.TabIndex = 6;
			this.btnCatalogSearch.Text = "Ara";
			this.btnCatalogSearch.Click += new System.EventHandler(this.btnCatalogSearch_Click);
			// 
			// cmbResourceType
			// 
			this.cmbResourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbResourceType.FormattingEnabled = true;
			this.cmbResourceType.Location = new System.Drawing.Point(518, 36);
			this.cmbResourceType.Name = "cmbResourceType";
			this.cmbResourceType.Size = new System.Drawing.Size(136, 21);
			this.cmbResourceType.TabIndex = 5;
			this.cmbResourceType.SelectedIndexChanged += new System.EventHandler(this.CatalogFilter_Changed);
			// 
			// lblTypeFilter
			// 
			this.lblTypeFilter.AutoSize = true;
			this.lblTypeFilter.Location = new System.Drawing.Point(515, 14);
			this.lblTypeFilter.Name = "lblTypeFilter";
			this.lblTypeFilter.Size = new System.Drawing.Size(67, 13);
			this.lblTypeFilter.TabIndex = 4;
			this.lblTypeFilter.Text = "Kaynak Türü";
			// 
			// cmbCatalogCategory
			// 
			this.cmbCatalogCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCatalogCategory.FormattingEnabled = true;
			this.cmbCatalogCategory.Location = new System.Drawing.Point(314, 36);
			this.cmbCatalogCategory.Name = "cmbCatalogCategory";
			this.cmbCatalogCategory.Size = new System.Drawing.Size(190, 21);
			this.cmbCatalogCategory.TabIndex = 3;
			this.cmbCatalogCategory.SelectedIndexChanged += new System.EventHandler(this.CatalogFilter_Changed);
			// 
			// lblCategoryFilter
			// 
			this.lblCategoryFilter.AutoSize = true;
			this.lblCategoryFilter.Location = new System.Drawing.Point(311, 14);
			this.lblCategoryFilter.Name = "lblCategoryFilter";
			this.lblCategoryFilter.Size = new System.Drawing.Size(49, 13);
			this.lblCategoryFilter.TabIndex = 2;
			this.lblCategoryFilter.Text = "Kategori";
			// 
			// txtCatalogSearch
			// 
			this.txtCatalogSearch.Location = new System.Drawing.Point(14, 36);
			this.txtCatalogSearch.Name = "txtCatalogSearch";
			this.txtCatalogSearch.Size = new System.Drawing.Size(284, 20);
			this.txtCatalogSearch.TabIndex = 1;
			this.txtCatalogSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCatalogSearch_KeyDown);
			// 
			// lblSearchKeyword
			// 
			this.lblSearchKeyword.AutoSize = true;
			this.lblSearchKeyword.Location = new System.Drawing.Point(11, 14);
			this.lblSearchKeyword.Name = "lblSearchKeyword";
			this.lblSearchKeyword.Size = new System.Drawing.Size(218, 13);
			this.lblSearchKeyword.TabIndex = 0;
			this.lblSearchKeyword.Text = "Arama (Başlık / Yazar / ISBN / Barkod)";
			// 
			// tabLoans
			// 
			this.tabLoans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabLoans.Controls.Add(this.splitLoans);
			this.tabLoans.Controls.Add(this.pnlLoansAction);
			this.tabLoans.Controls.Add(this.pnlLoanQuota);
			this.tabLoans.Location = new System.Drawing.Point(4, 22);
			this.tabLoans.Name = "tabLoans";
			this.tabLoans.Size = new System.Drawing.Size(895, 600);
			this.tabLoans.TabIndex = 1;
			this.tabLoans.Text = "Ödünç İşlemlerim";
			// 
			// splitLoans
			// 
			this.splitLoans.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitLoans.Location = new System.Drawing.Point(0, 66);
			this.splitLoans.Name = "splitLoans";
			this.splitLoans.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// splitLoans.Panel1
			// 
			this.splitLoans.Panel1.Controls.Add(this.dgvActiveLoans);
			this.splitLoans.Panel1.Controls.Add(this.lblActiveLoansTitle);
			// 
			// splitLoans.Panel2
			// 
			this.splitLoans.Panel2.Controls.Add(this.dgvLoanHistory);
			this.splitLoans.Panel2.Controls.Add(this.lblLoanHistoryTitle);
			this.splitLoans.Size = new System.Drawing.Size(895, 476);
			this.splitLoans.SplitterDistance = 248;
			this.splitLoans.TabIndex = 1;
			// 
			// dgvActiveLoans
			// 
			this.dgvActiveLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvActiveLoans.Location = new System.Drawing.Point(0, 28);
			this.dgvActiveLoans.Name = "dgvActiveLoans";
			this.dgvActiveLoans.Size = new System.Drawing.Size(895, 220);
			this.dgvActiveLoans.TabIndex = 1;
			// 
			// lblActiveLoansTitle
			// 
			this.lblActiveLoansTitle.Dock = System.Windows.Forms.DockStyle.Top;
			this.lblActiveLoansTitle.Location = new System.Drawing.Point(0, 0);
			this.lblActiveLoansTitle.Name = "lblActiveLoansTitle";
			this.lblActiveLoansTitle.Size = new System.Drawing.Size(895, 28);
			this.lblActiveLoansTitle.TabIndex = 0;
			this.lblActiveLoansTitle.Text = "Aktif Ödünç Aldığım Yayınlar";
			this.lblActiveLoansTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// dgvLoanHistory
			// 
			this.dgvLoanHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvLoanHistory.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvLoanHistory.Location = new System.Drawing.Point(0, 28);
			this.dgvLoanHistory.Name = "dgvLoanHistory";
			this.dgvLoanHistory.Size = new System.Drawing.Size(895, 196);
			this.dgvLoanHistory.TabIndex = 1;
			// 
			// lblLoanHistoryTitle
			// 
			this.lblLoanHistoryTitle.Dock = System.Windows.Forms.DockStyle.Top;
			this.lblLoanHistoryTitle.Location = new System.Drawing.Point(0, 0);
			this.lblLoanHistoryTitle.Name = "lblLoanHistoryTitle";
			this.lblLoanHistoryTitle.Size = new System.Drawing.Size(895, 28);
			this.lblLoanHistoryTitle.TabIndex = 0;
			this.lblLoanHistoryTitle.Text = "İade Geçmişim";
			this.lblLoanHistoryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// pnlLoansAction
			// 
			this.pnlLoansAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlLoansAction.Controls.Add(this.lblLoansHint);
			this.pnlLoansAction.Controls.Add(this.btnRenewLoan);
			this.pnlLoansAction.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlLoansAction.Location = new System.Drawing.Point(0, 542);
			this.pnlLoansAction.Name = "pnlLoansAction";
			this.pnlLoansAction.Size = new System.Drawing.Size(895, 58);
			this.pnlLoansAction.TabIndex = 2;
			// 
			// lblLoansHint
			// 
			this.lblLoansHint.AutoSize = true;
			this.lblLoansHint.Location = new System.Drawing.Point(222, 22);
			this.lblLoansHint.Name = "lblLoansHint";
			this.lblLoansHint.Size = new System.Drawing.Size(420, 13);
			this.lblLoansHint.TabIndex = 1;
			this.lblLoansHint.Text = "Süresi geçmemiş, uzatma hakkı kalan ve rezerve edilmemiş yayınlar uzatılabilir.";
			// 
			// btnRenewLoan
			// 
			this.btnRenewLoan.Location = new System.Drawing.Point(14, 12);
			this.btnRenewLoan.Name = "btnRenewLoan";
			this.btnRenewLoan.Size = new System.Drawing.Size(194, 34);
			this.btnRenewLoan.TabIndex = 0;
			this.btnRenewLoan.Text = "Seçili Ödüncün Süresini Uzat";
			this.btnRenewLoan.Click += new System.EventHandler(this.btnRenewLoan_Click);
			// 
			// pnlLoanQuota
			// 
			this.pnlLoanQuota.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlLoanQuota.Controls.Add(this.lblLoanRuleSummary);
			this.pnlLoanQuota.Controls.Add(this.lblLoanRuleTitle);
			this.pnlLoanQuota.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlLoanQuota.Location = new System.Drawing.Point(0, 0);
			this.pnlLoanQuota.Name = "pnlLoanQuota";
			this.pnlLoanQuota.Size = new System.Drawing.Size(895, 66);
			this.pnlLoanQuota.TabIndex = 0;
			// 
			// lblLoanRuleSummary
			// 
			this.lblLoanRuleSummary.AutoSize = true;
			this.lblLoanRuleSummary.Location = new System.Drawing.Point(14, 36);
			this.lblLoanRuleSummary.Name = "lblLoanRuleSummary";
			this.lblLoanRuleSummary.Size = new System.Drawing.Size(180, 13);
			this.lblLoanRuleSummary.TabIndex = 1;
			this.lblLoanRuleSummary.Text = "Üyelik kuralı bilgileri yükleniyor...";
			// 
			// lblLoanRuleTitle
			// 
			this.lblLoanRuleTitle.AutoSize = true;
			this.lblLoanRuleTitle.Location = new System.Drawing.Point(14, 10);
			this.lblLoanRuleTitle.Name = "lblLoanRuleTitle";
			this.lblLoanRuleTitle.Size = new System.Drawing.Size(145, 13);
			this.lblLoanRuleTitle.TabIndex = 0;
			this.lblLoanRuleTitle.Text = "Üyelik Ödünç Limitlerim";
			// 
			// tabReservations
			// 
			this.tabReservations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabReservations.Controls.Add(this.dgvReservations);
			this.tabReservations.Controls.Add(this.pnlReservationActions);
			this.tabReservations.Controls.Add(this.pnlReservationInfo);
			this.tabReservations.Location = new System.Drawing.Point(4, 22);
			this.tabReservations.Name = "tabReservations";
			this.tabReservations.Size = new System.Drawing.Size(895, 600);
			this.tabReservations.TabIndex = 2;
			this.tabReservations.Text = "Rezervasyonlarım";
			// 
			// dgvReservations
			// 
			this.dgvReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvReservations.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvReservations.Location = new System.Drawing.Point(0, 52);
			this.dgvReservations.Name = "dgvReservations";
			this.dgvReservations.Size = new System.Drawing.Size(895, 490);
			this.dgvReservations.TabIndex = 1;
			// 
			// pnlReservationActions
			// 
			this.pnlReservationActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlReservationActions.Controls.Add(this.btnCancelReservation);
			this.pnlReservationActions.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlReservationActions.Location = new System.Drawing.Point(0, 542);
			this.pnlReservationActions.Name = "pnlReservationActions";
			this.pnlReservationActions.Size = new System.Drawing.Size(895, 58);
			this.pnlReservationActions.TabIndex = 2;
			// 
			// btnCancelReservation
			// 
			this.btnCancelReservation.Location = new System.Drawing.Point(14, 12);
			this.btnCancelReservation.Name = "btnCancelReservation";
			this.btnCancelReservation.Size = new System.Drawing.Size(210, 34);
			this.btnCancelReservation.TabIndex = 0;
			this.btnCancelReservation.Text = "Seçili Rezervasyonu İptal Et";
			this.btnCancelReservation.Click += new System.EventHandler(this.btnCancelReservation_Click);
			// 
			// pnlReservationInfo
			// 
			this.pnlReservationInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlReservationInfo.Controls.Add(this.lblReservationHint);
			this.pnlReservationInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlReservationInfo.Location = new System.Drawing.Point(0, 0);
			this.pnlReservationInfo.Name = "pnlReservationInfo";
			this.pnlReservationInfo.Size = new System.Drawing.Size(895, 52);
			this.pnlReservationInfo.TabIndex = 0;
			// 
			// lblReservationHint
			// 
			this.lblReservationHint.AutoSize = true;
			this.lblReservationHint.Location = new System.Drawing.Point(14, 18);
			this.lblReservationHint.Name = "lblReservationHint";
			this.lblReservationHint.Size = new System.Drawing.Size(555, 13);
			this.lblReservationHint.TabIndex = 0;
			this.lblReservationHint.Text = "İade edilen kaynak sıradaki rezervasyon sahibine ayrılır (Hazır) ve 2 gün içinde bankodan teslim alınmalıdır.";
			// 
			// tabFines
			// 
			this.tabFines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabFines.Controls.Add(this.dgvFines);
			this.tabFines.Controls.Add(this.pnlFineSummary);
			this.tabFines.Location = new System.Drawing.Point(4, 22);
			this.tabFines.Name = "tabFines";
			this.tabFines.Size = new System.Drawing.Size(895, 600);
			this.tabFines.TabIndex = 3;
			this.tabFines.Text = "Cezalarım";
			// 
			// dgvFines
			// 
			this.dgvFines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvFines.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvFines.Location = new System.Drawing.Point(0, 74);
			this.dgvFines.Name = "dgvFines";
			this.dgvFines.Size = new System.Drawing.Size(895, 526);
			this.dgvFines.TabIndex = 1;
			// 
			// pnlFineSummary
			// 
			this.pnlFineSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlFineSummary.Controls.Add(this.lblFineNote);
			this.pnlFineSummary.Controls.Add(this.lblUnpaidFineTotal);
			this.pnlFineSummary.Controls.Add(this.lblUnpaidFineCaption);
			this.pnlFineSummary.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlFineSummary.Location = new System.Drawing.Point(0, 0);
			this.pnlFineSummary.Name = "pnlFineSummary";
			this.pnlFineSummary.Size = new System.Drawing.Size(895, 74);
			this.pnlFineSummary.TabIndex = 0;
			// 
			// lblFineNote
			// 
			this.lblFineNote.AutoSize = true;
			this.lblFineNote.Location = new System.Drawing.Point(312, 28);
			this.lblFineNote.Name = "lblFineNote";
			this.lblFineNote.Size = new System.Drawing.Size(435, 13);
			this.lblFineNote.TabIndex = 2;
			this.lblFineNote.Text = "Gecikme, hasar ve kayıp cezaları aşağıda listelenir. Ödeme işlemleri bankodan yapılır.";
			// 
			// lblUnpaidFineTotal
			// 
			this.lblUnpaidFineTotal.AutoSize = true;
			this.lblUnpaidFineTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
			this.lblUnpaidFineTotal.Location = new System.Drawing.Point(14, 36);
			this.lblUnpaidFineTotal.Name = "lblUnpaidFineTotal";
			this.lblUnpaidFineTotal.Size = new System.Drawing.Size(70, 25);
			this.lblUnpaidFineTotal.TabIndex = 1;
			this.lblUnpaidFineTotal.Text = "0,00 TL";
			// 
			// lblUnpaidFineCaption
			// 
			this.lblUnpaidFineCaption.AutoSize = true;
			this.lblUnpaidFineCaption.Location = new System.Drawing.Point(14, 12);
			this.lblUnpaidFineCaption.Name = "lblUnpaidFineCaption";
			this.lblUnpaidFineCaption.Size = new System.Drawing.Size(175, 13);
			this.lblUnpaidFineCaption.TabIndex = 0;
			this.lblUnpaidFineCaption.Text = "Ödenmemiş Toplam Ceza Tutarı";
			// 
			// tabReadingLists
			// 
			this.tabReadingLists.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabReadingLists.Controls.Add(this.splitReadingLists);
			this.tabReadingLists.Location = new System.Drawing.Point(4, 22);
			this.tabReadingLists.Name = "tabReadingLists";
			this.tabReadingLists.Size = new System.Drawing.Size(895, 600);
			this.tabReadingLists.TabIndex = 4;
			this.tabReadingLists.Text = "Okuma Listelerim";
			// 
			// splitReadingLists
			// 
			this.splitReadingLists.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitReadingLists.Location = new System.Drawing.Point(0, 0);
			this.splitReadingLists.Name = "splitReadingLists";
			// 
			// splitReadingLists.Panel1
			// 
			this.splitReadingLists.Panel1.Controls.Add(this.dgvReadingLists);
			this.splitReadingLists.Panel1.Controls.Add(this.pnlNewList);
			// 
			// splitReadingLists.Panel2
			// 
			this.splitReadingLists.Panel2.Controls.Add(this.dgvReadingListItems);
			this.splitReadingLists.Panel2.Controls.Add(this.pnlListItemsFooter);
			this.splitReadingLists.Panel2.Controls.Add(this.pnlListItemsHeader);
			this.splitReadingLists.Size = new System.Drawing.Size(895, 600);
			this.splitReadingLists.SplitterDistance = 305;
			this.splitReadingLists.TabIndex = 0;
			// 
			// dgvReadingLists
			// 
			this.dgvReadingLists.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvReadingLists.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvReadingLists.Location = new System.Drawing.Point(0, 102);
			this.dgvReadingLists.Name = "dgvReadingLists";
			this.dgvReadingLists.Size = new System.Drawing.Size(305, 498);
			this.dgvReadingLists.TabIndex = 1;
			this.dgvReadingLists.SelectionChanged += new System.EventHandler(this.dgvReadingLists_SelectionChanged);
			// 
			// pnlNewList
			// 
			this.pnlNewList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlNewList.Controls.Add(this.btnDeleteList);
			this.pnlNewList.Controls.Add(this.btnCreateList);
			this.pnlNewList.Controls.Add(this.txtNewListName);
			this.pnlNewList.Controls.Add(this.lblNewList);
			this.pnlNewList.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlNewList.Location = new System.Drawing.Point(0, 0);
			this.pnlNewList.Name = "pnlNewList";
			this.pnlNewList.Size = new System.Drawing.Size(305, 102);
			this.pnlNewList.TabIndex = 0;
			// 
			// btnDeleteList
			// 
			this.btnDeleteList.Location = new System.Drawing.Point(162, 60);
			this.btnDeleteList.Name = "btnDeleteList";
			this.btnDeleteList.Size = new System.Drawing.Size(130, 32);
			this.btnDeleteList.TabIndex = 3;
			this.btnDeleteList.Text = "Listeyi Sil";
			this.btnDeleteList.Click += new System.EventHandler(this.btnDeleteList_Click);
			// 
			// btnCreateList
			// 
			this.btnCreateList.Location = new System.Drawing.Point(12, 60);
			this.btnCreateList.Name = "btnCreateList";
			this.btnCreateList.Size = new System.Drawing.Size(140, 32);
			this.btnCreateList.TabIndex = 2;
			this.btnCreateList.Text = "Liste Oluştur";
			this.btnCreateList.Click += new System.EventHandler(this.btnCreateList_Click);
			// 
			// txtNewListName
			// 
			this.txtNewListName.Location = new System.Drawing.Point(12, 32);
			this.txtNewListName.Name = "txtNewListName";
			this.txtNewListName.Size = new System.Drawing.Size(280, 20);
			this.txtNewListName.TabIndex = 1;
			// 
			// lblNewList
			// 
			this.lblNewList.AutoSize = true;
			this.lblNewList.Location = new System.Drawing.Point(12, 12);
			this.lblNewList.Name = "lblNewList";
			this.lblNewList.Size = new System.Drawing.Size(115, 13);
			this.lblNewList.TabIndex = 0;
			this.lblNewList.Text = "Yeni Okuma Listesi Adı";
			// 
			// dgvReadingListItems
			// 
			this.dgvReadingListItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvReadingListItems.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvReadingListItems.Location = new System.Drawing.Point(0, 44);
			this.dgvReadingListItems.Name = "dgvReadingListItems";
			this.dgvReadingListItems.Size = new System.Drawing.Size(586, 500);
			this.dgvReadingListItems.TabIndex = 1;
			// 
			// pnlListItemsFooter
			// 
			this.pnlListItemsFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlListItemsFooter.Controls.Add(this.btnRemoveListItem);
			this.pnlListItemsFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlListItemsFooter.Location = new System.Drawing.Point(0, 544);
			this.pnlListItemsFooter.Name = "pnlListItemsFooter";
			this.pnlListItemsFooter.Size = new System.Drawing.Size(586, 56);
			this.pnlListItemsFooter.TabIndex = 2;
			// 
			// btnRemoveListItem
			// 
			this.btnRemoveListItem.Location = new System.Drawing.Point(12, 11);
			this.btnRemoveListItem.Name = "btnRemoveListItem";
			this.btnRemoveListItem.Size = new System.Drawing.Size(200, 34);
			this.btnRemoveListItem.TabIndex = 0;
			this.btnRemoveListItem.Text = "Seçili Kaynağı Listeden Çıkar";
			this.btnRemoveListItem.Click += new System.EventHandler(this.btnRemoveListItem_Click);
			// 
			// pnlListItemsHeader
			// 
			this.pnlListItemsHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlListItemsHeader.Controls.Add(this.lblSelectedListTitle);
			this.pnlListItemsHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlListItemsHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlListItemsHeader.Name = "pnlListItemsHeader";
			this.pnlListItemsHeader.Size = new System.Drawing.Size(586, 44);
			this.pnlListItemsHeader.TabIndex = 0;
			// 
			// lblSelectedListTitle
			// 
			this.lblSelectedListTitle.AutoSize = true;
			this.lblSelectedListTitle.Location = new System.Drawing.Point(12, 13);
			this.lblSelectedListTitle.Name = "lblSelectedListTitle";
			this.lblSelectedListTitle.Size = new System.Drawing.Size(115, 13);
			this.lblSelectedListTitle.TabIndex = 0;
			this.lblSelectedListTitle.Text = "Seçili Liste İçeriği";
			// 
			// tabRequests
			// 
			this.tabRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabRequests.Controls.Add(this.dgvMyRequests);
			this.tabRequests.Controls.Add(this.pnlRequestsFooter);
			this.tabRequests.Controls.Add(this.pnlNewRequest);
			this.tabRequests.Location = new System.Drawing.Point(4, 22);
			this.tabRequests.Name = "tabRequests";
			this.tabRequests.Size = new System.Drawing.Size(895, 600);
			this.tabRequests.TabIndex = 5;
			this.tabRequests.Text = "Kaynak Talebi";
			// 
			// dgvMyRequests
			// 
			this.dgvMyRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMyRequests.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMyRequests.Location = new System.Drawing.Point(0, 212);
			this.dgvMyRequests.Name = "dgvMyRequests";
			this.dgvMyRequests.Size = new System.Drawing.Size(895, 332);
			this.dgvMyRequests.TabIndex = 1;
			// 
			// pnlRequestsFooter
			// 
			this.pnlRequestsFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlRequestsFooter.Controls.Add(this.lblRequestsHint);
			this.pnlRequestsFooter.Controls.Add(this.btnRemoveRequest);
			this.pnlRequestsFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlRequestsFooter.Location = new System.Drawing.Point(0, 544);
			this.pnlRequestsFooter.Name = "pnlRequestsFooter";
			this.pnlRequestsFooter.Size = new System.Drawing.Size(895, 56);
			this.pnlRequestsFooter.TabIndex = 2;
			// 
			// lblRequestsHint
			// 
			this.lblRequestsHint.AutoSize = true;
			this.lblRequestsHint.Location = new System.Drawing.Point(216, 21);
			this.lblRequestsHint.Name = "lblRequestsHint";
			this.lblRequestsHint.Size = new System.Drawing.Size(348, 13);
			this.lblRequestsHint.TabIndex = 1;
			this.lblRequestsHint.Text = "Yalnızca 'Beklemede' durumundaki kendi taleplerinizi silebilirsiniz.";
			// 
			// btnRemoveRequest
			// 
			this.btnRemoveRequest.Location = new System.Drawing.Point(14, 11);
			this.btnRemoveRequest.Name = "btnRemoveRequest";
			this.btnRemoveRequest.Size = new System.Drawing.Size(190, 34);
			this.btnRemoveRequest.TabIndex = 0;
			this.btnRemoveRequest.Text = "Seçili Talebi Sil";
			this.btnRemoveRequest.Click += new System.EventHandler(this.btnRemoveRequest_Click);
			// 
			// pnlNewRequest
			// 
			this.pnlNewRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlNewRequest.Controls.Add(this.btnSubmitRequest);
			this.pnlNewRequest.Controls.Add(this.txtReqJustification);
			this.pnlNewRequest.Controls.Add(this.lblReqJustification);
			this.pnlNewRequest.Controls.Add(this.cmbReqType);
			this.pnlNewRequest.Controls.Add(this.lblReqType);
			this.pnlNewRequest.Controls.Add(this.txtReqIsbn);
			this.pnlNewRequest.Controls.Add(this.lblReqIsbn);
			this.pnlNewRequest.Controls.Add(this.txtReqPublisher);
			this.pnlNewRequest.Controls.Add(this.lblReqPublisher);
			this.pnlNewRequest.Controls.Add(this.txtReqAuthor);
			this.pnlNewRequest.Controls.Add(this.lblReqAuthor);
			this.pnlNewRequest.Controls.Add(this.txtReqTitle);
			this.pnlNewRequest.Controls.Add(this.lblReqTitle);
			this.pnlNewRequest.Controls.Add(this.lblNewRequestTitle);
			this.pnlNewRequest.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlNewRequest.Location = new System.Drawing.Point(0, 0);
			this.pnlNewRequest.Name = "pnlNewRequest";
			this.pnlNewRequest.Size = new System.Drawing.Size(895, 212);
			this.pnlNewRequest.TabIndex = 0;
			// 
			// btnSubmitRequest
			// 
			this.btnSubmitRequest.Location = new System.Drawing.Point(704, 162);
			this.btnSubmitRequest.Name = "btnSubmitRequest";
			this.btnSubmitRequest.Size = new System.Drawing.Size(174, 34);
			this.btnSubmitRequest.TabIndex = 13;
			this.btnSubmitRequest.Text = "Talep Gönder";
			this.btnSubmitRequest.Click += new System.EventHandler(this.btnSubmitRequest_Click);
			// 
			// txtReqJustification
			// 
			this.txtReqJustification.Location = new System.Drawing.Point(332, 114);
			this.txtReqJustification.Multiline = true;
			this.txtReqJustification.Name = "txtReqJustification";
			this.txtReqJustification.Size = new System.Drawing.Size(546, 38);
			this.txtReqJustification.TabIndex = 12;
			// 
			// lblReqJustification
			// 
			this.lblReqJustification.AutoSize = true;
			this.lblReqJustification.Location = new System.Drawing.Point(332, 94);
			this.lblReqJustification.Name = "lblReqJustification";
			this.lblReqJustification.Size = new System.Drawing.Size(145, 13);
			this.lblReqJustification.TabIndex = 11;
			this.lblReqJustification.Text = "Talep Gerekçesi / Açıklama *";
			// 
			// cmbReqType
			// 
			this.cmbReqType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbReqType.FormattingEnabled = true;
			this.cmbReqType.Location = new System.Drawing.Point(682, 60);
			this.cmbReqType.Name = "cmbReqType";
			this.cmbReqType.Size = new System.Drawing.Size(196, 21);
			this.cmbReqType.TabIndex = 10;
			// 
			// lblReqType
			// 
			this.lblReqType.AutoSize = true;
			this.lblReqType.Location = new System.Drawing.Point(682, 40);
			this.lblReqType.Name = "lblReqType";
			this.lblReqType.Size = new System.Drawing.Size(72, 13);
			this.lblReqType.TabIndex = 9;
			this.lblReqType.Text = "Önerilen Tür *";
			// 
			// txtReqIsbn
			// 
			this.txtReqIsbn.Location = new System.Drawing.Point(332, 60);
			this.txtReqIsbn.Name = "txtReqIsbn";
			this.txtReqIsbn.Size = new System.Drawing.Size(330, 20);
			this.txtReqIsbn.TabIndex = 8;
			// 
			// lblReqIsbn
			// 
			this.lblReqIsbn.AutoSize = true;
			this.lblReqIsbn.Location = new System.Drawing.Point(332, 40);
			this.lblReqIsbn.Name = "lblReqIsbn";
			this.lblReqIsbn.Size = new System.Drawing.Size(68, 13);
			this.lblReqIsbn.TabIndex = 7;
			this.lblReqIsbn.Text = "ISBN / ISSN *";
			// 
			// txtReqPublisher
			// 
			this.txtReqPublisher.Location = new System.Drawing.Point(14, 166);
			this.txtReqPublisher.Name = "txtReqPublisher";
			this.txtReqPublisher.Size = new System.Drawing.Size(296, 20);
			this.txtReqPublisher.TabIndex = 6;
			// 
			// lblReqPublisher
			// 
			this.lblReqPublisher.AutoSize = true;
			this.lblReqPublisher.Location = new System.Drawing.Point(14, 146);
			this.lblReqPublisher.Name = "lblReqPublisher";
			this.lblReqPublisher.Size = new System.Drawing.Size(48, 13);
			this.lblReqPublisher.TabIndex = 5;
			this.lblReqPublisher.Text = "Yayınevi *";
			// 
			// txtReqAuthor
			// 
			this.txtReqAuthor.Location = new System.Drawing.Point(14, 114);
			this.txtReqAuthor.Name = "txtReqAuthor";
			this.txtReqAuthor.Size = new System.Drawing.Size(296, 20);
			this.txtReqAuthor.TabIndex = 4;
			// 
			// lblReqAuthor
			// 
			this.lblReqAuthor.AutoSize = true;
			this.lblReqAuthor.Location = new System.Drawing.Point(14, 94);
			this.lblReqAuthor.Name = "lblReqAuthor";
			this.lblReqAuthor.Size = new System.Drawing.Size(34, 13);
			this.lblReqAuthor.TabIndex = 3;
			this.lblReqAuthor.Text = "Yazar *";
			// 
			// txtReqTitle
			// 
			this.txtReqTitle.Location = new System.Drawing.Point(14, 60);
			this.txtReqTitle.Name = "txtReqTitle";
			this.txtReqTitle.Size = new System.Drawing.Size(296, 20);
			this.txtReqTitle.TabIndex = 2;
			// 
			// lblReqTitle
			// 
			this.lblReqTitle.AutoSize = true;
			this.lblReqTitle.Location = new System.Drawing.Point(14, 40);
			this.lblReqTitle.Name = "lblReqTitle";
			this.lblReqTitle.Size = new System.Drawing.Size(74, 13);
			this.lblReqTitle.TabIndex = 1;
			this.lblReqTitle.Text = "Kaynak Adı *";
			// 
			// lblNewRequestTitle
			// 
			this.lblNewRequestTitle.AutoSize = true;
			this.lblNewRequestTitle.Location = new System.Drawing.Point(14, 12);
			this.lblNewRequestTitle.Name = "lblNewRequestTitle";
			this.lblNewRequestTitle.Size = new System.Drawing.Size(185, 13);
			this.lblNewRequestTitle.TabIndex = 0;
			this.lblNewRequestTitle.Text = "Yeni Kaynak Satın Alma Talebi";
			// 
			// tabAccount
			// 
			this.tabAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.tabAccount.Controls.Add(this.pnlUpdateCredsCard);
			this.tabAccount.Controls.Add(this.pnlProfileCard);
			this.tabAccount.Location = new System.Drawing.Point(4, 22);
			this.tabAccount.Name = "tabAccount";
			this.tabAccount.Size = new System.Drawing.Size(895, 600);
			this.tabAccount.TabIndex = 6;
			this.tabAccount.Text = "Hesabım";
			// 
			// pnlUpdateCredsCard
			// 
			this.pnlUpdateCredsCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlUpdateCredsCard.Controls.Add(this.btnUpdateAccount);
			this.pnlUpdateCredsCard.Controls.Add(this.lblPasswordRuleHint);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewPasswordConfirm);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewPasswordConfirm);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewPhone);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewPhone);
			this.pnlUpdateCredsCard.Controls.Add(this.txtCurrentPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.lblCurrentPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.lblUpdateCredsTitle);
			this.pnlUpdateCredsCard.Location = new System.Drawing.Point(398, 4);
			this.pnlUpdateCredsCard.Name = "pnlUpdateCredsCard";
			this.pnlUpdateCredsCard.Size = new System.Drawing.Size(486, 430);
			this.pnlUpdateCredsCard.TabIndex = 1;
			// 
			// btnUpdateAccount
			// 
			this.btnUpdateAccount.Location = new System.Drawing.Point(20, 318);
			this.btnUpdateAccount.Name = "btnUpdateAccount";
			this.btnUpdateAccount.Size = new System.Drawing.Size(442, 36);
			this.btnUpdateAccount.TabIndex = 10;
			this.btnUpdateAccount.Text = "Bilgileri Güncelle";
			this.btnUpdateAccount.Click += new System.EventHandler(this.btnUpdateAccount_Click);
			// 
			// lblPasswordRuleHint
			// 
			this.lblPasswordRuleHint.Location = new System.Drawing.Point(20, 272);
			this.lblPasswordRuleHint.Name = "lblPasswordRuleHint";
			this.lblPasswordRuleHint.Size = new System.Drawing.Size(442, 34);
			this.lblPasswordRuleHint.TabIndex = 9;
			this.lblPasswordRuleHint.Text = "Yeni şifre en az 8 karakter; büyük harf, küçük harf, rakam ve özel karakter (!@#$%^&*()-+) içermelidir.";
			// 
			// txtNewPasswordConfirm
			// 
			this.txtNewPasswordConfirm.Location = new System.Drawing.Point(20, 238);
			this.txtNewPasswordConfirm.Name = "txtNewPasswordConfirm";
			this.txtNewPasswordConfirm.Size = new System.Drawing.Size(442, 20);
			this.txtNewPasswordConfirm.TabIndex = 8;
			this.txtNewPasswordConfirm.UseSystemPasswordChar = true;
			// 
			// lblNewPasswordConfirm
			// 
			this.lblNewPasswordConfirm.AutoSize = true;
			this.lblNewPasswordConfirm.Location = new System.Drawing.Point(20, 218);
			this.lblNewPasswordConfirm.Name = "lblNewPasswordConfirm";
			this.lblNewPasswordConfirm.Size = new System.Drawing.Size(112, 13);
			this.lblNewPasswordConfirm.TabIndex = 7;
			this.lblNewPasswordConfirm.Text = "Yeni Şifre (Tekrar)";
			// 
			// txtNewPassword
			// 
			this.txtNewPassword.Location = new System.Drawing.Point(20, 186);
			this.txtNewPassword.Name = "txtNewPassword";
			this.txtNewPassword.Size = new System.Drawing.Size(442, 20);
			this.txtNewPassword.TabIndex = 6;
			this.txtNewPassword.UseSystemPasswordChar = true;
			// 
			// lblNewPassword
			// 
			this.lblNewPassword.AutoSize = true;
			this.lblNewPassword.Location = new System.Drawing.Point(20, 166);
			this.lblNewPassword.Name = "lblNewPassword";
			this.lblNewPassword.Size = new System.Drawing.Size(172, 13);
			this.lblNewPassword.TabIndex = 5;
			this.lblNewPassword.Text = "Yeni Şifre (Değiştirmek için doldurun)";
			// 
			// txtNewPhone
			// 
			this.txtNewPhone.Location = new System.Drawing.Point(20, 134);
			this.txtNewPhone.Name = "txtNewPhone";
			this.txtNewPhone.Size = new System.Drawing.Size(442, 20);
			this.txtNewPhone.TabIndex = 4;
			// 
			// lblNewPhone
			// 
			this.lblNewPhone.AutoSize = true;
			this.lblNewPhone.Location = new System.Drawing.Point(20, 114);
			this.lblNewPhone.Name = "lblNewPhone";
			this.lblNewPhone.Size = new System.Drawing.Size(80, 13);
			this.lblNewPhone.TabIndex = 3;
			this.lblNewPhone.Text = "Yeni Telefon";
			// 
			// txtCurrentPassword
			// 
			this.txtCurrentPassword.Location = new System.Drawing.Point(20, 78);
			this.txtCurrentPassword.Name = "txtCurrentPassword";
			this.txtCurrentPassword.Size = new System.Drawing.Size(442, 20);
			this.txtCurrentPassword.TabIndex = 2;
			this.txtCurrentPassword.UseSystemPasswordChar = true;
			// 
			// lblCurrentPassword
			// 
			this.lblCurrentPassword.AutoSize = true;
			this.lblCurrentPassword.Location = new System.Drawing.Point(20, 58);
			this.lblCurrentPassword.Name = "lblCurrentPassword";
			this.lblCurrentPassword.Size = new System.Drawing.Size(92, 13);
			this.lblCurrentPassword.TabIndex = 1;
			this.lblCurrentPassword.Text = "Mevcut Şifre *";
			// 
			// lblUpdateCredsTitle
			// 
			this.lblUpdateCredsTitle.AutoSize = true;
			this.lblUpdateCredsTitle.Location = new System.Drawing.Point(20, 18);
			this.lblUpdateCredsTitle.Name = "lblUpdateCredsTitle";
			this.lblUpdateCredsTitle.Size = new System.Drawing.Size(185, 13);
			this.lblUpdateCredsTitle.TabIndex = 0;
			this.lblUpdateCredsTitle.Text = "Telefon ve Şifre Güncelleme";
			// 
			// pnlProfileCard
			// 
			this.pnlProfileCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlProfileCard.Controls.Add(this.lblProfileRuleVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileRoleVal);
			this.pnlProfileCard.Controls.Add(this.lblProfilePhoneVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileNoVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileEmailVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileNameVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileCardTitle);
			this.pnlProfileCard.Location = new System.Drawing.Point(4, 4);
			this.pnlProfileCard.Name = "pnlProfileCard";
			this.pnlProfileCard.Size = new System.Drawing.Size(376, 430);
			this.pnlProfileCard.TabIndex = 0;
			// 
			// lblProfileRuleVal
			// 
			this.lblProfileRuleVal.Location = new System.Drawing.Point(20, 272);
			this.lblProfileRuleVal.Name = "lblProfileRuleVal";
			this.lblProfileRuleVal.Size = new System.Drawing.Size(336, 42);
			this.lblProfileRuleVal.TabIndex = 6;
			this.lblProfileRuleVal.Text = "Üyelik Kuralı: -";
			// 
			// lblProfileRoleVal
			// 
			this.lblProfileRoleVal.Location = new System.Drawing.Point(20, 228);
			this.lblProfileRoleVal.Name = "lblProfileRoleVal";
			this.lblProfileRoleVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileRoleVal.TabIndex = 5;
			this.lblProfileRoleVal.Text = "Rol: -";
			// 
			// lblProfilePhoneVal
			// 
			this.lblProfilePhoneVal.Location = new System.Drawing.Point(20, 186);
			this.lblProfilePhoneVal.Name = "lblProfilePhoneVal";
			this.lblProfilePhoneVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfilePhoneVal.TabIndex = 4;
			this.lblProfilePhoneVal.Text = "Telefon: -";
			// 
			// lblProfileNoVal
			// 
			this.lblProfileNoVal.Location = new System.Drawing.Point(20, 144);
			this.lblProfileNoVal.Name = "lblProfileNoVal";
			this.lblProfileNoVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileNoVal.TabIndex = 3;
			this.lblProfileNoVal.Text = "Numara: -";
			// 
			// lblProfileEmailVal
			// 
			this.lblProfileEmailVal.Location = new System.Drawing.Point(20, 102);
			this.lblProfileEmailVal.Name = "lblProfileEmailVal";
			this.lblProfileEmailVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileEmailVal.TabIndex = 2;
			this.lblProfileEmailVal.Text = "E-posta: -";
			// 
			// lblProfileNameVal
			// 
			this.lblProfileNameVal.Location = new System.Drawing.Point(20, 60);
			this.lblProfileNameVal.Name = "lblProfileNameVal";
			this.lblProfileNameVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileNameVal.TabIndex = 1;
			this.lblProfileNameVal.Text = "Ad Soyad: -";
			// 
			// lblProfileCardTitle
			// 
			this.lblProfileCardTitle.AutoSize = true;
			this.lblProfileCardTitle.Location = new System.Drawing.Point(20, 18);
			this.lblProfileCardTitle.Name = "lblProfileCardTitle";
			this.lblProfileCardTitle.Size = new System.Drawing.Size(160, 13);
			this.lblProfileCardTitle.TabIndex = 0;
			this.lblProfileCardTitle.Text = "Profil ve Üyelik Bilgileri";
			// 
			// userMainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.ClientSize = new System.Drawing.Size(1160, 720);
			this.Controls.Add(this.pnlContent);
			this.Controls.Add(this.pnlHeader);
			this.Controls.Add(this.pnlSidebar);
			this.MinimumSize = new System.Drawing.Size(980, 620);
			this.Name = "userMainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Kütüphane Otomasyonu | Üye Portalı";
			this.Load += new System.EventHandler(this.userMainForm_Load);
			this.pnlSidebar.ResumeLayout(false);
			this.pnlUserBadge.ResumeLayout(false);
			this.pnlUserBadge.PerformLayout();
			this.pnlBrand.ResumeLayout(false);
			this.pnlBrand.PerformLayout();
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			this.pnlContent.ResumeLayout(false);
			this.mainTabControl.ResumeLayout(false);
			this.tabCatalog.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvCatalog)).EndInit();
			this.pnlCatalogActions.ResumeLayout(false);
			this.pnlCatalogActions.PerformLayout();
			this.pnlCatalogFilter.ResumeLayout(false);
			this.pnlCatalogFilter.PerformLayout();
			this.tabLoans.ResumeLayout(false);
			this.splitLoans.Panel1.ResumeLayout(false);
			this.splitLoans.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitLoans)).EndInit();
			this.splitLoans.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvLoanHistory)).EndInit();
			this.pnlLoansAction.ResumeLayout(false);
			this.pnlLoansAction.PerformLayout();
			this.pnlLoanQuota.ResumeLayout(false);
			this.pnlLoanQuota.PerformLayout();
			this.tabReservations.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
			this.pnlReservationActions.ResumeLayout(false);
			this.pnlReservationInfo.SuspendLayout();
			this.pnlReservationInfo.PerformLayout();
			this.tabFines.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvFines)).EndInit();
			this.pnlFineSummary.ResumeLayout(false);
			this.pnlFineSummary.PerformLayout();
			this.tabReadingLists.ResumeLayout(false);
			this.splitReadingLists.Panel1.ResumeLayout(false);
			this.splitReadingLists.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitReadingLists)).EndInit();
			this.splitReadingLists.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvReadingLists)).EndInit();
			this.pnlNewList.SuspendLayout();
			this.pnlNewList.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvReadingListItems)).EndInit();
			this.pnlListItemsFooter.SuspendLayout();
			this.pnlListItemsHeader.SuspendLayout();
			this.pnlListItemsHeader.PerformLayout();
			this.tabRequests.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvMyRequests)).EndInit();
			this.pnlRequestsFooter.ResumeLayout(false);
			this.pnlRequestsFooter.PerformLayout();
			this.pnlNewRequest.ResumeLayout(false);
			this.pnlNewRequest.PerformLayout();
			this.tabAccount.ResumeLayout(false);
			this.pnlUpdateCredsCard.ResumeLayout(false);
			this.pnlUpdateCredsCard.PerformLayout();
			this.pnlProfileCard.ResumeLayout(false);
			this.pnlProfileCard.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnlSidebar;
		private System.Windows.Forms.Panel pnlBrand;
		private System.Windows.Forms.Label lblBrandTitle;
		private System.Windows.Forms.Label lblBrandSub;
		private System.Windows.Forms.Panel pnlUserBadge;
		private System.Windows.Forms.Label lblUserName;
		private System.Windows.Forms.Label lblUserRole;
		private System.Windows.Forms.Button btnNavCatalog;
		private System.Windows.Forms.Button btnNavLoans;
		private System.Windows.Forms.Button btnNavReservations;
		private System.Windows.Forms.Button btnNavFines;
		private System.Windows.Forms.Button btnNavReadingLists;
		private System.Windows.Forms.Button btnNavRequests;
		private System.Windows.Forms.Button btnNavAccount;
		private System.Windows.Forms.Button btnLogout;
		private System.Windows.Forms.Panel pnlHeader;
		private System.Windows.Forms.Label lblPageTitle;
		private System.Windows.Forms.Label lblPageSubtitle;
		private System.Windows.Forms.Label lblStatusSummary;
		private System.Windows.Forms.Button btnRefresh;
		private System.Windows.Forms.Panel pnlContent;
		private System.Windows.Forms.TabControl mainTabControl;
		private System.Windows.Forms.TabPage tabCatalog;
		private System.Windows.Forms.Panel pnlCatalogFilter;
		private System.Windows.Forms.Label lblSearchKeyword;
		private System.Windows.Forms.TextBox txtCatalogSearch;
		private System.Windows.Forms.Label lblCategoryFilter;
		private System.Windows.Forms.ComboBox cmbCatalogCategory;
		private System.Windows.Forms.Label lblTypeFilter;
		private System.Windows.Forms.ComboBox cmbResourceType;
		private System.Windows.Forms.Button btnCatalogSearch;
		private System.Windows.Forms.Button btnCatalogClear;
		private System.Windows.Forms.DataGridView dgvCatalog;
		private System.Windows.Forms.Panel pnlCatalogActions;
		private System.Windows.Forms.Label lblCatalogDetail;
		private System.Windows.Forms.Button btnReserveResource;
		private System.Windows.Forms.Button btnOpenElectronic;
		private System.Windows.Forms.Label lblQuickList;
		private System.Windows.Forms.ComboBox cmbQuickReadingList;
		private System.Windows.Forms.Button btnAddToReadingList;
		private System.Windows.Forms.TabPage tabLoans;
		private System.Windows.Forms.Panel pnlLoanQuota;
		private System.Windows.Forms.Label lblLoanRuleTitle;
		private System.Windows.Forms.Label lblLoanRuleSummary;
		private System.Windows.Forms.SplitContainer splitLoans;
		private System.Windows.Forms.Label lblActiveLoansTitle;
		private System.Windows.Forms.DataGridView dgvActiveLoans;
		private System.Windows.Forms.Label lblLoanHistoryTitle;
		private System.Windows.Forms.DataGridView dgvLoanHistory;
		private System.Windows.Forms.Panel pnlLoansAction;
		private System.Windows.Forms.Button btnRenewLoan;
		private System.Windows.Forms.Label lblLoansHint;
		private System.Windows.Forms.TabPage tabReservations;
		private System.Windows.Forms.Panel pnlReservationInfo;
		private System.Windows.Forms.Label lblReservationHint;
		private System.Windows.Forms.DataGridView dgvReservations;
		private System.Windows.Forms.Panel pnlReservationActions;
		private System.Windows.Forms.Button btnCancelReservation;
		private System.Windows.Forms.TabPage tabFines;
		private System.Windows.Forms.Panel pnlFineSummary;
		private System.Windows.Forms.Label lblUnpaidFineCaption;
		private System.Windows.Forms.Label lblUnpaidFineTotal;
		private System.Windows.Forms.Label lblFineNote;
		private System.Windows.Forms.DataGridView dgvFines;
		private System.Windows.Forms.TabPage tabReadingLists;
		private System.Windows.Forms.SplitContainer splitReadingLists;
		private System.Windows.Forms.Panel pnlNewList;
		private System.Windows.Forms.Label lblNewList;
		private System.Windows.Forms.TextBox txtNewListName;
		private System.Windows.Forms.Button btnCreateList;
		private System.Windows.Forms.Button btnDeleteList;
		private System.Windows.Forms.DataGridView dgvReadingLists;
		private System.Windows.Forms.Panel pnlListItemsHeader;
		private System.Windows.Forms.Label lblSelectedListTitle;
		private System.Windows.Forms.DataGridView dgvReadingListItems;
		private System.Windows.Forms.Panel pnlListItemsFooter;
		private System.Windows.Forms.Button btnRemoveListItem;
		private System.Windows.Forms.TabPage tabRequests;
		private System.Windows.Forms.Panel pnlNewRequest;
		private System.Windows.Forms.Label lblNewRequestTitle;
		private System.Windows.Forms.Label lblReqTitle;
		private System.Windows.Forms.TextBox txtReqTitle;
		private System.Windows.Forms.Label lblReqAuthor;
		private System.Windows.Forms.TextBox txtReqAuthor;
		private System.Windows.Forms.Label lblReqPublisher;
		private System.Windows.Forms.TextBox txtReqPublisher;
		private System.Windows.Forms.Label lblReqIsbn;
		private System.Windows.Forms.TextBox txtReqIsbn;
		private System.Windows.Forms.Label lblReqType;
		private System.Windows.Forms.ComboBox cmbReqType;
		private System.Windows.Forms.Label lblReqJustification;
		private System.Windows.Forms.TextBox txtReqJustification;
		private System.Windows.Forms.Button btnSubmitRequest;
		private System.Windows.Forms.DataGridView dgvMyRequests;
		private System.Windows.Forms.Panel pnlRequestsFooter;
		private System.Windows.Forms.Button btnRemoveRequest;
		private System.Windows.Forms.Label lblRequestsHint;
		private System.Windows.Forms.TabPage tabAccount;
		private System.Windows.Forms.Panel pnlProfileCard;
		private System.Windows.Forms.Label lblProfileCardTitle;
		private System.Windows.Forms.Label lblProfileNameVal;
		private System.Windows.Forms.Label lblProfileEmailVal;
		private System.Windows.Forms.Label lblProfileNoVal;
		private System.Windows.Forms.Label lblProfilePhoneVal;
		private System.Windows.Forms.Label lblProfileRoleVal;
		private System.Windows.Forms.Label lblProfileRuleVal;
		private System.Windows.Forms.Panel pnlUpdateCredsCard;
		private System.Windows.Forms.Label lblUpdateCredsTitle;
		private System.Windows.Forms.Label lblCurrentPassword;
		private System.Windows.Forms.TextBox txtCurrentPassword;
		private System.Windows.Forms.Label lblNewPhone;
		private System.Windows.Forms.TextBox txtNewPhone;
		private System.Windows.Forms.Label lblNewPassword;
		private System.Windows.Forms.TextBox txtNewPassword;
		private System.Windows.Forms.Label lblNewPasswordConfirm;
		private System.Windows.Forms.TextBox txtNewPasswordConfirm;
		private System.Windows.Forms.Label lblPasswordRuleHint;
		private System.Windows.Forms.Button btnUpdateAccount;
	}
}
