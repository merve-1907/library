namespace LibraryOtomation
{
	partial class staffMainForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.pnlSidebar = new System.Windows.Forms.Panel();
			this.pnlNavHost = new System.Windows.Forms.Panel();
			this.btnNavAccount = new System.Windows.Forms.Button();
			this.btnNavReports = new System.Windows.Forms.Button();
			this.btnNavUsersRules = new System.Windows.Forms.Button();
			this.btnNavPurchasing = new System.Windows.Forms.Button();
			this.btnNavElectronic = new System.Windows.Forms.Button();
			this.btnNavArchive = new System.Windows.Forms.Button();
			this.btnNavCatalog = new System.Windows.Forms.Button();
			this.btnNavSupport = new System.Windows.Forms.Button();
			this.btnNavDesk = new System.Windows.Forms.Button();
			this.btnLogout = new System.Windows.Forms.Button();
			this.pnlUserBadge = new System.Windows.Forms.Panel();
			this.lblUserRole = new System.Windows.Forms.Label();
			this.lblUserName = new System.Windows.Forms.Label();
			this.pnlBrand = new System.Windows.Forms.Panel();
			this.lblBrandSub = new System.Windows.Forms.Label();
			this.lblBrandTitle = new System.Windows.Forms.Label();
			this.pnlHeader = new System.Windows.Forms.Panel();
			this.btnRefresh = new System.Windows.Forms.Button();
			this.lblRoleBadge = new System.Windows.Forms.Label();
			this.lblPageSubtitle = new System.Windows.Forms.Label();
			this.lblPageTitle = new System.Windows.Forms.Label();
			this.pnlContent = new System.Windows.Forms.Panel();
			this.mainTabControl = new System.Windows.Forms.TabControl();
			this.tabDesk = new System.Windows.Forms.TabPage();
			this.ctrlDesk = new LibraryOtomation.Staff.StaffDeskControl();
			this.tabSupport = new System.Windows.Forms.TabPage();
			this.ctrlSupport = new LibraryOtomation.Staff.StaffDeskSupportControl();
			this.tabCatalog = new System.Windows.Forms.TabPage();
			this.ctrlCatalog = new LibraryOtomation.Staff.StaffCatalogControl();
			this.tabArchive = new System.Windows.Forms.TabPage();
			this.ctrlArchive = new LibraryOtomation.Staff.StaffArchiveControl();
			this.tabElectronic = new System.Windows.Forms.TabPage();
			this.ctrlElectronic = new LibraryOtomation.Staff.StaffElectronicControl();
			this.tabPurchasing = new System.Windows.Forms.TabPage();
			this.ctrlPurchasing = new LibraryOtomation.Staff.StaffPurchasingControl();
			this.tabUsersRules = new System.Windows.Forms.TabPage();
			this.ctrlUsersRules = new LibraryOtomation.Staff.StaffUsersRulesControl();
			this.tabReports = new System.Windows.Forms.TabPage();
			this.ctrlReports = new LibraryOtomation.Staff.StaffReportsControl();
			this.tabAccount = new System.Windows.Forms.TabPage();
			this.ctrlAccount = new LibraryOtomation.Staff.StaffAccountControl();
			this.pnlSidebar.SuspendLayout();
			this.pnlNavHost.SuspendLayout();
			this.pnlUserBadge.SuspendLayout();
			this.pnlBrand.SuspendLayout();
			this.pnlHeader.SuspendLayout();
			this.pnlContent.SuspendLayout();
			this.mainTabControl.SuspendLayout();
			this.tabDesk.SuspendLayout();
			this.tabSupport.SuspendLayout();
			this.tabCatalog.SuspendLayout();
			this.tabArchive.SuspendLayout();
			this.tabElectronic.SuspendLayout();
			this.tabPurchasing.SuspendLayout();
			this.tabUsersRules.SuspendLayout();
			this.tabReports.SuspendLayout();
			this.tabAccount.SuspendLayout();
			this.SuspendLayout();
			// 
			// pnlSidebar
			// 
			this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
			this.pnlSidebar.Controls.Add(this.pnlNavHost);
			this.pnlSidebar.Controls.Add(this.btnLogout);
			this.pnlSidebar.Controls.Add(this.pnlUserBadge);
			this.pnlSidebar.Controls.Add(this.pnlBrand);
			this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
			this.pnlSidebar.Name = "pnlSidebar";
			this.pnlSidebar.Size = new System.Drawing.Size(230, 740);
			this.pnlSidebar.TabIndex = 0;
			// 
			// pnlNavHost
			// 
			this.pnlNavHost.AutoScroll = true;
			this.pnlNavHost.Controls.Add(this.btnNavAccount);
			this.pnlNavHost.Controls.Add(this.btnNavReports);
			this.pnlNavHost.Controls.Add(this.btnNavUsersRules);
			this.pnlNavHost.Controls.Add(this.btnNavPurchasing);
			this.pnlNavHost.Controls.Add(this.btnNavElectronic);
			this.pnlNavHost.Controls.Add(this.btnNavArchive);
			this.pnlNavHost.Controls.Add(this.btnNavCatalog);
			this.pnlNavHost.Controls.Add(this.btnNavSupport);
			this.pnlNavHost.Controls.Add(this.btnNavDesk);
			this.pnlNavHost.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlNavHost.Location = new System.Drawing.Point(0, 146);
			this.pnlNavHost.Name = "pnlNavHost";
			this.pnlNavHost.Size = new System.Drawing.Size(230, 548);
			this.pnlNavHost.TabIndex = 2;
			// 
			// btnNavAccount
			// 
			this.btnNavAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavAccount.Location = new System.Drawing.Point(0, 336);
			this.btnNavAccount.Name = "btnNavAccount";
			this.btnNavAccount.Size = new System.Drawing.Size(230, 42);
			this.btnNavAccount.TabIndex = 8;
			this.btnNavAccount.Text = "  Hesabım";
			this.btnNavAccount.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavReports
			// 
			this.btnNavReports.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavReports.Location = new System.Drawing.Point(0, 294);
			this.btnNavReports.Name = "btnNavReports";
			this.btnNavReports.Size = new System.Drawing.Size(230, 42);
			this.btnNavReports.TabIndex = 7;
			this.btnNavReports.Text = "  Raporlar & Bildirimler";
			this.btnNavReports.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavUsersRules
			// 
			this.btnNavUsersRules.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavUsersRules.Location = new System.Drawing.Point(0, 252);
			this.btnNavUsersRules.Name = "btnNavUsersRules";
			this.btnNavUsersRules.Size = new System.Drawing.Size(230, 42);
			this.btnNavUsersRules.TabIndex = 6;
			this.btnNavUsersRules.Text = "  Kullanıcılar & Kurallar";
			this.btnNavUsersRules.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavPurchasing
			// 
			this.btnNavPurchasing.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavPurchasing.Location = new System.Drawing.Point(0, 210);
			this.btnNavPurchasing.Name = "btnNavPurchasing";
			this.btnNavPurchasing.Size = new System.Drawing.Size(230, 42);
			this.btnNavPurchasing.TabIndex = 5;
			this.btnNavPurchasing.Text = "  Talep & Satın Alma";
			this.btnNavPurchasing.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavElectronic
			// 
			this.btnNavElectronic.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavElectronic.Location = new System.Drawing.Point(0, 168);
			this.btnNavElectronic.Name = "btnNavElectronic";
			this.btnNavElectronic.Size = new System.Drawing.Size(230, 42);
			this.btnNavElectronic.TabIndex = 4;
			this.btnNavElectronic.Text = "  Elektronik Kaynaklar";
			this.btnNavElectronic.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavArchive
			// 
			this.btnNavArchive.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavArchive.Location = new System.Drawing.Point(0, 126);
			this.btnNavArchive.Name = "btnNavArchive";
			this.btnNavArchive.Size = new System.Drawing.Size(230, 42);
			this.btnNavArchive.TabIndex = 3;
			this.btnNavArchive.Text = "  Arşiv Yönetimi";
			this.btnNavArchive.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavCatalog
			// 
			this.btnNavCatalog.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavCatalog.Location = new System.Drawing.Point(0, 84);
			this.btnNavCatalog.Name = "btnNavCatalog";
			this.btnNavCatalog.Size = new System.Drawing.Size(230, 42);
			this.btnNavCatalog.TabIndex = 2;
			this.btnNavCatalog.Text = "  Fiziksel Katalog";
			this.btnNavCatalog.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavSupport
			// 
			this.btnNavSupport.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavSupport.Location = new System.Drawing.Point(0, 42);
			this.btnNavSupport.Name = "btnNavSupport";
			this.btnNavSupport.Size = new System.Drawing.Size(230, 42);
			this.btnNavSupport.TabIndex = 1;
			this.btnNavSupport.Text = "  Ceza, Rezervasyon & Hasar";
			this.btnNavSupport.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnNavDesk
			// 
			this.btnNavDesk.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnNavDesk.Location = new System.Drawing.Point(0, 0);
			this.btnNavDesk.Name = "btnNavDesk";
			this.btnNavDesk.Size = new System.Drawing.Size(230, 42);
			this.btnNavDesk.TabIndex = 0;
			this.btnNavDesk.Text = "  Banko (Ödünç / İade)";
			this.btnNavDesk.Click += new System.EventHandler(this.NavButton_Click);
			// 
			// btnLogout
			// 
			this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnLogout.Location = new System.Drawing.Point(0, 694);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(230, 46);
			this.btnLogout.TabIndex = 3;
			this.btnLogout.Text = "  Çıkış Yap";
			this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
			// 
			// pnlUserBadge
			// 
			this.pnlUserBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
			this.pnlUserBadge.Controls.Add(this.lblUserRole);
			this.pnlUserBadge.Controls.Add(this.lblUserName);
			this.pnlUserBadge.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlUserBadge.Location = new System.Drawing.Point(0, 66);
			this.pnlUserBadge.Name = "pnlUserBadge";
			this.pnlUserBadge.Size = new System.Drawing.Size(230, 80);
			this.pnlUserBadge.TabIndex = 1;
			// 
			// lblUserRole
			// 
			this.lblUserRole.AutoSize = true;
			this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
			this.lblUserRole.Location = new System.Drawing.Point(16, 42);
			this.lblUserRole.Name = "lblUserRole";
			this.lblUserRole.Size = new System.Drawing.Size(75, 15);
			this.lblUserRole.TabIndex = 1;
			this.lblUserRole.Text = "Personel Rolü";
			// 
			// lblUserName
			// 
			this.lblUserName.AutoSize = true;
			this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.lblUserName.Location = new System.Drawing.Point(16, 16);
			this.lblUserName.MaximumSize = new System.Drawing.Size(198, 24);
			this.lblUserName.Name = "lblUserName";
			this.lblUserName.Size = new System.Drawing.Size(96, 19);
			this.lblUserName.TabIndex = 0;
			this.lblUserName.Text = "Personel Adı";
			// 
			// pnlBrand
			// 
			this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
			this.pnlBrand.Controls.Add(this.lblBrandSub);
			this.pnlBrand.Controls.Add(this.lblBrandTitle);
			this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlBrand.Location = new System.Drawing.Point(0, 0);
			this.pnlBrand.Name = "pnlBrand";
			this.pnlBrand.Size = new System.Drawing.Size(230, 66);
			this.pnlBrand.TabIndex = 0;
			// 
			// lblBrandSub
			// 
			this.lblBrandSub.AutoSize = true;
			this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
			this.lblBrandSub.Location = new System.Drawing.Point(16, 38);
			this.lblBrandSub.Name = "lblBrandSub";
			this.lblBrandSub.Size = new System.Drawing.Size(140, 15);
			this.lblBrandSub.TabIndex = 1;
			this.lblBrandSub.Text = "Personel & Yönetim Paneli";
			// 
			// lblBrandTitle
			// 
			this.lblBrandTitle.AutoSize = true;
			this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.lblBrandTitle.Location = new System.Drawing.Point(15, 14);
			this.lblBrandTitle.Name = "lblBrandTitle";
			this.lblBrandTitle.Size = new System.Drawing.Size(178, 20);
			this.lblBrandTitle.TabIndex = 0;
			this.lblBrandTitle.Text = "Kütüphane Otomasyonu";
			// 
			// pnlHeader
			// 
			this.pnlHeader.Controls.Add(this.btnRefresh);
			this.pnlHeader.Controls.Add(this.lblRoleBadge);
			this.pnlHeader.Controls.Add(this.lblPageSubtitle);
			this.pnlHeader.Controls.Add(this.lblPageTitle);
			this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new System.Drawing.Point(230, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new System.Drawing.Size(950, 62);
			this.pnlHeader.TabIndex = 1;
			// 
			// btnRefresh
			// 
			this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnRefresh.Location = new System.Drawing.Point(840, 14);
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.Size = new System.Drawing.Size(92, 32);
			this.btnRefresh.TabIndex = 3;
			this.btnRefresh.Text = "Yenile";
			this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
			// 
			// lblRoleBadge
			// 
			this.lblRoleBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblRoleBadge.Location = new System.Drawing.Point(530, 20);
			this.lblRoleBadge.Name = "lblRoleBadge";
			this.lblRoleBadge.Size = new System.Drawing.Size(296, 22);
			this.lblRoleBadge.TabIndex = 2;
			this.lblRoleBadge.Text = "Yetki: -";
			this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			// 
			// lblPageSubtitle
			// 
			this.lblPageSubtitle.AutoSize = true;
			this.lblPageSubtitle.Location = new System.Drawing.Point(18, 37);
			this.lblPageSubtitle.Name = "lblPageSubtitle";
			this.lblPageSubtitle.Size = new System.Drawing.Size(220, 13);
			this.lblPageSubtitle.TabIndex = 1;
			this.lblPageSubtitle.Text = "Seçili modül işlemleri";
			// 
			// lblPageTitle
			// 
			this.lblPageTitle.AutoSize = true;
			this.lblPageTitle.Location = new System.Drawing.Point(16, 10);
			this.lblPageTitle.Name = "lblPageTitle";
			this.lblPageTitle.Size = new System.Drawing.Size(140, 20);
			this.lblPageTitle.TabIndex = 0;
			this.lblPageTitle.Text = "Personel Paneli";
			// 
			// pnlContent
			// 
			this.pnlContent.Controls.Add(this.mainTabControl);
			this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlContent.Location = new System.Drawing.Point(230, 62);
			this.pnlContent.Name = "pnlContent";
			this.pnlContent.Padding = new System.Windows.Forms.Padding(16);
			this.pnlContent.Size = new System.Drawing.Size(950, 678);
			this.pnlContent.TabIndex = 2;
			// 
			// mainTabControl
			// 
			this.mainTabControl.Controls.Add(this.tabDesk);
			this.mainTabControl.Controls.Add(this.tabSupport);
			this.mainTabControl.Controls.Add(this.tabCatalog);
			this.mainTabControl.Controls.Add(this.tabArchive);
			this.mainTabControl.Controls.Add(this.tabElectronic);
			this.mainTabControl.Controls.Add(this.tabPurchasing);
			this.mainTabControl.Controls.Add(this.tabUsersRules);
			this.mainTabControl.Controls.Add(this.tabReports);
			this.mainTabControl.Controls.Add(this.tabAccount);
			this.mainTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
			this.mainTabControl.Location = new System.Drawing.Point(16, 16);
			this.mainTabControl.Name = "mainTabControl";
			this.mainTabControl.SelectedIndex = 0;
			this.mainTabControl.Size = new System.Drawing.Size(918, 646);
			this.mainTabControl.TabIndex = 0;
			// 
			// tabDesk
			// 
			this.tabDesk.Controls.Add(this.ctrlDesk);
			this.tabDesk.Location = new System.Drawing.Point(4, 22);
			this.tabDesk.Name = "tabDesk";
			this.tabDesk.Size = new System.Drawing.Size(910, 620);
			this.tabDesk.TabIndex = 0;
			this.tabDesk.Text = "Banko (Ödünç / İade)";
			// 
			// ctrlDesk
			// 
			this.ctrlDesk.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlDesk.Location = new System.Drawing.Point(0, 0);
			this.ctrlDesk.Name = "ctrlDesk";
			this.ctrlDesk.Size = new System.Drawing.Size(910, 620);
			this.ctrlDesk.TabIndex = 0;
			// 
			// tabSupport
			// 
			this.tabSupport.Controls.Add(this.ctrlSupport);
			this.tabSupport.Location = new System.Drawing.Point(4, 22);
			this.tabSupport.Name = "tabSupport";
			this.tabSupport.Size = new System.Drawing.Size(910, 620);
			this.tabSupport.TabIndex = 1;
			this.tabSupport.Text = "Ceza, Rezervasyon & Hasar";
			// 
			// ctrlSupport
			// 
			this.ctrlSupport.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlSupport.Location = new System.Drawing.Point(0, 0);
			this.ctrlSupport.Name = "ctrlSupport";
			this.ctrlSupport.Size = new System.Drawing.Size(910, 620);
			this.ctrlSupport.TabIndex = 0;
			// 
			// tabCatalog
			// 
			this.tabCatalog.Controls.Add(this.ctrlCatalog);
			this.tabCatalog.Location = new System.Drawing.Point(4, 22);
			this.tabCatalog.Name = "tabCatalog";
			this.tabCatalog.Size = new System.Drawing.Size(910, 620);
			this.tabCatalog.TabIndex = 2;
			this.tabCatalog.Text = "Fiziksel Katalog";
			// 
			// ctrlCatalog
			// 
			this.ctrlCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlCatalog.Location = new System.Drawing.Point(0, 0);
			this.ctrlCatalog.Name = "ctrlCatalog";
			this.ctrlCatalog.Size = new System.Drawing.Size(910, 620);
			this.ctrlCatalog.TabIndex = 0;
			// 
			// tabArchive
			// 
			this.tabArchive.Controls.Add(this.ctrlArchive);
			this.tabArchive.Location = new System.Drawing.Point(4, 22);
			this.tabArchive.Name = "tabArchive";
			this.tabArchive.Size = new System.Drawing.Size(910, 620);
			this.tabArchive.TabIndex = 3;
			this.tabArchive.Text = "Arşiv Yönetimi";
			// 
			// ctrlArchive
			// 
			this.ctrlArchive.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlArchive.Location = new System.Drawing.Point(0, 0);
			this.ctrlArchive.Name = "ctrlArchive";
			this.ctrlArchive.Size = new System.Drawing.Size(910, 620);
			this.ctrlArchive.TabIndex = 0;
			// 
			// tabElectronic
			// 
			this.tabElectronic.Controls.Add(this.ctrlElectronic);
			this.tabElectronic.Location = new System.Drawing.Point(4, 22);
			this.tabElectronic.Name = "tabElectronic";
			this.tabElectronic.Size = new System.Drawing.Size(910, 620);
			this.tabElectronic.TabIndex = 4;
			this.tabElectronic.Text = "Elektronik Kaynaklar";
			// 
			// ctrlElectronic
			// 
			this.ctrlElectronic.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlElectronic.Location = new System.Drawing.Point(0, 0);
			this.ctrlElectronic.Name = "ctrlElectronic";
			this.ctrlElectronic.Size = new System.Drawing.Size(910, 620);
			this.ctrlElectronic.TabIndex = 0;
			// 
			// tabPurchasing
			// 
			this.tabPurchasing.Controls.Add(this.ctrlPurchasing);
			this.tabPurchasing.Location = new System.Drawing.Point(4, 22);
			this.tabPurchasing.Name = "tabPurchasing";
			this.tabPurchasing.Size = new System.Drawing.Size(910, 620);
			this.tabPurchasing.TabIndex = 5;
			this.tabPurchasing.Text = "Talep & Satın Alma";
			// 
			// ctrlPurchasing
			// 
			this.ctrlPurchasing.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlPurchasing.Location = new System.Drawing.Point(0, 0);
			this.ctrlPurchasing.Name = "ctrlPurchasing";
			this.ctrlPurchasing.Size = new System.Drawing.Size(910, 620);
			this.ctrlPurchasing.TabIndex = 0;
			// 
			// tabUsersRules
			// 
			this.tabUsersRules.Controls.Add(this.ctrlUsersRules);
			this.tabUsersRules.Location = new System.Drawing.Point(4, 22);
			this.tabUsersRules.Name = "tabUsersRules";
			this.tabUsersRules.Size = new System.Drawing.Size(910, 620);
			this.tabUsersRules.TabIndex = 6;
			this.tabUsersRules.Text = "Kullanıcılar & Kurallar";
			// 
			// ctrlUsersRules
			// 
			this.ctrlUsersRules.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlUsersRules.Location = new System.Drawing.Point(0, 0);
			this.ctrlUsersRules.Name = "ctrlUsersRules";
			this.ctrlUsersRules.Size = new System.Drawing.Size(910, 620);
			this.ctrlUsersRules.TabIndex = 0;
			// 
			// tabReports
			// 
			this.tabReports.Controls.Add(this.ctrlReports);
			this.tabReports.Location = new System.Drawing.Point(4, 22);
			this.tabReports.Name = "tabReports";
			this.tabReports.Size = new System.Drawing.Size(910, 620);
			this.tabReports.TabIndex = 7;
			this.tabReports.Text = "Raporlar & Bildirimler";
			// 
			// ctrlReports
			// 
			this.ctrlReports.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlReports.Location = new System.Drawing.Point(0, 0);
			this.ctrlReports.Name = "ctrlReports";
			this.ctrlReports.Size = new System.Drawing.Size(910, 620);
			this.ctrlReports.TabIndex = 0;
			// 
			// tabAccount
			// 
			this.tabAccount.Controls.Add(this.ctrlAccount);
			this.tabAccount.Location = new System.Drawing.Point(4, 22);
			this.tabAccount.Name = "tabAccount";
			this.tabAccount.Size = new System.Drawing.Size(910, 620);
			this.tabAccount.TabIndex = 8;
			this.tabAccount.Text = "Hesabım";
			// 
			// ctrlAccount
			// 
			this.ctrlAccount.Dock = System.Windows.Forms.DockStyle.Fill;
			this.ctrlAccount.Location = new System.Drawing.Point(0, 0);
			this.ctrlAccount.Name = "ctrlAccount";
			this.ctrlAccount.Size = new System.Drawing.Size(910, 620);
			this.ctrlAccount.TabIndex = 0;
			// 
			// staffMainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1180, 740);
			this.Controls.Add(this.pnlContent);
			this.Controls.Add(this.pnlHeader);
			this.Controls.Add(this.pnlSidebar);
			this.MinimumSize = new System.Drawing.Size(1020, 650);
			this.Name = "staffMainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Kütüphane Otomasyonu | Personel & Yönetim Paneli";
			this.Load += new System.EventHandler(this.staffMainForm_Load);
			this.pnlSidebar.ResumeLayout(false);
			this.pnlNavHost.ResumeLayout(false);
			this.pnlUserBadge.ResumeLayout(false);
			this.pnlUserBadge.PerformLayout();
			this.pnlBrand.ResumeLayout(false);
			this.pnlBrand.PerformLayout();
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			this.pnlContent.ResumeLayout(false);
			this.mainTabControl.ResumeLayout(false);
			this.tabDesk.ResumeLayout(false);
			this.tabSupport.ResumeLayout(false);
			this.tabCatalog.ResumeLayout(false);
			this.tabArchive.ResumeLayout(false);
			this.tabElectronic.ResumeLayout(false);
			this.tabPurchasing.ResumeLayout(false);
			this.tabUsersRules.ResumeLayout(false);
			this.tabReports.ResumeLayout(false);
			this.tabAccount.ResumeLayout(false);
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
		private System.Windows.Forms.Panel pnlNavHost;
		private System.Windows.Forms.Button btnNavDesk;
		private System.Windows.Forms.Button btnNavSupport;
		private System.Windows.Forms.Button btnNavCatalog;
		private System.Windows.Forms.Button btnNavArchive;
		private System.Windows.Forms.Button btnNavElectronic;
		private System.Windows.Forms.Button btnNavPurchasing;
		private System.Windows.Forms.Button btnNavUsersRules;
		private System.Windows.Forms.Button btnNavReports;
		private System.Windows.Forms.Button btnNavAccount;
		private System.Windows.Forms.Button btnLogout;
		private System.Windows.Forms.Panel pnlHeader;
		private System.Windows.Forms.Label lblPageTitle;
		private System.Windows.Forms.Label lblPageSubtitle;
		private System.Windows.Forms.Label lblRoleBadge;
		private System.Windows.Forms.Button btnRefresh;
		private System.Windows.Forms.Panel pnlContent;
		private System.Windows.Forms.TabControl mainTabControl;
		private System.Windows.Forms.TabPage tabDesk;
		private System.Windows.Forms.TabPage tabSupport;
		private System.Windows.Forms.TabPage tabCatalog;
		private System.Windows.Forms.TabPage tabArchive;
		private System.Windows.Forms.TabPage tabElectronic;
		private System.Windows.Forms.TabPage tabPurchasing;
		private System.Windows.Forms.TabPage tabUsersRules;
		private System.Windows.Forms.TabPage tabReports;
		private System.Windows.Forms.TabPage tabAccount;
		private LibraryOtomation.Staff.StaffDeskControl ctrlDesk;
		private LibraryOtomation.Staff.StaffDeskSupportControl ctrlSupport;
		private LibraryOtomation.Staff.StaffCatalogControl ctrlCatalog;
		private LibraryOtomation.Staff.StaffArchiveControl ctrlArchive;
		private LibraryOtomation.Staff.StaffElectronicControl ctrlElectronic;
		private LibraryOtomation.Staff.StaffPurchasingControl ctrlPurchasing;
		private LibraryOtomation.Staff.StaffUsersRulesControl ctrlUsersRules;
		private LibraryOtomation.Staff.StaffReportsControl ctrlReports;
		private LibraryOtomation.Staff.StaffAccountControl ctrlAccount;
	}
}
