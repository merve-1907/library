using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	public partial class StaffReportsControl : UserControl, IStaffModule
	{
		public StaffReportsControl()
		{
			InitializeComponent();
			ApplyTheme();
		}

		private void ApplyTheme()
		{
			BackColor = UiTheme.ParchmentBg;
			ForeColor = UiTheme.InkDark;
			Font = UiTheme.BodyFont;

			Panel[] cards = { pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4, pnlKpi5, pnlKpi6, pnlMailHeader, pnlMailActions };
			foreach (Panel card in cards)
				UiTheme.StyleCard(card);

			Label[] kpiTitles = { lblKpi1Title, lblKpi2Title, lblKpi3Title, lblKpi4Title, lblKpi5Title, lblKpi6Title };
			foreach (Label lbl in kpiTitles)
			{
				lbl.Font = UiTheme.SmallFont;
				lbl.ForeColor = UiTheme.InkMuted;
			}

			Label[] kpiVals = { lblKpi1Val, lblKpi2Val, lblKpi3Val, lblKpi4Val, lblKpi5Val, lblKpi6Val };
			foreach (Label lbl in kpiVals)
			{
				lbl.Font = UiTheme.TitleFont;
				lbl.ForeColor = UiTheme.WalnutDark;
			}
			lblKpi4Val.ForeColor = UiTheme.MahoganyRed;
			lblKpi5Val.ForeColor = UiTheme.MahoganyRed;
			lblKpi6Val.ForeColor = UiTheme.AmberOchre;

			lblMailTitle.Font = UiTheme.SectionFont;
			lblMailTitle.ForeColor = UiTheme.InkDark;

			UiTheme.StylePrimaryButton(btnRunNotifications);
			UiTheme.StyleSecondaryButton(btnMarkSent);
			UiTheme.StyleGrid(dgvMailQueue);
		}

		public void InitializeModule(UserInfo currentUser)
		{
			RefreshData();
		}

		public void RefreshData()
		{
			LoadStats();
			LoadMailQueue();
		}

		private void LoadStats()
		{
			DataRow stats = DatabaseFunctions.GetSystemSummaryStats();
			if (stats == null) return;

			lblKpi1Val.Text = Convert.ToString(stats["TotalResources"]);
			lblKpi2Val.Text = stats["CopiesOnShelf"] + " / " + stats["TotalCopies"];
			lblKpi3Val.Text = Convert.ToString(stats["ActiveLoans"]);
			lblKpi4Val.Text = Convert.ToString(stats["OverdueLoans"]);
			lblKpi5Val.Text = Convert.ToDecimal(stats["UnpaidFinesTotal"]).ToString("N2") + " TL";
			lblKpi6Val.Text = stats["PendingRequests"] + " / " + stats["OpenDamageReports"];
		}

		private void LoadMailQueue()
		{
			dgvMailQueue.DataSource = DatabaseFunctions.GetMailQueue(chkUnsentOnly.Checked);
			UiTheme.ConfigureColumns(dgvMailQueue, new[]
			{
				new UiTheme.ColumnSpec("ToEmail", "Alıcı", 160F),
				new UiTheme.ColumnSpec("MailType", "Tür", 95F),
				new UiTheme.ColumnSpec("Subject", "Konu", 180F),
				new UiTheme.ColumnSpec("Body", "İçerik", 260F),
				new UiTheme.ColumnSpec("IsSent", "Gönderildi", 70F),
				new UiTheme.ColumnSpec("CreatedAt", "Oluşturulma", 110F, "dd.MM.yyyy HH:mm")
			});
		}

		private void chkUnsentOnly_CheckedChanged(object sender, EventArgs e)
		{
			LoadMailQueue();
		}

		private void btnRunNotifications_Click(object sender, EventArgs e)
		{
			if (!UiTheme.ConfirmAction(
				"Bildirim kuyruğu çalıştırılacak: teslim tarihi yaklaşan/gecikmiş ödünçler için e-posta oluşturulacak ve kayıp süresi dolan kopyalar güncellenecektir.\n\nDevam etmek istiyor musunuz?",
				"Bildirim Kuyruğu Onayı"))
				return;

			try
			{
				DatabaseFunctions.ProcessNotificationsAndLostItems();
				RefreshData();
				MessageBox.Show("Teslim tarihi yaklaşan ve gecikmiş ödünçler için bildirim kuyruğu güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnMarkSent_Click(object sender, EventArgs e)
		{
			DataRowView row = UiTheme.GetSelectedRow(dgvMailQueue);
			if (row == null)
			{
				MessageBox.Show("Lütfen gönderildi işaretlenecek e-posta kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string toEmail = Convert.ToString(row["ToEmail"]);
			string subject = Convert.ToString(row["Subject"]);
			if (!UiTheme.ConfirmAction(
				"Alıcı: " + toEmail + "\nKonu: " + subject + "\n\nBu e-posta kaydını gönderildi olarak işaretlemek istediğinize emin misiniz?",
				"Bildirim Onayı"))
				return;

			try
			{
				DatabaseFunctions.MarkMailSent(Convert.ToInt32(row["MailId"]));
				LoadMailQueue();
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
