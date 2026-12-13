namespace LibraryOtomation.Staff
{
	/// <summary>
	/// Uniform contract implemented by each modular staff UserControl hosted inside staffMainForm.
	/// </summary>
	internal interface IStaffModule
	{
		void InitializeModule(UserInfo currentUser);
		void RefreshData();
	}
}
