namespace LibraryOtomation
{
	partial class ForgotPasswordForm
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
			this.pnlStepRequest = new System.Windows.Forms.Panel();
			this.lblCodeNotice = new System.Windows.Forms.Label();
			this.btnSendCode = new System.Windows.Forms.Button();
			this.txtEmail = new System.Windows.Forms.TextBox();
			this.lblEmail = new System.Windows.Forms.Label();
			this.lblStep1Title = new System.Windows.Forms.Label();
			this.pnlStepReset = new System.Windows.Forms.Panel();
			this.btnResetPassword = new System.Windows.Forms.Button();
			this.lblPasswordHint = new System.Windows.Forms.Label();
			this.txtConfirmPassword = new System.Windows.Forms.TextBox();
			this.lblConfirmPassword = new System.Windows.Forms.Label();
			this.chkShowResetPasswords = new System.Windows.Forms.CheckBox();
			this.txtNewPassword = new System.Windows.Forms.TextBox();
			this.lblNewPassword = new System.Windows.Forms.Label();
			this.txtCode = new System.Windows.Forms.TextBox();
			this.lblCode = new System.Windows.Forms.Label();
			this.lblStep2Title = new System.Windows.Forms.Label();
			this.btnClose = new System.Windows.Forms.Button();
			this.pnlBanner.SuspendLayout();
			this.pnlStepRequest.SuspendLayout();
			this.pnlStepReset.SuspendLayout();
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
			this.lblSubtitle.Size = new System.Drawing.Size(270, 13);
			this.lblSubtitle.TabIndex = 1;
			this.lblSubtitle.Text = "Doğrulama kodu oluşturarak şifrenizi yenileyin";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Location = new System.Drawing.Point(26, 15);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(135, 20);
			this.lblTitle.TabIndex = 0;
			this.lblTitle.Text = "Şifremi Unuttum";
			// 
			// pnlStepRequest
			// 
			this.pnlStepRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlStepRequest.Controls.Add(this.lblCodeNotice);
			this.pnlStepRequest.Controls.Add(this.btnSendCode);
			this.pnlStepRequest.Controls.Add(this.txtEmail);
			this.pnlStepRequest.Controls.Add(this.lblEmail);
			this.pnlStepRequest.Controls.Add(this.lblStep1Title);
			this.pnlStepRequest.Location = new System.Drawing.Point(28, 100);
			this.pnlStepRequest.Name = "pnlStepRequest";
			this.pnlStepRequest.Size = new System.Drawing.Size(464, 154);
			this.pnlStepRequest.TabIndex = 1;
			// 
			// lblCodeNotice
			// 
			this.lblCodeNotice.Location = new System.Drawing.Point(24, 104);
			this.lblCodeNotice.Name = "lblCodeNotice";
			this.lblCodeNotice.Size = new System.Drawing.Size(414, 38);
			this.lblCodeNotice.TabIndex = 4;
			this.lblCodeNotice.Text = "";
			this.lblCodeNotice.Visible = false;
			// 
			// btnSendCode
			// 
			this.btnSendCode.Location = new System.Drawing.Point(288, 60);
			this.btnSendCode.Name = "btnSendCode";
			this.btnSendCode.Size = new System.Drawing.Size(150, 32);
			this.btnSendCode.TabIndex = 3;
			this.btnSendCode.Text = "Kod Gönder";
			this.btnSendCode.Click += new System.EventHandler(this.btnSendCode_Click);
			// 
			// txtEmail
			// 
			this.txtEmail.Location = new System.Drawing.Point(24, 64);
			this.txtEmail.Name = "txtEmail";
			this.txtEmail.Size = new System.Drawing.Size(252, 20);
			this.txtEmail.TabIndex = 2;
			// 
			// lblEmail
			// 
			this.lblEmail.AutoSize = true;
			this.lblEmail.Location = new System.Drawing.Point(22, 44);
			this.lblEmail.Name = "lblEmail";
			this.lblEmail.Size = new System.Drawing.Size(92, 13);
			this.lblEmail.TabIndex = 1;
			this.lblEmail.Text = "E-posta Adresiniz";
			// 
			// lblStep1Title
			// 
			this.lblStep1Title.AutoSize = true;
			this.lblStep1Title.Location = new System.Drawing.Point(22, 14);
			this.lblStep1Title.Name = "lblStep1Title";
			this.lblStep1Title.Size = new System.Drawing.Size(155, 13);
			this.lblStep1Title.TabIndex = 0;
			this.lblStep1Title.Text = "1. Adım: Doğrulama Kodu İste";
			// 
			// pnlStepReset
			// 
			this.pnlStepReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(253)))), ((int)(((byte)(248)))));
			this.pnlStepReset.Controls.Add(this.btnResetPassword);
			this.pnlStepReset.Controls.Add(this.lblPasswordHint);
			this.pnlStepReset.Controls.Add(this.txtConfirmPassword);
			this.pnlStepReset.Controls.Add(this.lblConfirmPassword);
			this.pnlStepReset.Controls.Add(this.chkShowResetPasswords);
			this.pnlStepReset.Controls.Add(this.txtNewPassword);
			this.pnlStepReset.Controls.Add(this.lblNewPassword);
			this.pnlStepReset.Controls.Add(this.txtCode);
			this.pnlStepReset.Controls.Add(this.lblCode);
			this.pnlStepReset.Controls.Add(this.lblStep2Title);
			this.pnlStepReset.Enabled = false;
			this.pnlStepReset.Location = new System.Drawing.Point(28, 268);
			this.pnlStepReset.Name = "pnlStepReset";
			this.pnlStepReset.Size = new System.Drawing.Size(464, 286);
			this.pnlStepReset.TabIndex = 2;
			// 
			// btnResetPassword
			// 
			this.btnResetPassword.Location = new System.Drawing.Point(24, 232);
			this.btnResetPassword.Name = "btnResetPassword";
			this.btnResetPassword.Size = new System.Drawing.Size(414, 36);
			this.btnResetPassword.TabIndex = 9;
			this.btnResetPassword.Text = "Şifreyi Sıfırla";
			this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
			// 
			// lblPasswordHint
			// 
			this.lblPasswordHint.Location = new System.Drawing.Point(24, 190);
			this.lblPasswordHint.Name = "lblPasswordHint";
			this.lblPasswordHint.Size = new System.Drawing.Size(414, 34);
			this.lblPasswordHint.TabIndex = 8;
			this.lblPasswordHint.Text = "Yeni şifre en az 8 karakter; büyük harf, küçük harf, rakam ve özel karakter (!@#$%^&*()-+) içermelidir.";
			// 
			// txtConfirmPassword
			// 
			this.txtConfirmPassword.Location = new System.Drawing.Point(24, 162);
			this.txtConfirmPassword.Name = "txtConfirmPassword";
			this.txtConfirmPassword.Size = new System.Drawing.Size(338, 20);
			this.txtConfirmPassword.TabIndex = 7;
			this.txtConfirmPassword.UseSystemPasswordChar = true;
			// 
			// lblConfirmPassword
			// 
			this.lblConfirmPassword.AutoSize = true;
			this.lblConfirmPassword.Location = new System.Drawing.Point(22, 142);
			this.lblConfirmPassword.Name = "lblConfirmPassword";
			this.lblConfirmPassword.Size = new System.Drawing.Size(112, 13);
			this.lblConfirmPassword.TabIndex = 6;
			this.lblConfirmPassword.Text = "Yeni Şifre (Tekrar) *";
			// 
			// chkShowResetPasswords
			// 
			this.chkShowResetPasswords.AutoSize = true;
			this.chkShowResetPasswords.Location = new System.Drawing.Point(374, 114);
			this.chkShowResetPasswords.Name = "chkShowResetPasswords";
			this.chkShowResetPasswords.Size = new System.Drawing.Size(58, 17);
			this.chkShowResetPasswords.TabIndex = 5;
			this.chkShowResetPasswords.Text = "Göster";
			this.chkShowResetPasswords.UseVisualStyleBackColor = true;
			this.chkShowResetPasswords.CheckedChanged += new System.EventHandler(this.chkShowResetPasswords_CheckedChanged);
			// 
			// txtNewPassword
			// 
			this.txtNewPassword.Location = new System.Drawing.Point(24, 112);
			this.txtNewPassword.Name = "txtNewPassword";
			this.txtNewPassword.Size = new System.Drawing.Size(338, 20);
			this.txtNewPassword.TabIndex = 4;
			this.txtNewPassword.UseSystemPasswordChar = true;
			// 
			// lblNewPassword
			// 
			this.lblNewPassword.AutoSize = true;
			this.lblNewPassword.Location = new System.Drawing.Point(22, 92);
			this.lblNewPassword.Name = "lblNewPassword";
			this.lblNewPassword.Size = new System.Drawing.Size(68, 13);
			this.lblNewPassword.TabIndex = 3;
			this.lblNewPassword.Text = "Yeni Şifre *";
			// 
			// txtCode
			// 
			this.txtCode.Location = new System.Drawing.Point(24, 62);
			this.txtCode.MaxLength = 6;
			this.txtCode.Name = "txtCode";
			this.txtCode.Size = new System.Drawing.Size(180, 20);
			this.txtCode.TabIndex = 2;
			// 
			// lblCode
			// 
			this.lblCode.AutoSize = true;
			this.lblCode.Location = new System.Drawing.Point(22, 42);
			this.lblCode.Name = "lblCode";
			this.lblCode.Size = new System.Drawing.Size(145, 13);
			this.lblCode.TabIndex = 1;
			this.lblCode.Text = "6 Haneli Doğrulama Kodu *";
			// 
			// lblStep2Title
			// 
			this.lblStep2Title.AutoSize = true;
			this.lblStep2Title.Location = new System.Drawing.Point(22, 14);
			this.lblStep2Title.Name = "lblStep2Title";
			this.lblStep2Title.Size = new System.Drawing.Size(145, 13);
			this.lblStep2Title.TabIndex = 0;
			this.lblStep2Title.Text = "2. Adım: Yeni Şifre Belirle";
			// 
			// btnClose
			// 
			this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnClose.Location = new System.Drawing.Point(368, 568);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(124, 34);
			this.btnClose.TabIndex = 3;
			this.btnClose.Text = "Kapat";
			this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
			// 
			// ForgotPasswordForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnClose;
			this.ClientSize = new System.Drawing.Size(520, 616);
			this.Controls.Add(this.btnClose);
			this.Controls.Add(this.pnlStepReset);
			this.Controls.Add(this.pnlStepRequest);
			this.Controls.Add(this.pnlBanner);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "ForgotPasswordForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Şifremi Unuttum | Kütüphane Otomasyonu";
			this.pnlBanner.ResumeLayout(false);
			this.pnlBanner.PerformLayout();
			this.pnlStepRequest.ResumeLayout(false);
			this.pnlStepRequest.PerformLayout();
			this.pnlStepReset.ResumeLayout(false);
			this.pnlStepReset.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnlBanner;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Label lblSubtitle;
		private System.Windows.Forms.Panel pnlStepRequest;
		private System.Windows.Forms.Label lblStep1Title;
		private System.Windows.Forms.Label lblEmail;
		private System.Windows.Forms.TextBox txtEmail;
		private System.Windows.Forms.Button btnSendCode;
		private System.Windows.Forms.Label lblCodeNotice;
		private System.Windows.Forms.Panel pnlStepReset;
		private System.Windows.Forms.Label lblStep2Title;
		private System.Windows.Forms.Label lblCode;
		private System.Windows.Forms.TextBox txtCode;
		private System.Windows.Forms.Label lblNewPassword;
		private System.Windows.Forms.TextBox txtNewPassword;
		private System.Windows.Forms.CheckBox chkShowResetPasswords;
		private System.Windows.Forms.Label lblConfirmPassword;
		private System.Windows.Forms.TextBox txtConfirmPassword;
		private System.Windows.Forms.Label lblPasswordHint;
		private System.Windows.Forms.Button btnResetPassword;
		private System.Windows.Forms.Button btnClose;
	}
}
