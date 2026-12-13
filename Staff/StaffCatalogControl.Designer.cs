namespace LibraryOtomation.Staff
{
	partial class StaffCatalogControl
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
			this.dgvResources = new System.Windows.Forms.DataGridView();
			this.pnlResourceForm = new System.Windows.Forms.Panel();
			this.btnDeleteResource = new System.Windows.Forms.Button();
			this.btnUpdateResource = new System.Windows.Forms.Button();
			this.btnAddResource = new System.Windows.Forms.Button();
			this.txtResDesc = new System.Windows.Forms.TextBox();
			this.lblResDesc = new System.Windows.Forms.Label();
			this.txtResPrice = new System.Windows.Forms.TextBox();
			this.lblResPrice = new System.Windows.Forms.Label();
			this.cmbResCategory = new System.Windows.Forms.ComboBox();
			this.lblResCategory = new System.Windows.Forms.Label();
			this.txtResIsbn = new System.Windows.Forms.TextBox();
			this.lblResIsbn = new System.Windows.Forms.Label();
			this.txtResYear = new System.Windows.Forms.TextBox();
			this.lblResYear = new System.Windows.Forms.Label();
			this.txtResPublisher = new System.Windows.Forms.TextBox();
			this.lblResPublisher = new System.Windows.Forms.Label();
			this.txtResAuthor = new System.Windows.Forms.TextBox();
			this.lblResAuthor = new System.Windows.Forms.Label();
			this.txtResTitle = new System.Windows.Forms.TextBox();
			this.lblResTitle = new System.Windows.Forms.Label();
			this.lblResFormTitle = new System.Windows.Forms.Label();
			this.pnlResourceSearch = new System.Windows.Forms.Panel();
			this.btnAddCategory = new System.Windows.Forms.Button();
			this.txtNewCategory = new System.Windows.Forms.TextBox();
			this.btnResSearch = new System.Windows.Forms.Button();
			this.txtResSearch = new System.Windows.Forms.TextBox();
			this.dgvCopies = new System.Windows.Forms.DataGridView();
			this.pnlCopyForm = new System.Windows.Forms.Panel();
			this.btnDeleteCopy = new System.Windows.Forms.Button();
			this.btnUpdateCopy = new System.Windows.Forms.Button();
			this.btnAddCopy = new System.Windows.Forms.Button();
			this.chkCopyLoanable = new System.Windows.Forms.CheckBox();
			this.cmbCopyStatus = new System.Windows.Forms.ComboBox();
			this.lblCopyStatus = new System.Windows.Forms.Label();
			this.cmbCopyKind = new System.Windows.Forms.ComboBox();
			this.lblCopyKind = new System.Windows.Forms.Label();
			this.txtCopyShelf = new System.Windows.Forms.TextBox();
			this.lblCopyShelf = new System.Windows.Forms.Label();
			this.txtCopyBarcode = new System.Windows.Forms.TextBox();
			this.lblCopyBarcode = new System.Windows.Forms.Label();
			this.lblCopyFormTitle = new System.Windows.Forms.Label();
			this.pnlCopiesHeader = new System.Windows.Forms.Panel();
			this.lblCopiesHeader = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
			this.splitMain.Panel1.SuspendLayout();
			this.splitMain.Panel2.SuspendLayout();
			this.splitMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvResources)).BeginInit();
			this.pnlResourceForm.SuspendLayout();
			this.pnlResourceSearch.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvCopies)).BeginInit();
			this.pnlCopyForm.SuspendLayout();
			this.pnlCopiesHeader.SuspendLayout();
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
			this.splitMain.Panel1.Controls.Add(this.dgvResources);
			this.splitMain.Panel1.Controls.Add(this.pnlResourceForm);
			this.splitMain.Panel1.Controls.Add(this.pnlResourceSearch);
			// 
			// splitMain.Panel2
			// 
			this.splitMain.Panel2.Controls.Add(this.dgvCopies);
			this.splitMain.Panel2.Controls.Add(this.pnlCopyForm);
			this.splitMain.Panel2.Controls.Add(this.pnlCopiesHeader);
			this.splitMain.Size = new System.Drawing.Size(900, 600);
			this.splitMain.SplitterDistance = 500;
			this.splitMain.TabIndex = 0;
			// 
			// dgvResources
			// 
			this.dgvResources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvResources.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvResources.Location = new System.Drawing.Point(0, 82);
			this.dgvResources.Name = "dgvResources";
			this.dgvResources.Size = new System.Drawing.Size(500, 260);
			this.dgvResources.TabIndex = 1;
			this.dgvResources.SelectionChanged += new System.EventHandler(this.dgvResources_SelectionChanged);
			// 
			// pnlResourceForm
			// 
			this.pnlResourceForm.Controls.Add(this.btnDeleteResource);
			this.pnlResourceForm.Controls.Add(this.btnUpdateResource);
			this.pnlResourceForm.Controls.Add(this.btnAddResource);
			this.pnlResourceForm.Controls.Add(this.txtResDesc);
			this.pnlResourceForm.Controls.Add(this.lblResDesc);
			this.pnlResourceForm.Controls.Add(this.txtResPrice);
			this.pnlResourceForm.Controls.Add(this.lblResPrice);
			this.pnlResourceForm.Controls.Add(this.cmbResCategory);
			this.pnlResourceForm.Controls.Add(this.lblResCategory);
			this.pnlResourceForm.Controls.Add(this.txtResIsbn);
			this.pnlResourceForm.Controls.Add(this.lblResIsbn);
			this.pnlResourceForm.Controls.Add(this.txtResYear);
			this.pnlResourceForm.Controls.Add(this.lblResYear);
			this.pnlResourceForm.Controls.Add(this.txtResPublisher);
			this.pnlResourceForm.Controls.Add(this.lblResPublisher);
			this.pnlResourceForm.Controls.Add(this.txtResAuthor);
			this.pnlResourceForm.Controls.Add(this.lblResAuthor);
			this.pnlResourceForm.Controls.Add(this.txtResTitle);
			this.pnlResourceForm.Controls.Add(this.lblResTitle);
			this.pnlResourceForm.Controls.Add(this.lblResFormTitle);
			this.pnlResourceForm.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlResourceForm.Location = new System.Drawing.Point(0, 342);
			this.pnlResourceForm.Name = "pnlResourceForm";
			this.pnlResourceForm.Size = new System.Drawing.Size(500, 258);
			this.pnlResourceForm.TabIndex = 2;
			// 
			// btnDeleteResource
			// 
			this.btnDeleteResource.Location = new System.Drawing.Point(344, 214);
			this.btnDeleteResource.Name = "btnDeleteResource";
			this.btnDeleteResource.Size = new System.Drawing.Size(142, 32);
			this.btnDeleteResource.TabIndex = 19;
			this.btnDeleteResource.Text = "Seçiliyi Sil";
			this.btnDeleteResource.Click += new System.EventHandler(this.btnDeleteResource_Click);
			// 
			// btnUpdateResource
			// 
			this.btnUpdateResource.Location = new System.Drawing.Point(178, 214);
			this.btnUpdateResource.Name = "btnUpdateResource";
			this.btnUpdateResource.Size = new System.Drawing.Size(156, 32);
			this.btnUpdateResource.TabIndex = 18;
			this.btnUpdateResource.Text = "Seçiliyi Güncelle";
			this.btnUpdateResource.Click += new System.EventHandler(this.btnUpdateResource_Click);
			// 
			// btnAddResource
			// 
			this.btnAddResource.Location = new System.Drawing.Point(12, 214);
			this.btnAddResource.Name = "btnAddResource";
			this.btnAddResource.Size = new System.Drawing.Size(156, 32);
			this.btnAddResource.TabIndex = 17;
			this.btnAddResource.Text = "Yeni Kaynak Ekle";
			this.btnAddResource.Click += new System.EventHandler(this.btnAddResource_Click);
			// 
			// txtResDesc
			// 
			this.txtResDesc.Location = new System.Drawing.Point(12, 182);
			this.txtResDesc.Name = "txtResDesc";
			this.txtResDesc.Size = new System.Drawing.Size(474, 20);
			this.txtResDesc.TabIndex = 16;
			// 
			// lblResDesc
			// 
			this.lblResDesc.AutoSize = true;
			this.lblResDesc.Location = new System.Drawing.Point(10, 164);
			this.lblResDesc.Name = "lblResDesc";
			this.lblResDesc.Size = new System.Drawing.Size(55, 13);
			this.lblResDesc.TabIndex = 15;
			this.lblResDesc.Text = "Açıklama";
			// 
			// txtResPrice
			// 
			this.txtResPrice.Location = new System.Drawing.Point(378, 136);
			this.txtResPrice.Name = "txtResPrice";
			this.txtResPrice.Size = new System.Drawing.Size(108, 20);
			this.txtResPrice.TabIndex = 14;
			this.txtResPrice.Text = "0";
			// 
			// lblResPrice
			// 
			this.lblResPrice.AutoSize = true;
			this.lblResPrice.Location = new System.Drawing.Point(376, 118);
			this.lblResPrice.Name = "lblResPrice";
			this.lblResPrice.Size = new System.Drawing.Size(80, 13);
			this.lblResPrice.TabIndex = 13;
			this.lblResPrice.Text = "Tahmini Fiyat";
			// 
			// cmbResCategory
			// 
			this.cmbResCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbResCategory.FormattingEnabled = true;
			this.cmbResCategory.Location = new System.Drawing.Point(186, 136);
			this.cmbResCategory.Name = "cmbResCategory";
			this.cmbResCategory.Size = new System.Drawing.Size(180, 21);
			this.cmbResCategory.TabIndex = 12;
			// 
			// lblResCategory
			// 
			this.lblResCategory.AutoSize = true;
			this.lblResCategory.Location = new System.Drawing.Point(184, 118);
			this.lblResCategory.Name = "lblResCategory";
			this.lblResCategory.Size = new System.Drawing.Size(55, 13);
			this.lblResCategory.TabIndex = 11;
			this.lblResCategory.Text = "Kategori *";
			// 
			// txtResIsbn
			// 
			this.txtResIsbn.Location = new System.Drawing.Point(12, 136);
			this.txtResIsbn.Name = "txtResIsbn";
			this.txtResIsbn.Size = new System.Drawing.Size(162, 20);
			this.txtResIsbn.TabIndex = 10;
			// 
			// lblResIsbn
			// 
			this.lblResIsbn.AutoSize = true;
			this.lblResIsbn.Location = new System.Drawing.Point(10, 118);
			this.lblResIsbn.Name = "lblResIsbn";
			this.lblResIsbn.Size = new System.Drawing.Size(68, 13);
			this.lblResIsbn.TabIndex = 9;
			this.lblResIsbn.Text = "ISBN / ISSN";
			// 
			// txtResYear
			// 
			this.txtResYear.Location = new System.Drawing.Point(406, 88);
			this.txtResYear.Name = "txtResYear";
			this.txtResYear.Size = new System.Drawing.Size(80, 20);
			this.txtResYear.TabIndex = 8;
			// 
			// lblResYear
			// 
			this.lblResYear.AutoSize = true;
			this.lblResYear.Location = new System.Drawing.Point(404, 70);
			this.lblResYear.Name = "lblResYear";
			this.lblResYear.Size = new System.Drawing.Size(48, 13);
			this.lblResYear.TabIndex = 7;
			this.lblResYear.Text = "Yayın Yılı";
			// 
			// txtResPublisher
			// 
			this.txtResPublisher.Location = new System.Drawing.Point(214, 88);
			this.txtResPublisher.Name = "txtResPublisher";
			this.txtResPublisher.Size = new System.Drawing.Size(180, 20);
			this.txtResPublisher.TabIndex = 6;
			// 
			// lblResPublisher
			// 
			this.lblResPublisher.AutoSize = true;
			this.lblResPublisher.Location = new System.Drawing.Point(212, 70);
			this.lblResPublisher.Name = "lblResPublisher";
			this.lblResPublisher.Size = new System.Drawing.Size(48, 13);
			this.lblResPublisher.TabIndex = 5;
			this.lblResPublisher.Text = "Yayınevi";
			// 
			// txtResAuthor
			// 
			this.txtResAuthor.Location = new System.Drawing.Point(12, 88);
			this.txtResAuthor.Name = "txtResAuthor";
			this.txtResAuthor.Size = new System.Drawing.Size(190, 20);
			this.txtResAuthor.TabIndex = 4;
			// 
			// lblResAuthor
			// 
			this.lblResAuthor.AutoSize = true;
			this.lblResAuthor.Location = new System.Drawing.Point(10, 70);
			this.lblResAuthor.Name = "lblResAuthor";
			this.lblResAuthor.Size = new System.Drawing.Size(34, 13);
			this.lblResAuthor.TabIndex = 3;
			this.lblResAuthor.Text = "Yazar";
			// 
			// txtResTitle
			// 
			this.txtResTitle.Location = new System.Drawing.Point(12, 42);
			this.txtResTitle.Name = "txtResTitle";
			this.txtResTitle.Size = new System.Drawing.Size(474, 20);
			this.txtResTitle.TabIndex = 2;
			// 
			// lblResTitle
			// 
			this.lblResTitle.AutoSize = true;
			this.lblResTitle.Location = new System.Drawing.Point(10, 25);
			this.lblResTitle.Name = "lblResTitle";
			this.lblResTitle.Size = new System.Drawing.Size(74, 13);
			this.lblResTitle.TabIndex = 1;
			this.lblResTitle.Text = "Kaynak Adı *";
			// 
			// lblResFormTitle
			// 
			this.lblResFormTitle.AutoSize = true;
			this.lblResFormTitle.Location = new System.Drawing.Point(10, 6);
			this.lblResFormTitle.Name = "lblResFormTitle";
			this.lblResFormTitle.Size = new System.Drawing.Size(145, 13);
			this.lblResFormTitle.TabIndex = 0;
			this.lblResFormTitle.Text = "Fiziksel Kaynak Bilgileri";
			// 
			// pnlResourceSearch
			// 
			this.pnlResourceSearch.Controls.Add(this.btnAddCategory);
			this.pnlResourceSearch.Controls.Add(this.txtNewCategory);
			this.pnlResourceSearch.Controls.Add(this.btnResSearch);
			this.pnlResourceSearch.Controls.Add(this.txtResSearch);
			this.pnlResourceSearch.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlResourceSearch.Location = new System.Drawing.Point(0, 0);
			this.pnlResourceSearch.Name = "pnlResourceSearch";
			this.pnlResourceSearch.Size = new System.Drawing.Size(500, 82);
			this.pnlResourceSearch.TabIndex = 0;
			// 
			// btnAddCategory
			// 
			this.btnAddCategory.Location = new System.Drawing.Point(346, 44);
			this.btnAddCategory.Name = "btnAddCategory";
			this.btnAddCategory.Size = new System.Drawing.Size(140, 28);
			this.btnAddCategory.TabIndex = 3;
			this.btnAddCategory.Text = "Kategori Ekle";
			this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
			// 
			// txtNewCategory
			// 
			this.txtNewCategory.Location = new System.Drawing.Point(12, 48);
			this.txtNewCategory.Name = "txtNewCategory";
			this.txtNewCategory.Size = new System.Drawing.Size(324, 20);
			this.txtNewCategory.TabIndex = 2;
			// 
			// btnResSearch
			// 
			this.btnResSearch.Location = new System.Drawing.Point(346, 10);
			this.btnResSearch.Name = "btnResSearch";
			this.btnResSearch.Size = new System.Drawing.Size(140, 28);
			this.btnResSearch.TabIndex = 1;
			this.btnResSearch.Text = "Kaynak Ara";
			this.btnResSearch.Click += new System.EventHandler(this.btnResSearch_Click);
			// 
			// txtResSearch
			// 
			this.txtResSearch.Location = new System.Drawing.Point(12, 14);
			this.txtResSearch.Name = "txtResSearch";
			this.txtResSearch.Size = new System.Drawing.Size(324, 20);
			this.txtResSearch.TabIndex = 0;
			this.txtResSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtResSearch_KeyDown);
			// 
			// dgvCopies
			// 
			this.dgvCopies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvCopies.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvCopies.Location = new System.Drawing.Point(0, 42);
			this.dgvCopies.Name = "dgvCopies";
			this.dgvCopies.Size = new System.Drawing.Size(396, 300);
			this.dgvCopies.TabIndex = 1;
			this.dgvCopies.SelectionChanged += new System.EventHandler(this.dgvCopies_SelectionChanged);
			// 
			// pnlCopyForm
			// 
			this.pnlCopyForm.Controls.Add(this.btnDeleteCopy);
			this.pnlCopyForm.Controls.Add(this.btnUpdateCopy);
			this.pnlCopyForm.Controls.Add(this.btnAddCopy);
			this.pnlCopyForm.Controls.Add(this.chkCopyLoanable);
			this.pnlCopyForm.Controls.Add(this.cmbCopyStatus);
			this.pnlCopyForm.Controls.Add(this.lblCopyStatus);
			this.pnlCopyForm.Controls.Add(this.cmbCopyKind);
			this.pnlCopyForm.Controls.Add(this.lblCopyKind);
			this.pnlCopyForm.Controls.Add(this.txtCopyShelf);
			this.pnlCopyForm.Controls.Add(this.lblCopyShelf);
			this.pnlCopyForm.Controls.Add(this.txtCopyBarcode);
			this.pnlCopyForm.Controls.Add(this.lblCopyBarcode);
			this.pnlCopyForm.Controls.Add(this.lblCopyFormTitle);
			this.pnlCopyForm.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlCopyForm.Location = new System.Drawing.Point(0, 342);
			this.pnlCopyForm.Name = "pnlCopyForm";
			this.pnlCopyForm.Size = new System.Drawing.Size(396, 258);
			this.pnlCopyForm.TabIndex = 2;
			// 
			// btnDeleteCopy
			// 
			this.btnDeleteCopy.Location = new System.Drawing.Point(268, 214);
			this.btnDeleteCopy.Name = "btnDeleteCopy";
			this.btnDeleteCopy.Size = new System.Drawing.Size(116, 32);
			this.btnDeleteCopy.TabIndex = 12;
			this.btnDeleteCopy.Text = "Kopya Sil";
			this.btnDeleteCopy.Click += new System.EventHandler(this.btnDeleteCopy_Click);
			// 
			// btnUpdateCopy
			// 
			this.btnUpdateCopy.Location = new System.Drawing.Point(138, 214);
			this.btnUpdateCopy.Name = "btnUpdateCopy";
			this.btnUpdateCopy.Size = new System.Drawing.Size(120, 32);
			this.btnUpdateCopy.TabIndex = 11;
			this.btnUpdateCopy.Text = "Kopya Güncelle";
			this.btnUpdateCopy.Click += new System.EventHandler(this.btnUpdateCopy_Click);
			// 
			// btnAddCopy
			// 
			this.btnAddCopy.Location = new System.Drawing.Point(12, 214);
			this.btnAddCopy.Name = "btnAddCopy";
			this.btnAddCopy.Size = new System.Drawing.Size(116, 32);
			this.btnAddCopy.TabIndex = 10;
			this.btnAddCopy.Text = "Kopya Ekle";
			this.btnAddCopy.Click += new System.EventHandler(this.btnAddCopy_Click);
			// 
			// chkCopyLoanable
			// 
			this.chkCopyLoanable.AutoSize = true;
			this.chkCopyLoanable.Checked = true;
			this.chkCopyLoanable.CheckState = System.Windows.Forms.CheckState.Checked;
			this.chkCopyLoanable.Location = new System.Drawing.Point(12, 166);
			this.chkCopyLoanable.Name = "chkCopyLoanable";
			this.chkCopyLoanable.Size = new System.Drawing.Size(118, 17);
			this.chkCopyLoanable.TabIndex = 9;
			this.chkCopyLoanable.Text = "Ödünç Verilebilir";
			this.chkCopyLoanable.UseVisualStyleBackColor = true;
			// 
			// cmbCopyStatus
			// 
			this.cmbCopyStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCopyStatus.FormattingEnabled = true;
			this.cmbCopyStatus.Location = new System.Drawing.Point(202, 124);
			this.cmbCopyStatus.Name = "cmbCopyStatus";
			this.cmbCopyStatus.Size = new System.Drawing.Size(180, 21);
			this.cmbCopyStatus.TabIndex = 8;
			// 
			// lblCopyStatus
			// 
			this.lblCopyStatus.AutoSize = true;
			this.lblCopyStatus.Location = new System.Drawing.Point(200, 106);
			this.lblCopyStatus.Name = "lblCopyStatus";
			this.lblCopyStatus.Size = new System.Drawing.Size(42, 13);
			this.lblCopyStatus.TabIndex = 7;
			this.lblCopyStatus.Text = "Durum";
			// 
			// cmbCopyKind
			// 
			this.cmbCopyKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbCopyKind.FormattingEnabled = true;
			this.cmbCopyKind.Location = new System.Drawing.Point(12, 124);
			this.cmbCopyKind.Name = "cmbCopyKind";
			this.cmbCopyKind.Size = new System.Drawing.Size(180, 21);
			this.cmbCopyKind.TabIndex = 6;
			// 
			// lblCopyKind
			// 
			this.lblCopyKind.AutoSize = true;
			this.lblCopyKind.Location = new System.Drawing.Point(10, 106);
			this.lblCopyKind.Name = "lblCopyKind";
			this.lblCopyKind.Size = new System.Drawing.Size(75, 13);
			this.lblCopyKind.TabIndex = 5;
			this.lblCopyKind.Text = "Materyal Türü";
			// 
			// txtCopyShelf
			// 
			this.txtCopyShelf.Location = new System.Drawing.Point(202, 62);
			this.txtCopyShelf.Name = "txtCopyShelf";
			this.txtCopyShelf.Size = new System.Drawing.Size(180, 20);
			this.txtCopyShelf.TabIndex = 4;
			// 
			// lblCopyShelf
			// 
			this.lblCopyShelf.AutoSize = true;
			this.lblCopyShelf.Location = new System.Drawing.Point(200, 44);
			this.lblCopyShelf.Name = "lblCopyShelf";
			this.lblCopyShelf.Size = new System.Drawing.Size(60, 13);
			this.lblCopyShelf.TabIndex = 3;
			this.lblCopyShelf.Text = "Raf Kodu *";
			// 
			// txtCopyBarcode
			// 
			this.txtCopyBarcode.Location = new System.Drawing.Point(12, 62);
			this.txtCopyBarcode.Name = "txtCopyBarcode";
			this.txtCopyBarcode.Size = new System.Drawing.Size(180, 20);
			this.txtCopyBarcode.TabIndex = 2;
			// 
			// lblCopyBarcode
			// 
			this.lblCopyBarcode.AutoSize = true;
			this.lblCopyBarcode.Location = new System.Drawing.Point(10, 44);
			this.lblCopyBarcode.Name = "lblCopyBarcode";
			this.lblCopyBarcode.Size = new System.Drawing.Size(48, 13);
			this.lblCopyBarcode.TabIndex = 1;
			this.lblCopyBarcode.Text = "Barkod *";
			// 
			// lblCopyFormTitle
			// 
			this.lblCopyFormTitle.AutoSize = true;
			this.lblCopyFormTitle.Location = new System.Drawing.Point(10, 10);
			this.lblCopyFormTitle.Name = "lblCopyFormTitle";
			this.lblCopyFormTitle.Size = new System.Drawing.Size(130, 13);
			this.lblCopyFormTitle.TabIndex = 0;
			this.lblCopyFormTitle.Text = "Kopya / Raf İşlemleri";
			// 
			// pnlCopiesHeader
			// 
			this.pnlCopiesHeader.Controls.Add(this.lblCopiesHeader);
			this.pnlCopiesHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlCopiesHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlCopiesHeader.Name = "pnlCopiesHeader";
			this.pnlCopiesHeader.Size = new System.Drawing.Size(396, 42);
			this.pnlCopiesHeader.TabIndex = 0;
			// 
			// lblCopiesHeader
			// 
			this.lblCopiesHeader.AutoSize = true;
			this.lblCopiesHeader.Location = new System.Drawing.Point(12, 12);
			this.lblCopiesHeader.Name = "lblCopiesHeader";
			this.lblCopiesHeader.Size = new System.Drawing.Size(150, 13);
			this.lblCopiesHeader.TabIndex = 0;
			this.lblCopiesHeader.Text = "Seçili Kaynağın Kopyaları";
			// 
			// StaffCatalogControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.splitMain);
			this.Name = "StaffCatalogControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.splitMain.Panel1.ResumeLayout(false);
			this.splitMain.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
			this.splitMain.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvResources)).EndInit();
			this.pnlResourceForm.ResumeLayout(false);
			this.pnlResourceForm.PerformLayout();
			this.pnlResourceSearch.ResumeLayout(false);
			this.pnlResourceSearch.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvCopies)).EndInit();
			this.pnlCopyForm.ResumeLayout(false);
			this.pnlCopyForm.PerformLayout();
			this.pnlCopiesHeader.ResumeLayout(false);
			this.pnlCopiesHeader.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.SplitContainer splitMain;
		private System.Windows.Forms.Panel pnlResourceSearch;
		private System.Windows.Forms.TextBox txtResSearch;
		private System.Windows.Forms.Button btnResSearch;
		private System.Windows.Forms.TextBox txtNewCategory;
		private System.Windows.Forms.Button btnAddCategory;
		private System.Windows.Forms.DataGridView dgvResources;
		private System.Windows.Forms.Panel pnlResourceForm;
		private System.Windows.Forms.Label lblResFormTitle;
		private System.Windows.Forms.Label lblResTitle;
		private System.Windows.Forms.TextBox txtResTitle;
		private System.Windows.Forms.Label lblResAuthor;
		private System.Windows.Forms.TextBox txtResAuthor;
		private System.Windows.Forms.Label lblResPublisher;
		private System.Windows.Forms.TextBox txtResPublisher;
		private System.Windows.Forms.Label lblResYear;
		private System.Windows.Forms.TextBox txtResYear;
		private System.Windows.Forms.Label lblResIsbn;
		private System.Windows.Forms.TextBox txtResIsbn;
		private System.Windows.Forms.Label lblResCategory;
		private System.Windows.Forms.ComboBox cmbResCategory;
		private System.Windows.Forms.Label lblResPrice;
		private System.Windows.Forms.TextBox txtResPrice;
		private System.Windows.Forms.Label lblResDesc;
		private System.Windows.Forms.TextBox txtResDesc;
		private System.Windows.Forms.Button btnAddResource;
		private System.Windows.Forms.Button btnUpdateResource;
		private System.Windows.Forms.Button btnDeleteResource;
		private System.Windows.Forms.Panel pnlCopiesHeader;
		private System.Windows.Forms.Label lblCopiesHeader;
		private System.Windows.Forms.DataGridView dgvCopies;
		private System.Windows.Forms.Panel pnlCopyForm;
		private System.Windows.Forms.Label lblCopyFormTitle;
		private System.Windows.Forms.Label lblCopyBarcode;
		private System.Windows.Forms.TextBox txtCopyBarcode;
		private System.Windows.Forms.Label lblCopyShelf;
		private System.Windows.Forms.TextBox txtCopyShelf;
		private System.Windows.Forms.Label lblCopyKind;
		private System.Windows.Forms.ComboBox cmbCopyKind;
		private System.Windows.Forms.Label lblCopyStatus;
		private System.Windows.Forms.ComboBox cmbCopyStatus;
		private System.Windows.Forms.CheckBox chkCopyLoanable;
		private System.Windows.Forms.Button btnAddCopy;
		private System.Windows.Forms.Button btnUpdateCopy;
		private System.Windows.Forms.Button btnDeleteCopy;
	}
}
