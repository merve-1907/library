using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace LibraryOtomation
{
	/// <summary>
	/// Central Warm Library Wood &amp; Parchment design tokens and WinForms styling helpers.
	/// Keep all visual changes consistent across forms through this class.
	/// </summary>
	internal static class UiTheme
	{
		// Palette: Warm Library Wood & Parchment
		public static readonly Color WalnutDark = Color.FromArgb(62, 39, 35);      // #3E2723
		public static readonly Color OakMedium = Color.FromArgb(93, 64, 55);       // #5D4037
		public static readonly Color WarmCedar = Color.FromArgb(141, 85, 36);      // #8D5524
		public static readonly Color CedarHover = Color.FromArgb(165, 105, 54);    // #A56936
		public static readonly Color CedarPressed = Color.FromArgb(115, 68, 28);   // #73441C
		public static readonly Color ParchmentBg = Color.FromArgb(247, 241, 229);  // #F7F1E5
		public static readonly Color CreamCard = Color.FromArgb(255, 253, 248);    // #FFFDF8
		public static readonly Color LinenAlt = Color.FromArgb(239, 230, 213);     // #EFE6D5
		public static readonly Color LinenRow = Color.FromArgb(250, 245, 236);     // #FAF5EC
		public static readonly Color TanBorder = Color.FromArgb(215, 199, 178);    // #D7C7B2
		public static readonly Color InkDark = Color.FromArgb(44, 30, 22);         // #2C1E16
		public static readonly Color InkMuted = Color.FromArgb(109, 91, 79);       // #6D5B4F
		public static readonly Color LightCream = Color.FromArgb(255, 253, 248);   // #FFFDF8

		// Semantic status colors
		public static readonly Color ForestGreen = Color.FromArgb(46, 111, 64);    // #2E6F40
		public static readonly Color AmberOchre = Color.FromArgb(184, 115, 51);    // #B87333
		public static readonly Color MahoganyRed = Color.FromArgb(158, 59, 51);    // #9E3B33
		public static readonly Color MahoganyHover = Color.FromArgb(180, 74, 65);  // #B44A41

		// Typography
		public static readonly Font TitleFont = new Font("Segoe UI", 15F, FontStyle.Bold);
		public static readonly Font SectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
		public static readonly Font BodyFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
		public static readonly Font ButtonFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
		public static readonly Font GridHeaderFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
		public static readonly Font SmallFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);

		public static void ApplyFormBase(Form form)
		{
			if (form == null) return;
			form.BackColor = ParchmentBg;
			form.ForeColor = InkDark;
			form.Font = BodyFont;
		}

		public static void StylePrimaryButton(Button button)
		{
			if (button == null) return;
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = CedarHover;
			button.FlatAppearance.MouseDownBackColor = CedarPressed;
			button.BackColor = WarmCedar;
			button.ForeColor = LightCream;
			button.Font = ButtonFont;
			button.Cursor = Cursors.Hand;
			button.UseVisualStyleBackColor = false;
		}

		public static void StyleSecondaryButton(Button button)
		{
			if (button == null) return;
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 1;
			button.FlatAppearance.BorderColor = TanBorder;
			button.FlatAppearance.MouseOverBackColor = LinenAlt;
			button.FlatAppearance.MouseDownBackColor = TanBorder;
			button.BackColor = CreamCard;
			button.ForeColor = WalnutDark;
			button.Font = ButtonFont;
			button.Cursor = Cursors.Hand;
			button.UseVisualStyleBackColor = false;
		}

		public static void StyleDangerButton(Button button)
		{
			if (button == null) return;
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = MahoganyHover;
			button.FlatAppearance.MouseDownBackColor = WalnutDark;
			button.BackColor = MahoganyRed;
			button.ForeColor = LightCream;
			button.Font = ButtonFont;
			button.Cursor = Cursors.Hand;
			button.UseVisualStyleBackColor = false;
		}

		public static void StyleSidebarButton(Button button, bool isActive)
		{
			if (button == null) return;
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = isActive ? WarmCedar : OakMedium;
			button.FlatAppearance.MouseDownBackColor = WarmCedar;
			button.BackColor = isActive ? WarmCedar : WalnutDark;
			button.ForeColor = LightCream;
			button.Font = isActive ? ButtonFont : BodyFont;
			button.TextAlign = ContentAlignment.MiddleLeft;
			button.Padding = new Padding(16, 0, 8, 0);
			button.Cursor = Cursors.Hand;
			button.UseVisualStyleBackColor = false;
		}

		public static void StyleCard(Panel panel)
		{
			if (panel == null) return;
			panel.BackColor = CreamCard;
			panel.ForeColor = InkDark;
			panel.BorderStyle = BorderStyle.None;
			panel.Paint -= CardPanel_Paint;
			panel.Paint += CardPanel_Paint;
			panel.Resize -= CardPanel_Resize;
			panel.Resize += CardPanel_Resize;
		}

		private static void CardPanel_Resize(object sender, EventArgs e)
		{
			Control ctrl = sender as Control;
			if (ctrl != null) ctrl.Invalidate();
		}

		private static void CardPanel_Paint(object sender, PaintEventArgs e)
		{
			Panel panel = sender as Panel;
			if (panel == null) return;
			Rectangle rect = new Rectangle(0, 0, panel.ClientSize.Width - 1, panel.ClientSize.Height - 1);
			using (Pen pen = new Pen(TanBorder, 1F))
			{
				e.Graphics.DrawRectangle(pen, rect);
			}
		}

		public static void StyleTextBox(TextBox textBox)
		{
			if (textBox == null) return;
			textBox.BackColor = CreamCard;
			textBox.ForeColor = InkDark;
			textBox.Font = BodyFont;
			textBox.BorderStyle = BorderStyle.FixedSingle;
		}

		public static void StyleComboBox(ComboBox comboBox)
		{
			if (comboBox == null) return;
			comboBox.BackColor = CreamCard;
			comboBox.ForeColor = InkDark;
			comboBox.Font = BodyFont;
			comboBox.FlatStyle = FlatStyle.Flat;
		}

		public static void StyleLinkLabel(LinkLabel link)
		{
			if (link == null) return;
			link.Font = BodyFont;
			link.LinkColor = WarmCedar;
			link.ActiveLinkColor = CedarHover;
			link.VisitedLinkColor = WarmCedar;
			link.LinkBehavior = LinkBehavior.HoverUnderline;
		}

		public static void StyleGrid(DataGridView grid)
		{
			if (grid == null) return;

			PropertyInfo dblBufferProp = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			if (dblBufferProp != null)
				dblBufferProp.SetValue(grid, true, null);

			grid.BackgroundColor = CreamCard;
			grid.BorderStyle = BorderStyle.FixedSingle;
			grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
			grid.GridColor = TanBorder;
			grid.EnableHeadersVisualStyles = false;
			grid.RowHeadersVisible = false;
			grid.AllowUserToAddRows = false;
			grid.AllowUserToDeleteRows = false;
			grid.AllowUserToResizeRows = false;
			grid.ReadOnly = true;
			grid.MultiSelect = false;
			grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			grid.RowTemplate.Height = 30;

			grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
			grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			grid.ColumnHeadersHeight = 34;
			grid.ColumnHeadersDefaultCellStyle.BackColor = OakMedium;
			grid.ColumnHeadersDefaultCellStyle.ForeColor = LightCream;
			grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
			grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = OakMedium;
			grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = LightCream;
			grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

			grid.DefaultCellStyle.BackColor = CreamCard;
			grid.DefaultCellStyle.ForeColor = InkDark;
			grid.DefaultCellStyle.Font = BodyFont;
			grid.DefaultCellStyle.SelectionBackColor = LinenAlt;
			grid.DefaultCellStyle.SelectionForeColor = InkDark;
			grid.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);

			grid.AlternatingRowsDefaultCellStyle.BackColor = LinenRow;
			grid.AlternatingRowsDefaultCellStyle.ForeColor = InkDark;
			grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = LinenAlt;
			grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = InkDark;
		}

		/// <summary>
		/// Hides TabControl headers at runtime so a sidebar can drive navigation
		/// while keeping tabs clickable in the Visual Studio Form Designer.
		/// </summary>
		public static void HideTabHeaders(TabControl tabControl)
		{
			if (tabControl == null) return;
			tabControl.Appearance = TabAppearance.FlatButtons;
			tabControl.ItemSize = new Size(0, 1);
			tabControl.SizeMode = TabSizeMode.Fixed;
			foreach (TabPage page in tabControl.TabPages)
			{
				page.BackColor = ParchmentBg;
				page.ForeColor = InkDark;
			}
		}

		public sealed class ColumnSpec
		{
			public string Name { get; set; }
			public string Header { get; set; }
			public float Weight { get; set; }
			public string Format { get; set; }

			public ColumnSpec(string name, string header, float weight = 100F, string format = null)
			{
				Name = name;
				Header = header;
				Weight = weight;
				Format = format;
			}
		}

		public static DataRowView GetSelectedRow(DataGridView grid)
		{
			if (grid == null || grid.CurrentRow == null)
				return null;
			return grid.CurrentRow.DataBoundItem as DataRowView;
		}

		public static void ConfigureColumns(DataGridView grid, ColumnSpec[] specs)
		{
			if (grid == null || grid.Columns.Count == 0 || specs == null)
				return;

			HashSet<string> visibleNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < specs.Length; i++)
				visibleNames.Add(specs[i].Name);

			foreach (DataGridViewColumn col in grid.Columns)
			{
				if (!visibleNames.Contains(col.Name))
					col.Visible = false;
			}

			for (int i = 0; i < specs.Length; i++)
			{
				ColumnSpec spec = specs[i];
				DataGridViewColumn col = grid.Columns[spec.Name];
				if (col == null) continue;

				col.Visible = true;
				col.HeaderText = spec.Header;
				col.DisplayIndex = i;
				col.FillWeight = spec.Weight;
				if (!string.IsNullOrEmpty(spec.Format))
					col.DefaultCellStyle.Format = spec.Format;
			}
		}

		public static bool ConfirmAction(string message, string title = "Onay")
		{
			return Confirm(message, title, MessageBoxIcon.Question);
		}

		public static bool ConfirmDanger(string message, string title = "Dikkat")
		{
			return Confirm(message, title, MessageBoxIcon.Warning);
		}

		private static bool Confirm(string message, string title, MessageBoxIcon icon)
		{
			return MessageBox.Show(
				message,
				title,
				MessageBoxButtons.YesNo,
				icon,
				MessageBoxDefaultButton.Button2) == DialogResult.Yes;
		}
	}
}
