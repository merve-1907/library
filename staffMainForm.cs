using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibraryOtomation.Staff;

namespace LibraryOtomation
{
	public partial class staffMainForm : Form
	{
		private sealed class StaffSection
		{
			public Button NavButton { get; set; }
			public TabPage Tab { get; set; }
			public IStaffModule Module { get; set; }
			public string Title { get; set; }
			public string Subtitle { get; set; }
			public int[] AllowedRoleIds { get; set; }
			public bool IsInitialized { get; set; }
		}

		private readonly UserInfo _user;
		private readonly List<StaffSection> _allSections;
		private readonly List<StaffSection> _activeSections = new List<StaffSection>();
		private StaffSection _currentSection;

		public bool SignedOut { get; private set; }

		public staffMainForm() : this(null)
		{
		}

		public staffMainForm(UserInfo userInfo)
		{
			_user = userInfo;
			InitializeComponent();

			_allSections = new List<StaffSection>
			{
				new StaffSection
				{
					NavButton = btnNavDesk, Tab = tabDesk, Module = ctrlDesk,
					Title = "Banko (Ödünç / İade)",
					Subtitle = "Barkod ve üye seçimi ile ödünç verme, iade alma ve geri çağırma işlemleri",
					AllowedRoleIds = new[] { 1, 2 }
				},
				new StaffSection
				{
					NavButton = btnNavSupport, Tab = tabSupport, Module = ctrlSupport,
					Title = "Ceza, Rezervasyon & Hasar",
					Subtitle = "Ceza tahsilatı, hazır rezervasyon yönetimi, hasar raporları ve kaynak talepleri",
					AllowedRoleIds = new[] { 1, 2 }
				},
				new StaffSection
				{
					NavButton = btnNavCatalog, Tab = tabCatalog, Module = ctrlCatalog,
					Title = "Fiziksel Katalog",
					Subtitle = "Fiziksel kaynak, barkod, raf kodu ve kategori ekleme/güncelleme işlemleri",
					AllowedRoleIds = new[] { 1, 3 }
				},
				new StaffSection
				{
					NavButton = btnNavArchive, Tab = tabArchive, Module = ctrlArchive,
					Title = "Arşiv Yönetimi",
					Subtitle = "Kurumsal arşiv belgeleri, koleksiyon ve erişim koşullarını yönetin",
					AllowedRoleIds = new[] { 1, 4 }
				},
				new StaffSection
				{
					NavButton = btnNavElectronic, Tab = tabElectronic, Module = ctrlElectronic,
					Title = "Elektronik Kaynaklar",
					Subtitle = "E-kitap, e-dergi, veritabanı ve lisans sürelerini yönetin",
					AllowedRoleIds = new[] { 1, 5 }
				},
				new StaffSection
				{
					NavButton = btnNavPurchasing, Tab = tabPurchasing, Module = ctrlPurchasing,
					Title = "Talep & Satın Alma",
					Subtitle = "Üye taleplerini inceleyin ve tedarikçi satın alma siparişlerini yönetin",
					AllowedRoleIds = new[] { 1, 6 }
				},
				new StaffSection
				{
					NavButton = btnNavUsersRules, Tab = tabUsersRules, Module = ctrlUsersRules,
					Title = "Kullanıcılar & Kurallar",
					Subtitle = "Personel/üye hesapları, rol atamaları, ödünç kuralları ve e-posta alan adları",
					AllowedRoleIds = new[] { 1 }
				},
				new StaffSection
				{
					NavButton = btnNavReports, Tab = tabReports, Module = ctrlReports,
					Title = "Raporlar & Bildirimler",
					Subtitle = "Sistem özet metrikleri ve e-posta bildirim kuyruğu",
					AllowedRoleIds = new[] { 1 }
				},
				new StaffSection
				{
					NavButton = btnNavAccount, Tab = tabAccount, Module = ctrlAccount,
					Title = "Hesabım",
					Subtitle = "Personel profiliniz, iletişim ve şifre güncelleme ayarları",
					AllowedRoleIds = new[] { 1, 2, 3, 4, 5, 6 }
				}
			};

			ApplyTheme();
		}

		private void ApplyTheme()
		{
			UiTheme.ApplyFormBase(this);

			pnlSidebar.BackColor = UiTheme.WalnutDark;
			pnlBrand.BackColor = UiTheme.WalnutDark;
			pnlNavHost.BackColor = UiTheme.WalnutDark;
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
			lblRoleBadge.Font = UiTheme.ButtonFont;
			lblRoleBadge.ForeColor = UiTheme.WarmCedar;
			UiTheme.StyleSecondaryButton(btnRefresh);

			UiTheme.StyleDangerButton(btnLogout);
			btnLogout.TextAlign = ContentAlignment.MiddleLeft;
			btnLogout.Padding = new Padding(16, 0, 8, 0);
		}

		private void staffMainForm_Load(object sender, EventArgs e)
		{
			if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
				return;

			UiTheme.HideTabHeaders(mainTabControl);

			if (_user == null)
				return;

			lblUserName.Text = _user.FullName;
			lblUserRole.Text = _user.RoleName;
			lblRoleBadge.Text = "Yetkili Rol: " + _user.RoleName;

			ConfigureRoleAccess();
		}

		private void ConfigureRoleAccess()
		{
			_activeSections.Clear();

			foreach (StaffSection section in _allSections)
			{
				bool allowed = Array.IndexOf(section.AllowedRoleIds, _user.RoleId) >= 0;
				section.NavButton.Visible = allowed;
				section.NavButton.Tag = section;

				if (allowed)
				{
					_activeSections.Add(section);
					UiTheme.StyleSidebarButton(section.NavButton, false);
				}
				else
				{
					mainTabControl.TabPages.Remove(section.Tab);
				}
			}

			if (_activeSections.Count == 0)
				return;

			StaffSection initial = _activeSections[0];
			if (_user.MustChangePassword)
			{
				foreach (StaffSection s in _activeSections)
				{
					if (s.Tab == tabAccount)
					{
						initial = s;
						break;
					}
				}
			}

			ActivateSection(initial);
		}

		private void ActivateSection(StaffSection section)
		{
			if (section == null) return;

			try
			{
				if (!section.IsInitialized)
				{
					section.Module.InitializeModule(_user);
					section.IsInitialized = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

			_currentSection = section;
			mainTabControl.SelectedTab = section.Tab;
			lblPageTitle.Text = section.Title;
			lblPageSubtitle.Text = section.Subtitle;

			foreach (StaffSection item in _activeSections)
				UiTheme.StyleSidebarButton(item.NavButton, item == section);
		}

		private void NavButton_Click(object sender, EventArgs e)
		{
			Button btn = sender as Button;
			if (btn == null) return;
			StaffSection section = btn.Tag as StaffSection;
			ActivateSection(section);
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			if (_currentSection == null) return;
			try
			{
				_currentSection.Module.RefreshData();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			if (!UiTheme.ConfirmAction("Personel oturumunuzu kapatıp giriş ekranına dönmek istediğinize emin misiniz?", "Çıkış Onayı"))
				return;

			SignedOut = true;
			Close();
		}
	}
}
