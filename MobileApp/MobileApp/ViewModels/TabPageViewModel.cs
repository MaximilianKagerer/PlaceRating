using System;
using MobileApp.Views;
using MobileApp.Services;
namespace MobileApp.ViewModels
{
	public class TabPageViewModel : BaseViewModel
	{
		private string _currentTab;
		public string CurrentTab
		{
			get => _currentTab;
			set
			{
				_currentTab = value;
				OnPropertyChanged();
			}
		}

		public TabPageViewModel()
		{
		}
	}
}

