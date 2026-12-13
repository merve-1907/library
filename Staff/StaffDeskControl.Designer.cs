namespace LibraryOtomation.Staff
{
	partial class StaffDeskControl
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
			this.pnlIssueLoan = new System.Windows.Forms.Panel();
			this.btnIssueLoan = new System.Windows.Forms.Button();
			this.cmbMembers = new System.Windows.Forms.ComboBox();
			this.btnFindMember = new System.Windows.Forms.Button();
			this.txtMemberSearch = new System.Windows.Forms.TextBox();
			this.lblMember = new System.Windows.Forms.Label();
			this.cmbAvailableCopies = new System.Windows.Forms.ComboBox();
			this.lblCopyPicker = new System.Windows.Forms.Label();
			this.txtBarcode = new System.Windows.Forms.TextBox();
			this.lblBarcode = new System.Windows.Forms.Label();
			this.lblIssueTitle = new System.Windows.Forms.Label();
			this.pnlLoanFilter = new System.Windows.Forms.Panel();
			this.chkOverdueOnly = new System.Windows.Forms.CheckBox();
			this.txtLoanFilter = new System.Windows.Forms.TextBox();
			this.lblLoanFilter = new System.Windows.Forms.Label();
			this.pnlReturnLoan = new System.Windows.Forms.Panel();
			this.btnRecallLoan = new System.Windows.Forms.Button();
			this.btnReturnLoan = new System.Windows.Forms.Button();
			this.txtDamageNote = new System.Windows.Forms.TextBox();
			this.lblDamageNote = new System.Windows.Forms.Label();
			this.chkReturnDamaged = new System.Windows.Forms.CheckBox();
			this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
			this.pnlIssueLoan.SuspendLayout();
			this.pnlLoanFilter.SuspendLayout();
			this.pnlReturnLoan.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlIssueLoan
			// 
			this.pnlIssueLoan.Controls.Add(this.btnIssueLoan);
			this.pnlIssueLoan.Controls.Add(this.cmbMembers);
			this.pnlIssueLoan.Controls.Add(this.btnFindMember);
			this.pnlIssueLoan.Controls.Add(this.txtMemberSearch);
			this.pnlIssueLoan.Controls.Add(this.lblMember);
			this.pnlIssueLoan.Controls.Add(this.cmbAvailableCopies);
			this.pnlIssueLoan.Controls.Add(this.lblCopyPicker);
			this.pnlIssueLoan.Controls.Add(this.txtBarcode);
			this.pnlIssueLoan.Controls.Add(this.lblBarcode);
			this.pnlIssueLoan.Controls.Add(this.lblIssueTitle);
			this.pnlIssueLoan.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlIssueLoan.Location = new System.Drawing.Point(0, 0);
			this.pnlIssueLoan.Name = "pnlIssueLoan";
			this.pnlIssueLoan.Size = new System.Drawing.Size(900, 134);
			this.pnlIssueLoan.TabIndex = 0;
			// 
			// btnIssueLoan
			// 
			this.btnIssueLoan.Location = new System.Drawing.Point(746, 84);
			this.btnIssueLoan.Name = "btnIssueLoan";
			this.btnIssueLoan.Size = new System.Drawing.Size(138, 34);
			this.btnIssueLoan.TabIndex = 9;
			this.btnIssueLoan.Text = "Ödünç Ver";
			this.btnIssueLoan.Click += new System.EventHandler(this.btnIssueLoan_Click);
			// 
			// cmbMembers
			// 
			this.cmbMembers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbMembers.FormattingEnabled = true;
			this.cmbMembers.Location = new System.Drawing.Point(456, 90);
			this.cmbMembers.Name = "cmbMembers";
			this.cmbMembers.Size = new System.Drawing.Size(276, 21);
			this.cmbMembers.TabIndex = 8;
			// 
			// btnFindMember
			// 
			this.btnFindMember.Location = new System.Drawing.Point(378, 86);
			this.btnFindMember.Name = "btnFindMember";
			this.btnFindMember.Size = new System.Drawing.Size(68, 28);
			this.btnFindMember.TabIndex = 7;
			this.btnFindMember.Text = "Bul";
			this.btnFindMember.Click += new System.EventHandler(this.btnFindMember_Click);
			// 
			// txtMemberSearch
			// 
			this.txtMemberSearch.Location = new System.Drawing.Point(16, 90);
			this.txtMemberSearch.Name = "txtMemberSearch";
			this.txtMemberSearch.Size = new System.Drawing.Size(354, 20);
			this.txtMemberSearch.TabIndex = 6;
			this.txtMemberSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMemberSearch_KeyDown);
			// 
			// lblMember
			// 
			this.lblMember.AutoSize = true;
			this.lblMember.Location = new System.Drawing.Point(14, 70);
			this.lblMember.Name = "lblMember";
			this.lblMember.Size = new System.Drawing.Size(195, 13);
			this.lblMember.TabIndex = 5;
			this.lblMember.Text = "Üye Ara (Ad / E-posta / Öğrenci No)";
			// 
			// cmbAvailableCopies
			// 
			this.cmbAvailableCopies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbAvailableCopies.FormattingEnabled = true;
			this.cmbAvailableCopies.Location = new System.Drawing.Point(456, 38);
			this.cmbAvailableCopies.Name = "cmbAvailableCopies";
			this.cmbAvailableCopies.Size = new System.Drawing.Size(428, 21);
			this.cmbAvailableCopies.TabIndex = 4;
			this.cmbAvailableCopies.SelectedIndexChanged += new System.EventHandler(this.cmbAvailableCopies_SelectedIndexChanged);
			// 
			// lblCopyPicker
			// 
			this.lblCopyPicker.AutoSize = true;
			this.lblCopyPicker.Location = new System.Drawing.Point(453, 18);
			this.lblCopyPicker.Name = "lblCopyPicker";
			this.lblCopyPicker.Size = new System.Drawing.Size(160, 13);
			this.lblCopyPicker.TabIndex = 3;
			this.lblCopyPicker.Text = "veya Raftaki/Rezerve Kopyayı Seç";
			// 
			// txtBarcode
			// 
			this.txtBarcode.Location = new System.Drawing.Point(150, 38);
			this.txtBarcode.Name = "txtBarcode";
			this.txtBarcode.Size = new System.Drawing.Size(296, 20);
			this.txtBarcode.TabIndex = 2;
			// 
			// lblBarcode
			// 
			this.lblBarcode.AutoSize = true;
			this.lblBarcode.Location = new System.Drawing.Point(14, 41);
			this.lblBarcode.Name = "lblBarcode";
			this.lblBarcode.Size = new System.Drawing.Size(80, 13);
			this.lblBarcode.TabIndex = 1;
			this.lblBarcode.Text = "Materyal Barkodu";
			// 
			// lblIssueTitle
			// 
			this.lblIssueTitle.AutoSize = true;
			this.lblIssueTitle.Location = new System.Drawing.Point(14, 12);
			this.lblIssueTitle.Name = "lblIssueTitle";
			this.lblIssueTitle.Size = new System.Drawing.Size(185, 13);
			this.lblIssueTitle.TabIndex = 0;
			this.lblIssueTitle.Text = "Yeni Ödünç Verme (Banko İşlemi)";
			// 
			// pnlLoanFilter
			// 
			this.pnlLoanFilter.Controls.Add(this.chkOverdueOnly);
			this.pnlLoanFilter.Controls.Add(this.txtLoanFilter);
			this.pnlLoanFilter.Controls.Add(this.lblLoanFilter);
			this.pnlLoanFilter.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlLoanFilter.Location = new System.Drawing.Point(0, 134);
			this.pnlLoanFilter.Name = "pnlLoanFilter";
			this.pnlLoanFilter.Size = new System.Drawing.Size(900, 46);
			this.pnlLoanFilter.TabIndex = 1;
			// 
			// chkOverdueOnly
			// 
			this.chkOverdueOnly.AutoSize = true;
			this.chkOverdueOnly.Location = new System.Drawing.Point(480, 14);
			this.chkOverdueOnly.Name = "chkOverdueOnly";
			this.chkOverdueOnly.Size = new System.Drawing.Size(172, 17);
			this.chkOverdueOnly.TabIndex = 2;
			this.chkOverdueOnly.Text = "Sadece gecikmişleri göster";
			this.chkOverdueOnly.UseVisualStyleBackColor = true;
			this.chkOverdueOnly.CheckedChanged += new System.EventHandler(this.LoanFilter_Changed);
			// 
			// txtLoanFilter
			// 
			this.txtLoanFilter.Location = new System.Drawing.Point(150, 12);
			this.txtLoanFilter.Name = "txtLoanFilter";
			this.txtLoanFilter.Size = new System.Drawing.Size(310, 20);
			this.txtLoanFilter.TabIndex = 1;
			this.txtLoanFilter.TextChanged += new System.EventHandler(this.LoanFilter_Changed);
			// 
			// lblLoanFilter
			// 
			this.lblLoanFilter.AutoSize = true;
			this.lblLoanFilter.Location = new System.Drawing.Point(14, 15);
			this.lblLoanFilter.Name = "lblLoanFilter";
			this.lblLoanFilter.Size = new System.Drawing.Size(120, 13);
			this.lblLoanFilter.TabIndex = 0;
			this.lblLoanFilter.Text = "Aktif Ödünçlerde Ara:";
			// 
			// pnlReturnLoan
			// 
			this.pnlReturnLoan.Controls.Add(this.btnRecallLoan);
			this.pnlReturnLoan.Controls.Add(this.btnReturnLoan);
			this.pnlReturnLoan.Controls.Add(this.txtDamageNote);
			this.pnlReturnLoan.Controls.Add(this.lblDamageNote);
			this.pnlReturnLoan.Controls.Add(this.chkReturnDamaged);
			this.pnlReturnLoan.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlReturnLoan.Location = new System.Drawing.Point(0, 504);
			this.pnlReturnLoan.Name = "pnlReturnLoan";
			this.pnlReturnLoan.Size = new System.Drawing.Size(900, 96);
			this.pnlReturnLoan.TabIndex = 3;
			// 
			// btnRecallLoan
			// 
			this.btnRecallLoan.Location = new System.Drawing.Point(692, 50);
			this.btnRecallLoan.Name = "btnRecallLoan";
			this.btnRecallLoan.Size = new System.Drawing.Size(192, 34);
			this.btnRecallLoan.TabIndex = 4;
			this.btnRecallLoan.Text = "Geri Çağır (Bildirim Gönder)";
			this.btnRecallLoan.Click += new System.EventHandler(this.btnRecallLoan_Click);
			// 
			// btnReturnLoan
			// 
			this.btnReturnLoan.Location = new System.Drawing.Point(16, 50);
			this.btnReturnLoan.Name = "btnReturnLoan";
			this.btnReturnLoan.Size = new System.Drawing.Size(186, 34);
			this.btnReturnLoan.TabIndex = 3;
			this.btnReturnLoan.Text = "Seçili Ödüncü İade Al";
			this.btnReturnLoan.Click += new System.EventHandler(this.btnReturnLoan_Click);
			// 
			// txtDamageNote
			// 
			this.txtDamageNote.Enabled = false;
			this.txtDamageNote.Location = new System.Drawing.Point(344, 14);
			this.txtDamageNote.Name = "txtDamageNote";
			this.txtDamageNote.Size = new System.Drawing.Size(540, 20);
			this.txtDamageNote.TabIndex = 2;
			// 
			// lblDamageNote
			// 
			this.lblDamageNote.AutoSize = true;
			this.lblDamageNote.Location = new System.Drawing.Point(244, 17);
			this.lblDamageNote.Name = "lblDamageNote";
			this.lblDamageNote.Size = new System.Drawing.Size(92, 13);
			this.lblDamageNote.TabIndex = 1;
			this.lblDamageNote.Text = "Hasar Açıklaması:";
			// 
			// chkReturnDamaged
			// 
			this.chkReturnDamaged.AutoSize = true;
			this.chkReturnDamaged.Location = new System.Drawing.Point(16, 16);
			this.chkReturnDamaged.Name = "chkReturnDamaged";
			this.chkReturnDamaged.Size = new System.Drawing.Size(210, 17);
			this.chkReturnDamaged.TabIndex = 0;
			this.chkReturnDamaged.Text = "İade sırasında hasar tespit edildi";
			this.chkReturnDamaged.UseVisualStyleBackColor = true;
			this.chkReturnDamaged.CheckedChanged += new System.EventHandler(this.chkReturnDamaged_CheckedChanged);
			// 
			// dgvActiveLoans
			// 
			this.dgvActiveLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvActiveLoans.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvActiveLoans.Location = new System.Drawing.Point(0, 180);
			this.dgvActiveLoans.Name = "dgvActiveLoans";
			this.dgvActiveLoans.Size = new System.Drawing.Size(900, 324);
			this.dgvActiveLoans.TabIndex = 2;
			// 
			// StaffDeskControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.dgvActiveLoans);
			this.Controls.Add(this.pnlReturnLoan);
			this.Controls.Add(this.pnlLoanFilter);
			this.Controls.Add(this.pnlIssueLoan);
			this.Name = "StaffDeskControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.pnlIssueLoan.ResumeLayout(false);
			this.pnlIssueLoan.PerformLayout();
			this.pnlLoanFilter.ResumeLayout(false);
			this.pnlLoanFilter.PerformLayout();
			this.pnlReturnLoan.ResumeLayout(false);
			this.pnlReturnLoan.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnlIssueLoan;
		private System.Windows.Forms.Label lblIssueTitle;
		private System.Windows.Forms.Label lblBarcode;
		private System.Windows.Forms.TextBox txtBarcode;
		private System.Windows.Forms.Label lblCopyPicker;
		private System.Windows.Forms.ComboBox cmbAvailableCopies;
		private System.Windows.Forms.Label lblMember;
		private System.Windows.Forms.TextBox txtMemberSearch;
		private System.Windows.Forms.Button btnFindMember;
		private System.Windows.Forms.ComboBox cmbMembers;
		private System.Windows.Forms.Button btnIssueLoan;
		private System.Windows.Forms.Panel pnlLoanFilter;
		private System.Windows.Forms.Label lblLoanFilter;
		private System.Windows.Forms.TextBox txtLoanFilter;
		private System.Windows.Forms.CheckBox chkOverdueOnly;
		private System.Windows.Forms.DataGridView dgvActiveLoans;
		private System.Windows.Forms.Panel pnlReturnLoan;
		private System.Windows.Forms.CheckBox chkReturnDamaged;
		private System.Windows.Forms.Label lblDamageNote;
		private System.Windows.Forms.TextBox txtDamageNote;
		private System.Windows.Forms.Button btnReturnLoan;
		private System.Windows.Forms.Button btnRecallLoan;
	}
}
