namespace LibraryOtomation.Staff
{
	partial class StaffAccountControl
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
			this.pnlUpdateCredsCard = new System.Windows.Forms.Panel();
			this.btnUpdateAccount = new System.Windows.Forms.Button();
			this.lblPasswordRuleHint = new System.Windows.Forms.Label();
			this.txtNewPasswordConfirm = new System.Windows.Forms.TextBox();
			this.lblNewPasswordConfirm = new System.Windows.Forms.Label();
			this.txtNewPassword = new System.Windows.Forms.TextBox();
			this.lblNewPassword = new System.Windows.Forms.Label();
			this.txtNewPhone = new System.Windows.Forms.TextBox();
			this.lblNewPhone = new System.Windows.Forms.Label();
			this.txtNewEmail = new System.Windows.Forms.TextBox();
			this.lblNewEmail = new System.Windows.Forms.Label();
			this.txtCurrentPassword = new System.Windows.Forms.TextBox();
			this.lblCurrentPassword = new System.Windows.Forms.Label();
			this.lblUpdateCredsTitle = new System.Windows.Forms.Label();
			this.pnlProfileCard = new System.Windows.Forms.Panel();
			this.lblProfileRuleVal = new System.Windows.Forms.Label();
			this.lblProfileRoleVal = new System.Windows.Forms.Label();
			this.lblProfilePhoneVal = new System.Windows.Forms.Label();
			this.lblProfileNoVal = new System.Windows.Forms.Label();
			this.lblProfileEmailVal = new System.Windows.Forms.Label();
			this.lblProfileNameVal = new System.Windows.Forms.Label();
			this.lblProfileCardTitle = new System.Windows.Forms.Label();
			this.pnlUpdateCredsCard.SuspendLayout();
			this.pnlProfileCard.SuspendLayout();
			this.SuspendLayout();
			// 
			// pnlUpdateCredsCard
			// 
			this.pnlUpdateCredsCard.Controls.Add(this.btnUpdateAccount);
			this.pnlUpdateCredsCard.Controls.Add(this.lblPasswordRuleHint);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewPasswordConfirm);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewPasswordConfirm);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewPhone);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewPhone);
			this.pnlUpdateCredsCard.Controls.Add(this.txtNewEmail);
			this.pnlUpdateCredsCard.Controls.Add(this.lblNewEmail);
			this.pnlUpdateCredsCard.Controls.Add(this.txtCurrentPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.lblCurrentPassword);
			this.pnlUpdateCredsCard.Controls.Add(this.lblUpdateCredsTitle);
			this.pnlUpdateCredsCard.Location = new System.Drawing.Point(398, 4);
			this.pnlUpdateCredsCard.Name = "pnlUpdateCredsCard";
			this.pnlUpdateCredsCard.Size = new System.Drawing.Size(486, 430);
			this.pnlUpdateCredsCard.TabIndex = 1;
			// 
			// btnUpdateAccount
			// 
			this.btnUpdateAccount.Location = new System.Drawing.Point(20, 372);
			this.btnUpdateAccount.Name = "btnUpdateAccount";
			this.btnUpdateAccount.Size = new System.Drawing.Size(442, 36);
			this.btnUpdateAccount.TabIndex = 12;
			this.btnUpdateAccount.Text = "Bilgileri Güncelle";
			this.btnUpdateAccount.Click += new System.EventHandler(this.btnUpdateAccount_Click);
			// 
			// lblPasswordRuleHint
			// 
			this.lblPasswordRuleHint.Location = new System.Drawing.Point(20, 326);
			this.lblPasswordRuleHint.Name = "lblPasswordRuleHint";
			this.lblPasswordRuleHint.Size = new System.Drawing.Size(442, 34);
			this.lblPasswordRuleHint.TabIndex = 11;
			this.lblPasswordRuleHint.Text = "Yeni şifre en az 8 karakter; büyük harf, küçük harf, rakam ve özel karakter (!@#$%^&*()-+) içermelidir.";
			// 
			// txtNewPasswordConfirm
			// 
			this.txtNewPasswordConfirm.Location = new System.Drawing.Point(20, 292);
			this.txtNewPasswordConfirm.Name = "txtNewPasswordConfirm";
			this.txtNewPasswordConfirm.Size = new System.Drawing.Size(442, 20);
			this.txtNewPasswordConfirm.TabIndex = 10;
			this.txtNewPasswordConfirm.UseSystemPasswordChar = true;
			// 
			// lblNewPasswordConfirm
			// 
			this.lblNewPasswordConfirm.AutoSize = true;
			this.lblNewPasswordConfirm.Location = new System.Drawing.Point(20, 272);
			this.lblNewPasswordConfirm.Name = "lblNewPasswordConfirm";
			this.lblNewPasswordConfirm.Size = new System.Drawing.Size(112, 13);
			this.lblNewPasswordConfirm.TabIndex = 9;
			this.lblNewPasswordConfirm.Text = "Yeni Şifre (Tekrar)";
			// 
			// txtNewPassword
			// 
			this.txtNewPassword.Location = new System.Drawing.Point(20, 240);
			this.txtNewPassword.Name = "txtNewPassword";
			this.txtNewPassword.Size = new System.Drawing.Size(442, 20);
			this.txtNewPassword.TabIndex = 8;
			this.txtNewPassword.UseSystemPasswordChar = true;
			// 
			// lblNewPassword
			// 
			this.lblNewPassword.AutoSize = true;
			this.lblNewPassword.Location = new System.Drawing.Point(20, 220);
			this.lblNewPassword.Name = "lblNewPassword";
			this.lblNewPassword.Size = new System.Drawing.Size(172, 13);
			this.lblNewPassword.TabIndex = 7;
			this.lblNewPassword.Text = "Yeni Şifre (Değiştirmek için doldurun)";
			// 
			// txtNewPhone
			// 
			this.txtNewPhone.Location = new System.Drawing.Point(20, 188);
			this.txtNewPhone.Name = "txtNewPhone";
			this.txtNewPhone.Size = new System.Drawing.Size(442, 20);
			this.txtNewPhone.TabIndex = 6;
			// 
			// lblNewPhone
			// 
			this.lblNewPhone.AutoSize = true;
			this.lblNewPhone.Location = new System.Drawing.Point(20, 168);
			this.lblNewPhone.Name = "lblNewPhone";
			this.lblNewPhone.Size = new System.Drawing.Size(80, 13);
			this.lblNewPhone.TabIndex = 5;
			this.lblNewPhone.Text = "Yeni Telefon";
			// 
			// txtNewEmail
			// 
			this.txtNewEmail.Location = new System.Drawing.Point(20, 134);
			this.txtNewEmail.Name = "txtNewEmail";
			this.txtNewEmail.Size = new System.Drawing.Size(442, 20);
			this.txtNewEmail.TabIndex = 4;
			// 
			// lblNewEmail
			// 
			this.lblNewEmail.AutoSize = true;
			this.lblNewEmail.Location = new System.Drawing.Point(20, 114);
			this.lblNewEmail.Name = "lblNewEmail";
			this.lblNewEmail.Size = new System.Drawing.Size(188, 13);
			this.lblNewEmail.TabIndex = 3;
			this.lblNewEmail.Text = "Yeni E-posta (Değiştirmek için doldurun)";
			// 
			// txtCurrentPassword
			// 
			this.txtCurrentPassword.Location = new System.Drawing.Point(20, 78);
			this.txtCurrentPassword.Name = "txtCurrentPassword";
			this.txtCurrentPassword.Size = new System.Drawing.Size(442, 20);
			this.txtCurrentPassword.TabIndex = 2;
			this.txtCurrentPassword.UseSystemPasswordChar = true;
			// 
			// lblCurrentPassword
			// 
			this.lblCurrentPassword.AutoSize = true;
			this.lblCurrentPassword.Location = new System.Drawing.Point(20, 58);
			this.lblCurrentPassword.Name = "lblCurrentPassword";
			this.lblCurrentPassword.Size = new System.Drawing.Size(92, 13);
			this.lblCurrentPassword.TabIndex = 1;
			this.lblCurrentPassword.Text = "Mevcut Şifre *";
			// 
			// lblUpdateCredsTitle
			// 
			this.lblUpdateCredsTitle.AutoSize = true;
			this.lblUpdateCredsTitle.Location = new System.Drawing.Point(20, 18);
			this.lblUpdateCredsTitle.Name = "lblUpdateCredsTitle";
			this.lblUpdateCredsTitle.Size = new System.Drawing.Size(185, 13);
			this.lblUpdateCredsTitle.TabIndex = 0;
			this.lblUpdateCredsTitle.Text = "İletişim ve Şifre Güncelleme";
			// 
			// pnlProfileCard
			// 
			this.pnlProfileCard.Controls.Add(this.lblProfileRuleVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileRoleVal);
			this.pnlProfileCard.Controls.Add(this.lblProfilePhoneVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileNoVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileEmailVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileNameVal);
			this.pnlProfileCard.Controls.Add(this.lblProfileCardTitle);
			this.pnlProfileCard.Location = new System.Drawing.Point(4, 4);
			this.pnlProfileCard.Name = "pnlProfileCard";
			this.pnlProfileCard.Size = new System.Drawing.Size(376, 430);
			this.pnlProfileCard.TabIndex = 0;
			// 
			// lblProfileRuleVal
			// 
			this.lblProfileRuleVal.Location = new System.Drawing.Point(20, 272);
			this.lblProfileRuleVal.Name = "lblProfileRuleVal";
			this.lblProfileRuleVal.Size = new System.Drawing.Size(336, 42);
			this.lblProfileRuleVal.TabIndex = 6;
			this.lblProfileRuleVal.Text = "Üyelik Kuralı: -";
			// 
			// lblProfileRoleVal
			// 
			this.lblProfileRoleVal.Location = new System.Drawing.Point(20, 228);
			this.lblProfileRoleVal.Name = "lblProfileRoleVal";
			this.lblProfileRoleVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileRoleVal.TabIndex = 5;
			this.lblProfileRoleVal.Text = "Rol: -";
			// 
			// lblProfilePhoneVal
			// 
			this.lblProfilePhoneVal.Location = new System.Drawing.Point(20, 186);
			this.lblProfilePhoneVal.Name = "lblProfilePhoneVal";
			this.lblProfilePhoneVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfilePhoneVal.TabIndex = 4;
			this.lblProfilePhoneVal.Text = "Telefon: -";
			// 
			// lblProfileNoVal
			// 
			this.lblProfileNoVal.Location = new System.Drawing.Point(20, 144);
			this.lblProfileNoVal.Name = "lblProfileNoVal";
			this.lblProfileNoVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileNoVal.TabIndex = 3;
			this.lblProfileNoVal.Text = "Personel No: -";
			// 
			// lblProfileEmailVal
			// 
			this.lblProfileEmailVal.Location = new System.Drawing.Point(20, 102);
			this.lblProfileEmailVal.Name = "lblProfileEmailVal";
			this.lblProfileEmailVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileEmailVal.TabIndex = 2;
			this.lblProfileEmailVal.Text = "E-posta: -";
			// 
			// lblProfileNameVal
			// 
			this.lblProfileNameVal.Location = new System.Drawing.Point(20, 60);
			this.lblProfileNameVal.Name = "lblProfileNameVal";
			this.lblProfileNameVal.Size = new System.Drawing.Size(336, 28);
			this.lblProfileNameVal.TabIndex = 1;
			this.lblProfileNameVal.Text = "Ad Soyad: -";
			// 
			// lblProfileCardTitle
			// 
			this.lblProfileCardTitle.AutoSize = true;
			this.lblProfileCardTitle.Location = new System.Drawing.Point(20, 18);
			this.lblProfileCardTitle.Name = "lblProfileCardTitle";
			this.lblProfileCardTitle.Size = new System.Drawing.Size(160, 13);
			this.lblProfileCardTitle.TabIndex = 0;
			this.lblProfileCardTitle.Text = "Personel Profil Bilgileri";
			// 
			// StaffAccountControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.pnlUpdateCredsCard);
			this.Controls.Add(this.pnlProfileCard);
			this.Name = "StaffAccountControl";
			this.Size = new System.Drawing.Size(900, 600);
			this.pnlUpdateCredsCard.ResumeLayout(false);
			this.pnlUpdateCredsCard.PerformLayout();
			this.pnlProfileCard.ResumeLayout(false);
			this.pnlProfileCard.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnlProfileCard;
		private System.Windows.Forms.Label lblProfileCardTitle;
		private System.Windows.Forms.Label lblProfileNameVal;
		private System.Windows.Forms.Label lblProfileEmailVal;
		private System.Windows.Forms.Label lblProfileNoVal;
		private System.Windows.Forms.Label lblProfilePhoneVal;
		private System.Windows.Forms.Label lblProfileRoleVal;
		private System.Windows.Forms.Label lblProfileRuleVal;
		private System.Windows.Forms.Panel pnlUpdateCredsCard;
		private System.Windows.Forms.Label lblUpdateCredsTitle;
		private System.Windows.Forms.Label lblCurrentPassword;
		private System.Windows.Forms.TextBox txtCurrentPassword;
		private System.Windows.Forms.Label lblNewEmail;
		private System.Windows.Forms.TextBox txtNewEmail;
		private System.Windows.Forms.Label lblNewPhone;
		private System.Windows.Forms.TextBox txtNewPhone;
		private System.Windows.Forms.Label lblNewPassword;
		private System.Windows.Forms.TextBox txtNewPassword;
		private System.Windows.Forms.Label lblNewPasswordConfirm;
		private System.Windows.Forms.TextBox txtNewPasswordConfirm;
		private System.Windows.Forms.Label lblPasswordRuleHint;
		private System.Windows.Forms.Button btnUpdateAccount;
	}
}
