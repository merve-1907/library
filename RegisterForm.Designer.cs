namespace LibraryOtomation
{
	partial class RegisterForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.pnlBanner = new System.Windows.Forms.Panel();
			this.lblSubtitle = new System.Windows.Forms.Label();
			this.lblTitle = new System.Windows.Forms.Label();
			this.pnlCard = new System.Windows.Forms.Panel();
			this.btnCancel = new System.Windows.Forms.Button();
			this.btnRegister = new System.Windows.Forms.Button();
			this.lblPasswordHint = new System.Windows.Forms.Label();
			this.txtPasswordConfirm = new System.Windows.Forms.TextBox();
			this.lblPasswordConfirm = new System.Windows.Forms.Label();
			this.chkShowPassword = new System.Windows.Forms.CheckBox();
			this.txtPassword = new System.Windows.Forms.TextBox();
			this.lblPassword = new System.Windows.Forms.Label();
			this.txtPhone = new System.Windows.Forms.TextBox();
			this.lblPhone = new System.Windows.Forms.Label();
			this.txtStudentOrStaffNo = new System.Windows.Forms.TextBox();
			this.lblStudentOrStaffNo = new System.Windows.Forms.Label();
			this.lblAllowedDomains = new System.Windows.Forms.Label();
			this.txtEmail = new System.Windows.Forms.TextBox();
			this.lblEmail = new System.Windows.Forms.Label();
			this.txtFullName = new System.Windows.Forms.TextBox();
			this.lblFullName = new System.Windows.Forms.Label();
			this.lblCardTitle = new System.Windows.Forms.Label();
			this.pnlBanner.SuspendLayout();
			this.pnlCard.SuspendLayout();
			this.SuspendLayout();
			// 
			// pnlBanner
			// 
			this.pnlBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
			this.pnlBanner.Controls.Add(this.lblSubtitle);
			this.pnlBanner.Controls.Add(this.lblTitle);
			this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlBanner.Location = new System.Drawing.Point(0, 0);
			this.pnlBanner.Name = "pnlBanner";
			this.pnlBanner.Size = new System.Drawing.Size(520, 82);
			this.pnlBanner.TabIndex = 0;
			// 
			// lblSubtitle
			// 
			this.lblSubtitle.AutoSize = true;
			this.lblSubtitle.Location = new System.Drawing.Point(28, 46);
			this.lblSubtitle.Name = "lblSubtitle";
			this.lblSubtitle.Size = new System.Drawing.Size(295, 13);
			this.lblSubtitle.TabIndex = 1;
			this.lblSubtitle.Text = "Okul e-posta adresinizle bireysel kütüphane hesabı oluşturun";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Location = new System.Drawing.Point(26, 15);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(120, 20);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "Yeni Üye Kaydı";
			// 
			// pnlCard
			// 
			this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlCard.Controls.Add(this.btnCancel);
			this.pnlCard.Controls.Add(this.btnRegister);
			this.pnlCard.Controls.Add(this.lblPasswordHint);
			this.pnlCard.Controls.Add(this.txtPasswordConfirm);
			this.pnlCard.Controls.Add(this.lblPasswordConfirm);
			this.pnlCard.Controls.Add(this.chkShowPassword);
			this.pnlCard.Controls.Add(this.txtPassword);
			this.pnlCard.Controls.Add(this.lblPassword);
			this.pnlCard.Controls.Add(this.txtPhone);
			this.pnlCard.Controls.Add(this.lblPhone);
			this.pnlCard.Controls.Add(this.txtStudentOrStaffNo);
			this.pnlCard.Controls.Add(this.lblStudentOrStaffNo);
			this.pnlCard.Controls.Add(this.lblAllowedDomains);
			this.pnlCard.Controls.Add(this.txtEmail);
			this.pnlCard.Controls.Add(this.lblEmail);
			this.pnlCard.Controls.Add(this.txtFullName);
			this.pnlCard.Controls.Add(this.lblFullName);
			this.pnlCard.Controls.Add(this.lblCardTitle);
			this.pnlCard.Location = new System.Drawing.Point(28, 102);
			this.pnlCard.Name = "pnlCard";
			this.pnlCard.Size = new System.Drawing.Size(464, 424);
			this.pnlCard.TabIndex = 1;
			// 
			// btnCancel
			// 
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new System.Drawing.Point(312, 368);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(126, 36);
			this.btnCancel.TabIndex = 17;
			this.btnCancel.Text = "İptal";
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// btnRegister
			// 
			this.btnRegister.Location = new System.Drawing.Point(26, 368);
			this.btnRegister.Name = "btnRegister";
			this.btnRegister.Size = new System.Drawing.Size(276, 36);
			this.btnRegister.TabIndex = 16;
			this.btnRegister.Text = "Kayıt Ol";
			this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
			// 
			// lblPasswordHint
			// 
			this.lblPasswordHint.Location = new System.Drawing.Point(26, 324);
			this.lblPasswordHint.Name = "lblPasswordHint";
			this.lblPasswordHint.Size = new System.Drawing.Size(412, 34);
			this.lblPasswordHint.TabIndex = 15;
			this.lblPasswordHint.Text = "Şifre en az 8 karakter; büyük harf, küçük harf, rakam ve özel karakter (!@#$%^&*()-+) içermelidir.";
			// 
			// txtPasswordConfirm
			// 
			this.txtPasswordConfirm.Location = new System.Drawing.Point(26, 294);
			this.txtPasswordConfirm.Name = "txtPasswordConfirm";
			this.txtPasswordConfirm.Size = new System.Drawing.Size(336, 20);
			this.txtPasswordConfirm.TabIndex = 14;
			this.txtPasswordConfirm.UseSystemPasswordChar = true;
			// 
			// lblPasswordConfirm
			// 
			this.lblPasswordConfirm.AutoSize = true;
			this.lblPasswordConfirm.Location = new System.Drawing.Point(24, 274);
			this.lblPasswordConfirm.Name = "lblPasswordConfirm";
			this.lblPasswordConfirm.Size = new System.Drawing.Size(84, 13);
			this.lblPasswordConfirm.TabIndex = 13;
			this.lblPasswordConfirm.Text = "Şifre (Tekrar) *";
			// 
			// chkShowPassword
			// 
			this.chkShowPassword.AutoSize = true;
			this.chkShowPassword.Location = new System.Drawing.Point(374, 244);
			this.chkShowPassword.Name = "chkShowPassword";
			this.chkShowPassword.Size = new System.Drawing.Size(58, 17);
			this.chkShowPassword.TabIndex = 12;
			this.chkShowPassword.Text = "Göster";
			this.chkShowPassword.UseVisualStyleBackColor = true;
			this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
			// 
			// txtPassword
			// 
			this.txtPassword.Location = new System.Drawing.Point(26, 241);
			this.txtPassword.Name = "txtPassword";
			this.txtPassword.Size = new System.Drawing.Size(336, 20);
			this.txtPassword.TabIndex = 11;
			this.txtPassword.UseSystemPasswordChar = true;
			// 
			// lblPassword
			// 
			this.lblPassword.AutoSize = true;
			this.lblPassword.Location = new System.Drawing.Point(24, 221);
			this.lblPassword.Name = "lblPassword";
			this.lblPassword.Size = new System.Drawing.Size(36, 13);
			this.lblPassword.TabIndex = 10;
			this.lblPassword.Text = "Şifre *";
			// 
			// txtPhone
			// 
			this.txtPhone.Location = new System.Drawing.Point(242, 188);
			this.txtPhone.Name = "txtPhone";
			this.txtPhone.Size = new System.Drawing.Size(196, 20);
			this.txtPhone.TabIndex = 9;
			// 
			// lblPhone
			// 
			this.lblPhone.AutoSize = true;
			this.lblPhone.Location = new System.Drawing.Point(240, 168);
			this.lblPhone.Name = "lblPhone";
			this.lblPhone.Size = new System.Drawing.Size(43, 13);
			this.lblPhone.TabIndex = 8;
			this.lblPhone.Text = "Telefon";
			// 
			// txtStudentOrStaffNo
			// 
			this.txtStudentOrStaffNo.Location = new System.Drawing.Point(26, 188);
			this.txtStudentOrStaffNo.Name = "txtStudentOrStaffNo";
			this.txtStudentOrStaffNo.Size = new System.Drawing.Size(196, 20);
			this.txtStudentOrStaffNo.TabIndex = 7;
			// 
			// lblStudentOrStaffNo
			// 
			this.lblStudentOrStaffNo.AutoSize = true;
			this.lblStudentOrStaffNo.Location = new System.Drawing.Point(24, 168);
			this.lblStudentOrStaffNo.Name = "lblStudentOrStaffNo";
			this.lblStudentOrStaffNo.Size = new System.Drawing.Size(115, 13);
			this.lblStudentOrStaffNo.TabIndex = 6;
			this.lblStudentOrStaffNo.Text = "Öğrenci / Personel No";
			// 
			// lblAllowedDomains
			// 
			this.lblAllowedDomains.Location = new System.Drawing.Point(24, 140);
			this.lblAllowedDomains.Name = "lblAllowedDomains";
			this.lblAllowedDomains.Size = new System.Drawing.Size(414, 18);
			this.lblAllowedDomains.TabIndex = 5;
			this.lblAllowedDomains.Text = "İzin verilen alan adları yükleniyor...";
			// 
			// txtEmail
			// 
			this.txtEmail.Location = new System.Drawing.Point(26, 114);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new System.Drawing.Size(412, 20);
			this.txtEmail.TabIndex = 4;
			// 
			// lblEmail
			// 
			this.lblEmail.AutoSize = true;
			this.lblEmail.Location = new System.Drawing.Point(24, 94);
			this.lblEmail.Name = "lblEmail";
			this.lblEmail.Size = new System.Drawing.Size(115, 13);
			this.lblEmail.TabIndex = 3;
			this.lblEmail.Text = "Okul E-posta Adresi *";
			// 
			// txtFullName
			// 
			this.txtFullName.Location = new System.Drawing.Point(26, 62);
			this.txtFullName.Name = "txtFullName";
			this.txtFullName.Size = new System.Drawing.Size(412, 20);
			this.txtFullName.TabIndex = 2;
			// 
			// lblFullName
			// 
			this.lblFullName.AutoSize = true;
			this.lblFullName.Location = new System.Drawing.Point(24, 42);
			this.lblFullName.Name = "lblFullName";
			this.lblFullName.Size = new System.Drawing.Size(58, 13);
			this.lblFullName.TabIndex = 1;
			this.lblFullName.Text = "Ad Soyad *";
			// 
			// lblCardTitle
			// 
			this.lblCardTitle.AutoSize = true;
			this.lblCardTitle.Location = new System.Drawing.Point(24, 14);
			this.lblCardTitle.Name = "lblCardTitle";
			this.lblCardTitle.Size = new System.Drawing.Size(88, 13);
			this.lblCardTitle.TabIndex = 0;
			this.lblCardTitle.Text = "Kayıt Bilgileri";
			// 
			// RegisterForm
			// 
			this.AcceptButton = this.btnRegister;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnCancel;
			this.ClientSize = new System.Drawing.Size(520, 548);
			this.Controls.Add(this.pnlCard);
			this.Controls.Add(this.pnlBanner);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "RegisterForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Kayıt Ol | Kütüphane Otomasyonu";
			this.Load += new System.EventHandler(this.RegisterForm_Load);
			this.pnlBanner.ResumeLayout(false);
			this.pnlBanner.PerformLayout();
			this.pnlCard.ResumeLayout(false);
			this.pnlCard.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnlBanner;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Label lblSubtitle;
		private System.Windows.Forms.Panel pnlCard;
		private System.Windows.Forms.Label lblCardTitle;
		private System.Windows.Forms.Label lblFullName;
		private System.Windows.Forms.TextBox txtFullName;
		private System.Windows.Forms.Label lblEmail;
		private System.Windows.Forms.TextBox txtEmail;
		private System.Windows.Forms.Label lblAllowedDomains;
		private System.Windows.Forms.Label lblStudentOrStaffNo;
		private System.Windows.Forms.TextBox txtStudentOrStaffNo;
		private System.Windows.Forms.Label lblPhone;
		private System.Windows.Forms.TextBox txtPhone;
		private System.Windows.Forms.Label lblPassword;
		private System.Windows.Forms.TextBox txtPassword;
		private System.Windows.Forms.CheckBox chkShowPassword;
		private System.Windows.Forms.Label lblPasswordConfirm;
		private System.Windows.Forms.TextBox txtPasswordConfirm;
		private System.Windows.Forms.Label lblPasswordHint;
		private System.Windows.Forms.Button btnRegister;
		private System.Windows.Forms.Button btnCancel;
	}
}
