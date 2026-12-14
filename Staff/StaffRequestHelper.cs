using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace LibraryOtomation.Staff
{
	/// <summary>
	/// Shared UI formatting, confirmation, and action handlers for ResourceRequests
	/// used by both StaffDeskSupportControl and StaffPurchasingControl.
	/// </summary>
	internal static class StaffRequestHelper
	{
		private sealed class StatusTransitionMeta
		{
			public string DialogTitle { get; set; }
			public string ConfirmPrompt { get; set; }
			public string SuccessMessage { get; set; }
			public bool IsDanger { get; set; }
		}

		private static readonly Dictionary<string, StatusTransitionMeta> Transitions =
			new Dictionary<string, StatusTransitionMeta>(StringComparer.OrdinalIgnoreCase)
			{
				{
					"Onaylandi",
					new StatusTransitionMeta
					{
						DialogTitle = "Talep Onayı",
						ConfirmPrompt = "\"{0}\" kaynak talebini onaylamak ve üyeye bilgilendirme göndermek istediğinize emin misiniz?",
						SuccessMessage = "Kaynak talebi onaylandı.",
						IsDanger = false
					}
				},
				{
					"Reddedildi",
					new StatusTransitionMeta
					{
						DialogTitle = "Talep Reddetme Onayı",
						ConfirmPrompt = "\"{0}\" kaynak talebini reddetmek istediğinize emin misiniz?",
						SuccessMessage = "Kaynak talebi reddedildi.",
						IsDanger = true
					}
				},
				{
					"Tamamlandi",
					new StatusTransitionMeta
					{
						DialogTitle = "Talep Tamamlama Onayı",
						ConfirmPrompt = "\"{0}\" kaynak talebini tamamlandı olarak işaretlemek ve üyeye bildirmek istediğinize emin misiniz?",
						SuccessMessage = "Kaynak talebi tamamlandı olarak işaretlendi.",
						IsDanger = false
					}
				},
				{
					"Beklemede",
					new StatusTransitionMeta
					{
						DialogTitle = "Beklemeye Alma Onayı",
						ConfirmPrompt = "\"{0}\" kaynak talebini yeniden 'Beklemede' durumuna almak istiyor musunuz?",
						SuccessMessage = "Kaynak talebi 'Beklemede' durumuna alındı.",
						IsDanger = false
					}
				}
			};

		/// <summary>Populates the standard ResourceRequests status filter ComboBox.</summary>
		public static void PopulateStatusFilter(ComboBox combo)
		{
			if (combo == null) return;
			combo.Items.Clear();
			combo.Items.AddRange(new object[] { "Tümü", "Beklemede", "Onaylandi", "Reddedildi", "Satinalmada", "Tamamlandi" });
			combo.SelectedIndex = 0;
		}

		/// <summary>Returns the selected SQL status filter, or null when "Tümü" is selected.</summary>
		public static string GetStatusFilter(ComboBox combo)
		{
			if (combo == null || combo.SelectedItem == null)
				return null;

			string text = combo.SelectedItem.ToString();
			return string.Equals(text, "Tümü", StringComparison.OrdinalIgnoreCase) ? null : text;
		}

		/// <summary>Configures shared ResourceRequests columns including ISBN and Justification.</summary>
		public static void ConfigureGrid(DataGridView grid)
		{
			UiTheme.ConfigureColumns(grid, new[]
			{
				new UiTheme.ColumnSpec("Title", "Kaynak Adı", 180F),
				new UiTheme.ColumnSpec("Author", "Yazar", 120F),
				new UiTheme.ColumnSpec("Publisher", "Yayınevi", 110F),
				new UiTheme.ColumnSpec("ISBN_ISSN", "ISBN / ISSN", 110F),
				new UiTheme.ColumnSpec("RequestedBy", "Talep Eden", 120F),
				new UiTheme.ColumnSpec("SuggestedType", "Tür", 75F),
				new UiTheme.ColumnSpec("Status", "Durum", 88F),
				new UiTheme.ColumnSpec("Justification", "Gerekçe", 180F),
				new UiTheme.ColumnSpec("CreatedAt", "Tarih", 110F, "dd.MM.yyyy HH:mm")
			});
		}

		/// <summary>Validates selection, confirms transition, updates DB status, and invokes refresh.</summary>
		public static void ExecuteStatusChange(DataGridView grid, string targetStatus, Action onChanged)
		{
			DataRowView row = UiTheme.GetSelectedRow(grid);
			if (row == null)
			{
				MessageBox.Show("Lütfen işlem yapmak istediğiniz kaynak talebini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string currentStatus = Convert.ToString(row["Status"]);
			if (string.Equals(currentStatus, targetStatus, StringComparison.OrdinalIgnoreCase))
			{
				MessageBox.Show("Bu kaynak talebi zaten '" + currentStatus + "' durumunda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			StatusTransitionMeta meta;
			if (!Transitions.TryGetValue(targetStatus, out meta))
				throw new ArgumentOutOfRangeException("targetStatus", "Bilinmeyen kaynak talebi durumu.");

			string title = Convert.ToString(row["Title"]);
			string prompt = string.Format(meta.ConfirmPrompt, title);
			bool confirmed = meta.IsDanger
				? UiTheme.ConfirmDanger(prompt, meta.DialogTitle)
				: UiTheme.ConfirmAction(prompt, meta.DialogTitle);
			if (!confirmed)
				return;

			try
			{
				DatabaseFunctions.UpdateResourceRequestStatus(Convert.ToInt32(row["RequestId"]), targetStatus);
				if (onChanged != null)
					onChanged();
				MessageBox.Show(meta.SuccessMessage, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		/// <summary>Validates selection, confirms deletion, removes the request, and invokes refresh.</summary>
		public static void ExecuteDelete(DataGridView grid, Action onChanged)
		{
			DataRowView row = UiTheme.GetSelectedRow(grid);
			if (row == null)
			{
				MessageBox.Show("Lütfen silmek istediğiniz kaynak talebini seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			string title = Convert.ToString(row["Title"]);
			if (!UiTheme.ConfirmDanger(
				"\"" + title + "\" kaynak talebini kalıcı olarak silmek istediğinize emin misiniz?",
				"Talep Silme Onayı"))
				return;

			try
			{
				DatabaseFunctions.DeleteResourceRequestByStaff(Convert.ToInt32(row["RequestId"]));
				if (onChanged != null)
					onChanged();
				MessageBox.Show("Kaynak talebi silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(DatabaseFunctions.GetErrorMessage(ex), "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
