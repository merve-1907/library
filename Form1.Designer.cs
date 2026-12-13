namespace LibraryOtomation
{
	partial class SignInForm
	{
		/// <summary>
		///Gerekli tasarımcı değişkeni.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///Kullanılan tüm kaynakları temizleyin.
		/// </summary>
		///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer üretilen kod

		/// <summary>
		/// Tasarımcı desteği için gerekli metot - bu metodun 
		///içeriğini kod düzenleyici ile değiştirmeyin.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.emailTxtBox = new System.Windows.Forms.TextBox();
			this.signInBtn = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.passwordTxtBox = new System.Windows.Forms.TextBox();
			this.signInAsGuestBtn = new System.Windows.Forms.Button();
			this.togglePswVisibilityCheckBox = new System.Windows.Forms.CheckBox();
			this.pnlBanner = new System.Windows.Forms.Panel();
			this.lblAppSubtitle = new System.Windows.Forms.Label();
			this.lblAppTitle = new System.Windows.Forms.Label();
			this.pnlLoginCard = new System.Windows.Forms.Panel();
			this.lblCardTitle = new System.Windows.Forms.Label();
			this.lnkRegister = new System.Windows.Forms.LinkLabel();
			this.lnkForgotPassword = new System.Windows.Forms.LinkLabel();
			this.pnlBanner.SuspendLayout();
			this.pnlLoginCard.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(91)))), ((int)(((byte)(79)))));
			this.label1.Location = new System.Drawing.Point(28, 56);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(53, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "E-posta";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// emailTxtBox
			// 
			this.emailTxtBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.emailTxtBox.Location = new System.Drawing.Point(31, 76);
			this.emailTxtBox.Name = "emailTxtBox";
			this.emailTxtBox.Size = new System.Drawing.Size(348, 24);
			this.emailTxtBox.TabIndex = 2;
			// 
			// signInBtn
			// 
			this.signInBtn.Location = new System.Drawing.Point(31, 174);
			this.signInBtn.Name = "signInBtn";
			this.signInBtn.Size = new System.Drawing.Size(348, 36);
			this.signInBtn.TabIndex = 6;
			this.signInBtn.Text = "Giriş Yap";
			this.signInBtn.UseVisualStyleBackColor = false;
			this.signInBtn.Click += new System.EventHandler(this.signInBtn_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(91)))), ((int)(((byte)(79)))));
			this.label2.Location = new System.Drawing.Point(28, 112);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(34, 17);
			this.label2.TabIndex = 3;
			this.label2.Text = "Şifre";
			// 
			// passwordTxtBox
			// 
			this.passwordTxtBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.passwordTxtBox.Location = new System.Drawing.Point(31, 132);
			this.passwordTxtBox.Name = "passwordTxtBox";
			this.passwordTxtBox.Size = new System.Drawing.Size(272, 24);
			this.passwordTxtBox.TabIndex = 4;
			this.passwordTxtBox.UseSystemPasswordChar = true;
			// 
			// signInAsGuestBtn
			// 
			this.signInAsGuestBtn.Location = new System.Drawing.Point(45, 394);
			this.signInAsGuestBtn.Name = "signInAsGuestBtn";
			this.signInAsGuestBtn.Size = new System.Drawing.Size(410, 36);
			this.signInAsGuestBtn.TabIndex = 2;
			this.signInAsGuestBtn.Text = "Misafir Olarak Giriş Yap (Katalog Görüntüle)";
			this.signInAsGuestBtn.UseVisualStyleBackColor = false;
			this.signInAsGuestBtn.Click += new System.EventHandler(this.signInAsGuestBtn_Click);
			// 
			// togglePswVisibilityCheckBox
			// 
			this.togglePswVisibilityCheckBox.AutoSize = true;
			this.togglePswVisibilityCheckBox.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.togglePswVisibilityCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(30)))), ((int)(((byte)(22)))));
			this.togglePswVisibilityCheckBox.Location = new System.Drawing.Point(314, 135);
			this.togglePswVisibilityCheckBox.Name = "togglePswVisibilityCheckBox";
			this.togglePswVisibilityCheckBox.Size = new System.Drawing.Size(60, 19);
			this.togglePswVisibilityCheckBox.TabIndex = 5;
			this.togglePswVisibilityCheckBox.Text = "Göster";
			this.togglePswVisibilityCheckBox.UseVisualStyleBackColor = true;
			this.togglePswVisibilityCheckBox.CheckedChanged += new System.EventHandler(this.togglePswVisibilityCheckBox_CheckedChanged);
			// 
			// pnlBanner
			// 
			this.pnlBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
			this.pnlBanner.Controls.Add(this.lblAppSubtitle);
			this.pnlBanner.Controls.Add(this.lblAppTitle);
			this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlBanner.Location = new System.Drawing.Point(0, 0);
			this.pnlBanner.Name = "pnlBanner";
			this.pnlBanner.Size = new System.Drawing.Size(500, 92);
			this.pnlBanner.TabIndex = 0;
			// 
			// lblAppSubtitle
			// 
			this.lblAppSubtitle.AutoSize = true;
			this.lblAppSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblAppSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(199)))), ((int)(((byte)(178)))));
			this.lblAppSubtitle.Location = new System.Drawing.Point(34, 52);
			this.lblAppSubtitle.Name = "lblAppSubtitle";
			this.lblAppSubtitle.Size = new System.Drawing.Size(186, 17);
			this.lblAppSubtitle.TabIndex = 1;
			this.lblAppSubtitle.Text = "Üye, Personel ve Katalog Girişi";
			// 
			// lblAppTitle
			// 
			this.lblAppTitle.AutoSize = true;
			this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
			this.lblAppTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.lblAppTitle.Location = new System.Drawing.Point(32, 18);
			this.lblAppTitle.Name = "lblAppTitle";
			this.lblAppTitle.Size = new System.Drawing.Size(241, 28);
			this.lblAppTitle.TabIndex = 0;
			this.lblAppTitle.Text = "Kütüphane Otomasyonu";
			// 
			// pnlLoginCard
			// 
			this.pnlLoginCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlLoginCard.Controls.Add(this.lblCardTitle);
			this.pnlLoginCard.Controls.Add(this.label1);
			this.pnlLoginCard.Controls.Add(this.emailTxtBox);
			this.pnlLoginCard.Controls.Add(this.label2);
			this.pnlLoginCard.Controls.Add(this.passwordTxtBox);
			this.pnlLoginCard.Controls.Add(this.togglePswVisibilityCheckBox);
			this.pnlLoginCard.Controls.Add(this.signInBtn);
			this.pnlLoginCard.Controls.Add(this.lnkRegister);
			this.pnlLoginCard.Controls.Add(this.lnkForgotPassword);
			this.pnlLoginCard.Location = new System.Drawing.Point(45, 118);
			this.pnlLoginCard.Name = "pnlLoginCard";
			this.pnlLoginCard.Size = new System.Drawing.Size(410, 258);
			this.pnlLoginCard.TabIndex = 1;
			// 
			// lblCardTitle
			// 
			this.lblCardTitle.AutoSize = true;
			this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(30)))), ((int)(((byte)(22)))));
			this.lblCardTitle.Location = new System.Drawing.Point(28, 20);
			this.lblCardTitle.Name = "lblCardTitle";
			this.lblCardTitle.Size = new System.Drawing.Size(109, 20);
			this.lblCardTitle.TabIndex = 0;
			this.lblCardTitle.Text = "Hesap Bilgileri";
			// 
			// lnkRegister
			// 
			this.lnkRegister.AutoSize = true;
			this.lnkRegister.Enabled = false;
			this.lnkRegister.Location = new System.Drawing.Point(31, 224);
			this.lnkRegister.Name = "lnkRegister";
			this.lnkRegister.Size = new System.Drawing.Size(135, 13);
			this.lnkRegister.TabIndex = 7;
			this.lnkRegister.TabStop = true;
			this.lnkRegister.Text = "Hesabınız yok mu? Kayıt Ol";
			this.lnkRegister.Visible = false;
			this.lnkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegister_LinkClicked);
			// 
			// lnkForgotPassword
			// 
			this.lnkForgotPassword.AutoSize = true;
			this.lnkForgotPassword.Location = new System.Drawing.Point(274, 224);
			this.lnkForgotPassword.Name = "lnkForgotPassword";
			this.lnkForgotPassword.Size = new System.Drawing.Size(81, 13);
			this.lnkForgotPassword.TabIndex = 8;
			this.lnkForgotPassword.TabStop = true;
			this.lnkForgotPassword.Text = "Şifremi Unuttum";
			this.lnkForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForgotPassword_LinkClicked);
			// 
			// SignInForm
			// 
			this.AcceptButton = this.signInBtn;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
			this.ClientSize = new System.Drawing.Size(500, 454);
			this.Controls.Add(this.signInAsGuestBtn);
			this.Controls.Add(this.pnlLoginCard);
			this.Controls.Add(this.pnlBanner);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.Name = "SignInForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Giriş Yapınız | Kütüphane Otomasyonu";
			this.pnlBanner.ResumeLayout(false);
			this.pnlBanner.PerformLayout();
			this.pnlLoginCard.ResumeLayout(false);
			this.pnlLoginCard.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox emailTxtBox;
		private System.Windows.Forms.Button signInBtn;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox passwordTxtBox;
		private System.Windows.Forms.Button signInAsGuestBtn;
		private System.Windows.Forms.CheckBox togglePswVisibilityCheckBox;
		private System.Windows.Forms.Panel pnlBanner;
		private System.Windows.Forms.Label lblAppSubtitle;
		private System.Windows.Forms.Label lblAppTitle;
		private System.Windows.Forms.Panel pnlLoginCard;
		private System.Windows.Forms.Label lblCardTitle;
		private System.Windows.Forms.LinkLabel lnkRegister;
		private System.Windows.Forms.LinkLabel lnkForgotPassword;
	}
}
