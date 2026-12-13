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
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(65, 83);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(43, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "E-posta";
			this.label1.Click += new System.EventHandler(this.label1_Click);
			// 
			// emailTxtBox
			// 
			this.emailTxtBox.Location = new System.Drawing.Point(114, 80);
			this.emailTxtBox.Name = "emailTxtBox";
			this.emailTxtBox.Size = new System.Drawing.Size(100, 20);
			this.emailTxtBox.TabIndex = 1;
			// 
			// signInBtn
			// 
			this.signInBtn.Location = new System.Drawing.Point(114, 159);
			this.signInBtn.Name = "signInBtn";
			this.signInBtn.Size = new System.Drawing.Size(75, 23);
			this.signInBtn.TabIndex = 2;
			this.signInBtn.Text = "Giriş Yap";
			this.signInBtn.UseVisualStyleBackColor = true;
			this.signInBtn.Click += new System.EventHandler(this.signInBtn_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(80, 116);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(28, 13);
			this.label2.TabIndex = 3;
			this.label2.Text = "Şifre";
			// 
			// passwordTxtBox
			// 
			this.passwordTxtBox.Location = new System.Drawing.Point(114, 113);
			this.passwordTxtBox.Name = "passwordTxtBox";
			this.passwordTxtBox.Size = new System.Drawing.Size(100, 20);
			this.passwordTxtBox.TabIndex = 4;
			// 
			// signInAsGuestBtn
			// 
			this.signInAsGuestBtn.Location = new System.Drawing.Point(101, 317);
			this.signInAsGuestBtn.Name = "signInAsGuestBtn";
			this.signInAsGuestBtn.Size = new System.Drawing.Size(146, 23);
			this.signInAsGuestBtn.TabIndex = 5;
			this.signInAsGuestBtn.Text = "Misafir Olarak Giriş Yap";
			this.signInAsGuestBtn.UseVisualStyleBackColor = true;
			// 
			// togglePswVisibilityCheckBox
			// 
			this.togglePswVisibilityCheckBox.AutoSize = true;
			this.togglePswVisibilityCheckBox.Location = new System.Drawing.Point(220, 116);
			this.togglePswVisibilityCheckBox.Name = "togglePswVisibilityCheckBox";
			this.togglePswVisibilityCheckBox.Size = new System.Drawing.Size(57, 17);
			this.togglePswVisibilityCheckBox.TabIndex = 6;
			this.togglePswVisibilityCheckBox.Text = "Göster";
			this.togglePswVisibilityCheckBox.UseVisualStyleBackColor = true;
			// 
			// SignInForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(502, 450);
			this.Controls.Add(this.togglePswVisibilityCheckBox);
			this.Controls.Add(this.signInAsGuestBtn);
			this.Controls.Add(this.passwordTxtBox);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.signInBtn);
			this.Controls.Add(this.emailTxtBox);
			this.Controls.Add(this.label1);
			this.Name = "SignInForm";
			this.Text = "Giriş Yapınız | Kütüphane Otomasyonu";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox emailTxtBox;
		private System.Windows.Forms.Button signInBtn;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox passwordTxtBox;
		private System.Windows.Forms.Button signInAsGuestBtn;
		private System.Windows.Forms.CheckBox togglePswVisibilityCheckBox;
	}
}

