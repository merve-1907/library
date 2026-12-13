namespace LibraryOtomation.Staff
{
	partial class StaffArchiveControl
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
			this.dgvArchive = new System.Windows.Forms.DataGridView();
			this.pnlSearch = new System.Windows.Forms.Panel();
			this.btnSearch = new System.Windows.Forms.Button();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.pnlForm = new System.Windows.Forms.Panel();
			this.btnDelete = new System.Windows.Forms.Button();
			this.btnUpdate = new System.Windows.Forms.Button();
			this.btnAdd = new System.Windows.Forms.Button();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.lblDescription = new System.Windows.Forms.Label();
			this.txtDigitalPath = new System.Windows.Forms.TextBox();
			this.lblDigitalPath = new System.Windows.Forms.Label();
			this.txtLocation = new System.Windows.Forms.TextBox();
			this.lblLocation = new System.Windows.Forms.Label();
			this.cmbAccess = new System.Windows.Forms.ComboBox();
			this.lblAccess = new System.Windows.Forms.Label();
			this.txtDocDate = new System.Windows.Forms.TextBox();
			this.lblDocDate = new System.Windows.Forms.Label();
			this.txtCollection = new System.Windows.Forms.TextBox();
			this.lblCollection = new System.Windows.Forms.Label();
			this.cmbCategory = new System.Windows.Forms.ComboBox();
			this.lblCategory = new System.Windows.Forms.Label();
			this.txtYear = new System.Windows.Forms.TextBox();
			this.lblYear = new System.Windows.Forms.Label();
			this.txtPublisher = new System.Windows.Forms.TextBox();
			this.lblPublisher = new System.Windows.Forms.Label();
			this.txtAuthor = new System.Windows.Forms.TextBox();
			this.lblAuthor = new System.Windows.Forms.Label();
			this.txtArchiveCode = new System.Windows.Forms.TextBox();
			this.lblArchiveCode = new System.Windows.Forms.Label();
			this.txtTitle = new System.Windows.Forms.TextBox();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblFormTitle = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
			this.splitMain.Panel1.SuspendLayout();
			this.splitMain.Panel2.SuspendLayout();
			this.splitMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvArchive)).BeginInit();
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
			this.splitMain.Panel1.Controls.Add(this.dgvArchive);
			this.splitMain.Panel1.Controls.Add(this.pnlSearch);
			// 
			// splitMain.Panel2
			// 
			this.splitMain.Panel2.Controls.Add(this.pnlForm);
			this.splitMain.Size = new System.Drawing.Size(900, 600);
			this.splitMain.SplitterDistance = 510;
			this.splitMain.TabIndex = 0;
			// 
			// dgvArchive
			// 
			this.dgvArchive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvArchive.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvArchive.Location = new System.Drawing.Point(0, 50);
			this.dgvArchive.Name = "dgvArchive";
			this.dgvArchive.Size = new System.Drawing.Size(510, 550);
			this.dgvArchive.TabIndex = 1;
			this.dgvArchive.SelectionChanged += new System.EventHandler(this.dgvArchive_SelectionChanged);
			// 
			// pnlSearch
			// 
			this.pnlSearch.Controls.Add(this.btnSearch);
			this.pnlSearch.Controls.Add(this.txtSearch);
			this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSearch.Location = new System.Drawing.Point(0, 0);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new System.Drawing.Size(510, 50);
			this.pnlSearch.TabIndex = 0;
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(378, 10);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(118, 30);
			this.btnSearch.TabIndex = 1;
			this.btnSearch.Text = "Arşivde Ara";
			this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(12, 15);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(356, 20);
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
			this.pnlForm.Controls.Add(this.txtDigitalPath);
			this.pnlForm.Controls.Add(this.lblDigitalPath);
			this.pnlForm.Controls.Add(this.txtLocation);
			this.pnlForm.Controls.Add(this.lblLocation);
			this.pnlForm.Controls.Add(this.cmbAccess);
			this.pnlForm.Controls.Add(this.lblAccess);
			this.pnlForm.Controls.Add(this.txtDocDate);
			this.pnlForm.Controls.Add(this.lblDocDate);
			this.pnlForm.Controls.Add(this.txtCollection);
			this.pnlForm.Controls.Add(this.lblCollection);
			this.pnlForm.Controls.Add(this.cmbCategory);
			this.pnlForm.Controls.Add(this.lblCategory);
			this.pnlForm.Controls.Add(this.txtYear);
			this.pnlForm.Controls.Add(this.lblYear);
			this.pnlForm.Controls.Add(this.txtPublisher);
			this.pnlForm.Controls.Add(this.lblPublisher);
			this.pnlForm.Controls.Add(this.txtAuthor);
			this.pnlForm.Controls.Add(this.lblAuthor);
			this.pnlForm.Controls.Add(this.txtArchiveCode);
			this.pnlForm.Controls.Add(this.lblArchiveCode);
			this.pnlForm.Controls.Add(this.txtTitle);
			this.pnlForm.Controls.Add(this.lblTitle);
			this.pnlForm.Controls.Add(this.lblFormTitle);
			this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlForm.Location = new System.Drawing.Point(0, 0);
			this.pnlForm.Name = "pnlForm";
			this.pnlForm.Size = new System.Drawing.Size(386, 600);
			this.pnlForm.TabIndex = 0;
			// 
			// btnDelete
			// 
			this.btnDelete.Location = new System.Drawing.Point(264, 548);
			this.btnDelete.Name = "btnDelete";
			this.btnDelete.Size = new System.Drawing.Size(108, 34);
			this.btnDelete.TabIndex = 27;
			this.btnDelete.Text = "Sil";
			this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
			// 
			// btnUpdate
			// 
			this.btnUpdate.Location = new System.Drawing.Point(140, 548);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(116, 34);
			this.btnUpdate.TabIndex = 26;
			this.btnUpdate.Text = "Güncelle";
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			// 
			// btnAdd
			// 
			this.btnAdd.Location = new System.Drawing.Point(14, 548);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(118, 34);
			this.btnAdd.TabIndex = 25;
			this.btnAdd.Text = "Yeni Ekle";
			this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
			// 
			// txtDescription
			// 
			this.txtDescription.Location = new System.Drawing.Point(14, 488);
			this.txtDescription.Multiline = true;
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.Size = new System.Drawing.Size(358, 46);
			this.txtDescription.TabIndex = 24;
			// 
			// lblDescription
			// 
			this.lblDescription.AutoSize = true;
			this.lblDescription.Location = new System.Drawing.Point(12, 470);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new System.Drawing.Size(55, 13);
			this.lblDescription.TabIndex = 23;
			this.lblDescription.Text = "Açıklama";
			// 
			// txtDigitalPath
			// 
			this.txtDigitalPath.Location = new System.Drawing.Point(14, 440);
			this.txtDigitalPath.Name = "txtDigitalPath";
			this.txtDigitalPath.Size = new System.Drawing.Size(358, 20);
			this.txtDigitalPath.TabIndex = 22;
			// 
			// lblDigitalPath
			// 
			this.lblDigitalPath.AutoSize = true;
			this.lblDigitalPath.Location = new System.Drawing.Point(12, 422);
			this.lblDigitalPath.Name = "lblDigitalPath";
			this.lblDigitalPath.Size = new System.Drawing.Size(102, 13);
			this.lblDigitalPath.TabIndex = 21;
			this.lblDigitalPath.Text = "Dijital Dosya Yolu";
			// 
			// txtLocation
			// 
			this.txtLocation.Location = new System.Drawing.Point(14, 392);
			this.txtLocation.Name = "txtLocation";
			this.txtLocation.Size = new System.Drawing.Size(358, 20);
			this.txtLocation.TabIndex = 20;
			// 
			// lblLocation
			// 
			this.lblLocation.AutoSize = true;
			this.lblLocation.Location = new System.Drawing.Point(12, 374);
			this.lblLocation.Name = "lblLocation";
			this.lblLocation.Size = new System.Drawing.Size(128, 13);
			this.lblLocation.TabIndex = 19;
			this.lblLocation.Text = "Fiziksel Konum (Dolap/Kutu)";
			// 
			// cmbAccess
			// 
			this.cmbAccess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbAccess.FormattingEnabled = true;
			this.cmbAccess.Location = new System.Drawing.Point(188, 342);
			this.cmbAccess.Name = "cmbAccess";
			this.cmbAccess.Size = new System.Drawing.Size(184, 21);
			this.cmbAccess.TabIndex = 18;
			// 
			// lblAccess
			// 
			this.lblAccess.AutoSize = true;
			this.lblAccess.Location = new System.Drawing.Point(186, 324);
			this.lblAccess.Name = "lblAccess";
			this.lblAccess.Size = new System.Drawing.Size(78, 13);
			this.lblAccess.TabIndex = 17;
			this.lblAccess.Text = "Erişim Koşulu";
			// 
			// txtDocDate
			// 
			this.txtDocDate.Location = new System.Drawing.Point(14, 342);
			this.txtDocDate.Name = "txtDocDate";
			this.txtDocDate.Size = new System.Drawing.Size(164, 20);
			this.txtDocDate.TabIndex = 16;
			// 
			// lblDocDate
			// 
			this.lblDocDate.AutoSize = true;
			this.lblDocDate.Location = new System.Drawing.Point(12, 324);
			this.lblDocDate.Name = "lblDocDate";
			this.lblDocDate.Size = new System.Drawing.Size(76, 13);
			this.lblDocDate.TabIndex = 15;
			this.lblDocDate.Text = "Belge Tarihi";
			// 
			// txtCollection
			// 
			this.txtCollection.Location = new System.Drawing.Point(14, 294);
			this.txtCollection.Name = "txtCollection";
			this.txtCollection.Size = new System.Drawing.Size(358, 20);
			this.txtCollection.TabIndex = 14;
			// 
			// lblCollection
			// 
			this.lblCollection.AutoSize = true;
			this.lblCollection.Location = new System.Drawing.Point(12, 276);
			this.lblCollection.Name = "lblCollection";
			this.lblCollection.Size = new System.Drawing.Size(96, 13);
			this.lblCollection.TabIndex = 13;
			this.lblCollection.Text = "Koleksiyon Adı *";
			// 
			// cmbCategory
			// 
			this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCategory.FormattingEnabled = true;
			this.cmbCategory.Location = new System.Drawing.Point(188, 246);
			this.cmbCategory.Name = "cmbCategory";
			this.cmbCategory.Size = new System.Drawing.Size(184, 21);
			this.cmbCategory.TabIndex = 12;
			// 
			// lblCategory
			// 
			this.lblCategory.AutoSize = true;
			this.lblCategory.Location = new System.Drawing.Point(186, 228);
			this.lblCategory.Name = "lblCategory";
			this.lblCategory.Size = new System.Drawing.Size(55, 13);
			this.lblCategory.TabIndex = 11;
			this.lblCategory.Text = "Kategori *";
			// 
			// txtYear
			// 
			this.txtYear.Location = new System.Drawing.Point(14, 246);
			this.txtYear.Name = "txtYear";
			this.txtYear.Size = new System.Drawing.Size(164, 20);
			this.txtYear.TabIndex = 10;
			// 
			// lblYear
			// 
			this.lblYear.AutoSize = true;
			this.lblYear.Location = new System.Drawing.Point(12, 228);
			this.lblYear.Name = "lblYear";
			this.lblYear.Size = new System.Drawing.Size(48, 13);
			this.lblYear.TabIndex = 9;
			this.lblYear.Text = "Yayın Yılı";
			// 
			// txtPublisher
			// 
			this.txtPublisher.Location = new System.Drawing.Point(188, 198);
			this.txtPublisher.Name = "txtPublisher";
			this.txtPublisher.Size = new System.Drawing.Size(184, 20);
			this.txtPublisher.TabIndex = 8;
			// 
			// lblPublisher
			// 
			this.lblPublisher.AutoSize = true;
			this.lblPublisher.Location = new System.Drawing.Point(186, 180);
			this.lblPublisher.Name = "lblPublisher";
			this.lblPublisher.Size = new System.Drawing.Size(78, 13);
			this.lblPublisher.TabIndex = 7;
			this.lblPublisher.Text = "Kurum / Birim";
			// 
			// txtAuthor
			// 
			this.txtAuthor.Location = new System.Drawing.Point(14, 198);
			this.txtAuthor.Name = "txtAuthor";
			this.txtAuthor.Size = new System.Drawing.Size(164, 20);
			this.txtAuthor.TabIndex = 6;
			// 
			// lblAuthor
			// 
			this.lblAuthor.AutoSize = true;
			this.lblAuthor.Location = new System.Drawing.Point(12, 180);
			this.lblAuthor.Name = "lblAuthor";
			this.lblAuthor.Size = new System.Drawing.Size(80, 13);
			this.lblAuthor.TabIndex = 5;
			this.lblAuthor.Text = "Hazırlayan / Yazar";
			// 
			// txtArchiveCode
			// 
			this.txtArchiveCode.Location = new System.Drawing.Point(14, 150);
			this.txtArchiveCode.Name = "txtArchiveCode";
			this.txtArchiveCode.Size = new System.Drawing.Size(358, 20);
			this.txtArchiveCode.TabIndex = 4;
			// 
			// lblArchiveCode
			// 
			this.lblArchiveCode.AutoSize = true;
			this.lblArchiveCode.Location = new System.Drawing.Point(12, 132);
			this.lblArchiveCode.Name = "lblArchiveCode";
			this.lblArchiveCode.Size = new System.Drawing.Size(72, 13);
			this.lblArchiveCode.TabIndex = 3;
			this.lblArchiveCode.Text = "Arşiv Kodu *";
			// 
			// txtTitle
			// 
			this.txtTitle.Location = new System.Drawing.Point(14, 102);
			this.txtTitle.Name = "txtTitle";
			this.txtTitle.Size = new System.Drawing.Size(358, 20);
			this.txtTitle.TabIndex = 2;
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Location = new System.Drawing.Point(12, 84);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(74, 13);
			this.lblTitle.TabIndex = 1;
			this.lblTitle.Text = "Belge Adı *";
			// 
			// lblFormTitle
			// 
			this.lblFormTitle.AutoSize = true;
			this.lblFormTitle.Location = new System.Drawing.Point(12, 16);
			this.lblFormTitle.Name = "lblFormTitle";
			this.lblFormTitle.Size = new System.Drawing.Size(145, 13);
			this.lblFormTitle.TabIndex = 0;
			this.lblFormTitle.Text = "Arşiv Belgesi Detayları";
			// 
			// StaffArchiveControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.splitMain);
			this.Name = "StaffArchiveControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.splitMain.Panel1.ResumeLayout(false);
			this.splitMain.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
			this.splitMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvArchive)).EndInit();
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
		private System.Windows.Forms.DataGridView dgvArchive;
		private System.Windows.Forms.Panel pnlForm;
		private System.Windows.Forms.Label lblFormTitle;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.TextBox txtTitle;
		private System.Windows.Forms.Label lblArchiveCode;
		private System.Windows.Forms.TextBox txtArchiveCode;
		private System.Windows.Forms.Label lblAuthor;
		private System.Windows.Forms.TextBox txtAuthor;
		private System.Windows.Forms.Label lblPublisher;
		private System.Windows.Forms.TextBox txtPublisher;
		private System.Windows.Forms.Label lblYear;
		private System.Windows.Forms.TextBox txtYear;
		private System.Windows.Forms.Label lblCategory;
		private System.Windows.Forms.ComboBox cmbCategory;
		private System.Windows.Forms.Label lblCollection;
		private System.Windows.Forms.TextBox txtCollection;
		private System.Windows.Forms.Label lblDocDate;
		private System.Windows.Forms.TextBox txtDocDate;
		private System.Windows.Forms.Label lblAccess;
		private System.Windows.Forms.ComboBox cmbAccess;
		private System.Windows.Forms.Label lblLocation;
		private System.Windows.Forms.TextBox txtLocation;
		private System.Windows.Forms.Label lblDigitalPath;
		private System.Windows.Forms.TextBox txtDigitalPath;
		private System.Windows.Forms.Label lblDescription;
		private System.Windows.Forms.TextBox txtDescription;
		private System.Windows.Forms.Button btnAdd;
		private System.Windows.Forms.Button btnUpdate;
		private System.Windows.Forms.Button btnDelete;
	}
}
