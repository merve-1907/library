namespace LibraryOtomation.Staff
{
	partial class StaffElectronicControl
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
			this.dgvElectronic = new System.Windows.Forms.DataGridView();
			this.pnlSearch = new System.Windows.Forms.Panel();
			this.btnSearch = new System.Windows.Forms.Button();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.pnlForm = new System.Windows.Forms.Panel();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.lblDescription = new System.Windows.Forms.Label();
			this.chkIsActive = new System.Windows.Forms.CheckBox();
			this.dtpEnd = new System.Windows.Forms.DateTimePicker();
			this.lblEndDate = new System.Windows.Forms.Label();
			this.dtpStart = new System.Windows.Forms.DateTimePicker();
			this.lblStartDate = new System.Windows.Forms.Label();
			this.txtAccessUrl = new System.Windows.Forms.TextBox();
			this.lblAccessUrl = new System.Windows.Forms.Label();
			this.cmbCategory = new System.Windows.Forms.ComboBox();
			this.lblCategory = new System.Windows.Forms.Label();
			this.cmbSubType = new System.Windows.Forms.ComboBox();
			this.lblSubType = new System.Windows.Forms.Label();
			this.txtIssn = new System.Windows.Forms.TextBox();
			this.lblIssn = new System.Windows.Forms.Label();
			this.txtYear = new System.Windows.Forms.TextBox();
			this.lblYear = new System.Windows.Forms.Label();
			this.txtPublisher = new System.Windows.Forms.TextBox();
			this.lblPublisher = new System.Windows.Forms.Label();
			this.txtAuthor = new System.Windows.Forms.TextBox();
			this.lblAuthor = new System.Windows.Forms.Label();
			this.txtTitle = new System.Windows.Forms.TextBox();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblFormTitle = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
			this.splitMain.Panel1.SuspendLayout();
			this.splitMain.Panel2.SuspendLayout();
			this.splitMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvElectronic)).BeginInit();
			this.pnlSearch.SuspendLayout();
			this.pnlForm.SuspendLayout();
			this.SuspendLayout();
			// 
			// splitMain
			// 
			this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitMain.Location = new System.Drawing.Point(0, 0);
			this.splitMain.Name = "splitMain";
			// 
			// splitMain.Panel1
			// 
			this.splitMain.Panel1.Controls.Add(this.dgvElectronic);
			this.splitMain.Panel1.Controls.Add(this.pnlSearch);
			// 
			// splitMain.Panel2
			// 
			this.splitMain.Panel2.Controls.Add(this.pnlForm);
			this.splitMain.Size = new System.Drawing.Size(900, 600);
			this.splitMain.SplitterDistance = 505;
			this.splitMain.TabIndex = 0;
			// 
			// dgvElectronic
			// 
			this.dgvElectronic.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvElectronic.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvElectronic.Location = new System.Drawing.Point(0, 50);
			this.dgvElectronic.Name = "dgvElectronic";
			this.dgvElectronic.Size = new System.Drawing.Size(505, 550);
			this.dgvElectronic.TabIndex = 1;
			this.dgvElectronic.SelectionChanged += new System.EventHandler(this.dgvElectronic_SelectionChanged);
			// 
			// pnlSearch
			// 
			this.pnlSearch.Controls.Add(this.btnSearch);
			this.pnlSearch.Controls.Add(this.txtSearch);
			this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSearch.Location = new System.Drawing.Point(0, 0);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new System.Drawing.Size(505, 50);
			this.pnlSearch.TabIndex = 0;
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(374, 10);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(118, 30);
			this.btnSearch.TabIndex = 1;
			this.btnSearch.Text = "E-Kaynak Ara";
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(12, 15);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(352, 20);
			this.txtSearch.TabIndex = 0;
			this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
			// 
			// pnlForm
			// 
			this.pnlForm.Controls.Add(this.btnDelete);
			this.pnlForm.Controls.Add(this.btnUpdate);
			this.pnlForm.Controls.Add(this.btnAdd);
			this.pnlForm.Controls.Add(this.txtDescription);
			this.pnlForm.Controls.Add(this.lblDescription);
			this.pnlForm.Controls.Add(this.chkIsActive);
			this.pnlForm.Controls.Add(this.dtpEnd);
			this.pnlForm.Controls.Add(this.lblEndDate);
			this.pnlForm.Controls.Add(this.dtpStart);
			this.pnlForm.Controls.Add(this.lblStartDate);
			this.pnlForm.Controls.Add(this.txtAccessUrl);
			this.pnlForm.Controls.Add(this.lblAccessUrl);
			this.pnlForm.Controls.Add(this.cmbCategory);
			this.pnlForm.Controls.Add(this.lblCategory);
			this.pnlForm.Controls.Add(this.cmbSubType);
			this.pnlForm.Controls.Add(this.lblSubType);
			this.pnlForm.Controls.Add(this.txtIssn);
			this.pnlForm.Controls.Add(this.lblIssn);
			this.pnlForm.Controls.Add(this.txtYear);
			this.pnlForm.Controls.Add(this.lblYear);
			this.pnlForm.Controls.Add(this.txtPublisher);
			this.pnlForm.Controls.Add(this.lblPublisher);
			this.pnlForm.Controls.Add(this.txtAuthor);
			this.pnlForm.Controls.Add(this.lblAuthor);
			this.pnlForm.Controls.Add(this.txtTitle);
			this.pnlForm.Controls.Add(this.lblTitle);
			this.pnlForm.Controls.Add(this.lblFormTitle);
			this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlForm.Location = new System.Drawing.Point(0, 0);
			this.pnlForm.Name = "pnlForm";
			this.pnlForm.Size = new System.Drawing.Size(391, 600);
			this.pnlForm.TabIndex = 0;
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(270, 548);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(108, 34);
			this.btnDelete.TabIndex = 26;
			this.btnDelete.Text = "Sil";
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.Location = new System.Drawing.Point(144, 548);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(118, 34);
			this.btnUpdate.TabIndex = 25;
			this.btnUpdate.Text = "Güncelle";
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(14, 548);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(122, 34);
			this.btnAdd.TabIndex = 24;
			this.btnAdd.Text = "Yeni Ekle";
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// txtDescription
			// 
			this.txtDescription.Location = new System.Drawing.Point(14, 488);
			this.txtDescription.Multiline = true;
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.Size = new System.Drawing.Size(364, 46);
			this.txtDescription.TabIndex = 23;
			// 
			// lblDescription
			// 
			this.lblDescription.AutoSize = true;
			this.lblDescription.Location = new System.Drawing.Point(12, 470);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new System.Drawing.Size(55, 13);
			this.lblDescription.TabIndex = 22;
			this.lblDescription.Text = "Açıklama";
			// 
			// chkIsActive
			// 
			this.chkIsActive.AutoSize = true;
			this.chkIsActive.Checked = true;
			this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkIsActive.Location = new System.Drawing.Point(14, 434);
			this.chkIsActive.Name = "chkIsActive";
			this.chkIsActive.Size = new System.Drawing.Size(128, 17);
			this.chkIsActive.TabIndex = 21;
			this.chkIsActive.Text = "Lisans / Erişim Aktif";
			this.chkIsActive.UseVisualStyleBackColor = true;
			// 
			// dtpEnd
			// 
			this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpEnd.Location = new System.Drawing.Point(202, 392);
			this.dtpEnd.Name = "dtpEnd";
			this.dtpEnd.Size = new System.Drawing.Size(176, 20);
			this.dtpEnd.TabIndex = 20;
			// 
			// lblEndDate
			// 
			this.lblEndDate.AutoSize = true;
			this.lblEndDate.Location = new System.Drawing.Point(200, 374);
			this.lblEndDate.Name = "lblEndDate";
			this.lblEndDate.Size = new System.Drawing.Size(70, 13);
			this.lblEndDate.TabIndex = 19;
			this.lblEndDate.Text = "Lisans Bitiş *";
			// 
			// dtpStart
			// 
			this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			this.dtpStart.Location = new System.Drawing.Point(14, 392);
			this.dtpStart.Name = "dtpStart";
			this.dtpStart.Size = new System.Drawing.Size(176, 20);
			this.dtpStart.TabIndex = 18;
			// 
			// lblStartDate
			// 
			this.lblStartDate.AutoSize = true;
			this.lblStartDate.Location = new System.Drawing.Point(12, 374);
			this.lblStartDate.Name = "lblStartDate";
			this.lblStartDate.Size = new System.Drawing.Size(96, 13);
			this.lblStartDate.TabIndex = 17;
			this.lblStartDate.Text = "Lisans Başlangıç *";
			// 
			// txtAccessUrl
			// 
			this.txtAccessUrl.Location = new System.Drawing.Point(14, 338);
			this.txtAccessUrl.Name = "txtAccessUrl";
			this.txtAccessUrl.Size = new System.Drawing.Size(364, 20);
			this.txtAccessUrl.TabIndex = 16;
			// 
			// lblAccessUrl
			// 
			this.lblAccessUrl.AutoSize = true;
			this.lblAccessUrl.Location = new System.Drawing.Point(12, 320);
			this.lblAccessUrl.Name = "lblAccessUrl";
			this.lblAccessUrl.Size = new System.Drawing.Size(96, 13);
			this.lblAccessUrl.TabIndex = 15;
			this.lblAccessUrl.Text = "Erişim URL Adresi *";
			// 
			// cmbCategory
			// 
			this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCategory.FormattingEnabled = true;
			this.cmbCategory.Location = new System.Drawing.Point(194, 286);
			this.cmbCategory.Name = "cmbCategory";
			this.cmbCategory.Size = new System.Drawing.Size(184, 21);
			this.cmbCategory.TabIndex = 14;
			// 
			// lblCategory
			// 
			this.lblCategory.AutoSize = true;
			this.lblCategory.Location = new System.Drawing.Point(192, 268);
			this.lblCategory.Name = "lblCategory";
			this.lblCategory.Size = new System.Drawing.Size(55, 13);
			this.lblCategory.TabIndex = 13;
			this.lblCategory.Text = "Kategori *";
			// 
			// cmbSubType
			// 
			this.cmbSubType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbSubType.FormattingEnabled = true;
			this.cmbSubType.Location = new System.Drawing.Point(14, 286);
			this.cmbSubType.Name = "cmbSubType";
			this.cmbSubType.Size = new System.Drawing.Size(168, 21);
			this.cmbSubType.TabIndex = 12;
			// 
			// lblSubType
			// 
			this.lblSubType.AutoSize = true;
			this.lblSubType.Location = new System.Drawing.Point(12, 268);
			this.lblSubType.Name = "lblSubType";
			this.lblSubType.Size = new System.Drawing.Size(64, 13);
			this.lblSubType.TabIndex = 11;
			this.lblSubType.Text = "Alt Tür *";
			// 
			// txtIssn
			// 
			this.txtIssn.Location = new System.Drawing.Point(194, 234);
			this.txtIssn.Name = "txtIssn";
			this.txtIssn.Size = new System.Drawing.Size(184, 20);
			this.txtIssn.TabIndex = 10;
			// 
			// lblIssn
			// 
			this.lblIssn.AutoSize = true;
			this.lblIssn.Location = new System.Drawing.Point(192, 216);
			this.lblIssn.Name = "lblIssn";
			this.lblIssn.Size = new System.Drawing.Size(68, 13);
			this.lblIssn.TabIndex = 9;
			this.lblIssn.Text = "ISBN / ISSN";
			// 
			// txtYear
			// 
			this.txtYear.Location = new System.Drawing.Point(14, 234);
			this.txtYear.Name = "txtYear";
			this.txtYear.Size = new System.Drawing.Size(168, 20);
			this.txtYear.TabIndex = 8;
			// 
			// lblYear
			// 
			this.lblYear.AutoSize = true;
			this.lblYear.Location = new System.Drawing.Point(12, 216);
			this.lblYear.Name = "lblYear";
			this.lblYear.Size = new System.Drawing.Size(48, 13);
			this.lblYear.TabIndex = 7;
			this.lblYear.Text = "Yayın Yılı";
			// 
			// txtPublisher
			// 
			this.txtPublisher.Location = new System.Drawing.Point(194, 182);
			this.txtPublisher.Name = "txtPublisher";
			this.txtPublisher.Size = new System.Drawing.Size(184, 20);
			this.txtPublisher.TabIndex = 6;
			// 
			// lblPublisher
			// 
			this.lblPublisher.AutoSize = true;
			this.lblPublisher.Location = new System.Drawing.Point(192, 164);
			this.lblPublisher.Name = "lblPublisher";
			this.lblPublisher.Size = new System.Drawing.Size(58, 13);
			this.lblPublisher.TabIndex = 5;
			this.lblPublisher.Text = "Sağlayıcı";
			// 
			// txtAuthor
			// 
			this.txtAuthor.Location = new System.Drawing.Point(14, 182);
			this.txtAuthor.Name = "txtAuthor";
			this.txtAuthor.Size = new System.Drawing.Size(168, 20);
			this.txtAuthor.TabIndex = 4;
			// 
			// lblAuthor
			// 
			this.lblAuthor.AutoSize = true;
			this.lblAuthor.Location = new System.Drawing.Point(12, 164);
			this.lblAuthor.Name = "lblAuthor";
			this.lblAuthor.Size = new System.Drawing.Size(80, 13);
			this.lblAuthor.TabIndex = 3;
			this.lblAuthor.Text = "Yazar / Kurum";
			// 
			// txtTitle
			// 
			this.txtTitle.Location = new System.Drawing.Point(14, 128);
			this.txtTitle.Name = "txtTitle";
			this.txtTitle.Size = new System.Drawing.Size(364, 20);
			this.txtTitle.TabIndex = 2;
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Location = new System.Drawing.Point(12, 110);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(82, 13);
			this.lblTitle.TabIndex = 1;
			this.lblTitle.Text = "E-Kaynak Adı *";
			// 
			// lblFormTitle
			// 
			this.lblFormTitle.AutoSize = true;
			this.lblFormTitle.Location = new System.Drawing.Point(12, 16);
			this.lblFormTitle.Name = "lblFormTitle";
			this.lblFormTitle.Size = new System.Drawing.Size(160, 13);
			this.lblFormTitle.TabIndex = 0;
			this.lblFormTitle.Text = "Elektronik Kaynak Detayları";
			// 
			// StaffElectronicControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.splitMain);
			this.Name = "StaffElectronicControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.splitMain.Panel1.ResumeLayout(false);
			this.splitMain.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
			this.splitMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvElectronic)).EndInit();
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.pnlForm.ResumeLayout(false);
			this.pnlForm.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.SplitContainer splitMain;
		private System.Windows.Forms.Panel pnlSearch;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.Button btnSearch;
		private System.Windows.Forms.DataGridView dgvElectronic;
		private System.Windows.Forms.Panel pnlForm;
		private System.Windows.Forms.Label lblFormTitle;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.TextBox txtTitle;
		private System.Windows.Forms.Label lblAuthor;
		private System.Windows.Forms.TextBox txtAuthor;
		private System.Windows.Forms.Label lblPublisher;
		private System.Windows.Forms.TextBox txtPublisher;
		private System.Windows.Forms.Label lblYear;
		private System.Windows.Forms.TextBox txtYear;
		private System.Windows.Forms.Label lblIssn;
		private System.Windows.Forms.TextBox txtIssn;
		private System.Windows.Forms.Label lblSubType;
		private System.Windows.Forms.ComboBox cmbSubType;
		private System.Windows.Forms.Label lblCategory;
		private System.Windows.Forms.ComboBox cmbCategory;
		private System.Windows.Forms.Label lblAccessUrl;
		private System.Windows.Forms.TextBox txtAccessUrl;
		private System.Windows.Forms.Label lblStartDate;
		private System.Windows.Forms.DateTimePicker dtpStart;
		private System.Windows.Forms.Label lblEndDate;
		private System.Windows.Forms.DateTimePicker dtpEnd;
		private System.Windows.Forms.CheckBox chkIsActive;
		private System.Windows.Forms.Label lblDescription;
		private System.Windows.Forms.TextBox txtDescription;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnDelete;
	}
}
